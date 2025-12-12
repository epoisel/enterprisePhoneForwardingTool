using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Hangfire;
using Hangfire.MemoryStorage;
using PhoneForwardAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Register application services
builder.Services.AddScoped<PhoneForwardAPI.Services.ITen4ApiClient, PhoneForwardAPI.Services.MockTen4ApiClient>();
builder.Services.AddScoped<PhoneForwardAPI.Jobs.UnforwardSchedulerJob>();

// Configure Hangfire
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(Hangfire.CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseMemoryStorage()); // Using in-memory for now, will switch to SQL Server later

builder.Services.AddHangfireServer();

// Configure Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null
        )
    ));

// Configure CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",  // Vite dev server
                "http://localhost:3000"   // Alternative port
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Ten4 Phone Forward API",
        Version = "v1",
        Description = "API for automating phone forwards with scheduled removal"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Phone Forward API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

// Configure Hangfire Dashboard (no auth for development)
app.UseHangfireDashboard("/hangfire", new Hangfire.DashboardOptions
{
    Authorization = Array.Empty<Hangfire.Dashboard.IDashboardAuthorizationFilter>()
});

app.MapControllers();

// Start the recurring job to check for scheduled unforwards
Hangfire.RecurringJob.AddOrUpdate<PhoneForwardAPI.Jobs.UnforwardSchedulerJob>(
    "process-scheduled-unforwards",
    job => job.ProcessScheduledUnforwards(),
    Hangfire.Cron.Minutely); // Check every minute

app.Run();
