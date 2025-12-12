# Getting Started - Ten4 Phone Forward Automation

## 🚀 Quick Start Guide

This guide will help you get up and running with the Ten4 Phone Forward Automation System.

## Prerequisites Check

Before you begin, ensure you have the following installed:

- ✅ **Node.js 18+** - Check with `node --version`
- ✅ **.NET 9 SDK** - Check with `dotnet --version`
- ✅ **SQL Server** (LocalDB, Express, or Full) - Check with `sqllocaldb info` or SQL Server Management Studio
- ✅ **Git** (optional but recommended)
- ✅ **Code Editor** (VS Code, Visual Studio, or your preference)

## Initial Setup (Already Completed! ✅)

The following has already been set up for you:

1. ✅ React frontend with Vite and TypeScript
2. ✅ .NET backend with ASP.NET Core Web API
3. ✅ All dependencies installed
4. ✅ Project structure created
5. ✅ Configuration files ready

## Running the Application

### Option 1: Run Both Projects Separately (Recommended for Development)

**Terminal 1 - Frontend:**
```bash
cd frontend
npm run dev
```
Frontend will be available at: http://localhost:5173

**Terminal 2 - Backend:**
```bash
cd backend/PhoneForwardAPI
dotnet watch run
```
Backend API will be available at: https://localhost:7000 (and http://localhost:5000)
Swagger docs available at: https://localhost:7000/swagger

### Option 2: Using VS Code Tasks

If you're using VS Code, you can run both at once:
1. Press `Ctrl+Shift+B` (or `Cmd+Shift+B` on Mac)
2. Select "Run Both Projects"

---

## Next Development Steps

### Step 1: Set Up the Database (15-20 minutes)

1. **Create Entity Models**
   
   Create `backend/PhoneForwardAPI/Models/PhoneForward.cs`:
   ```csharp
   public class PhoneForward
   {
       public int Id { get; set; }
       public string OracleNumber { get; set; }
       public string OracleName { get; set; }
       public string PhoneNumber { get; set; }
       public string? Extension { get; set; }
       public string DestinationNumber { get; set; }
       public DateTime ForwardedAt { get; set; }
       public string ForwardedBy { get; set; }
       public DateTime ScheduledUnforwardAt { get; set; }
       public DateTime? UnforwardedAt { get; set; }
       public ForwardStatus Status { get; set; }
       public string? Ten4ForwardId { get; set; }
   }

   public enum ForwardStatus
   {
       Active,
       Completed,
       Failed,
       Cancelled
   }
   ```

2. **Create DbContext**

   Create `backend/PhoneForwardAPI/Data/ApplicationDbContext.cs`:
   ```csharp
   using Microsoft.EntityFrameworkCore;
   using PhoneForwardAPI.Models;

   public class ApplicationDbContext : DbContext
   {
       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options) { }

       public DbSet<PhoneForward> PhoneForwards { get; set; }
       
       // Add other DbSets as needed
   }
   ```

3. **Configure Database in Program.cs**

   Add before `var app = builder.Build();`:
   ```csharp
   builder.Services.AddDbContext<ApplicationDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

4. **Update appsettings.json**

   Copy `appsettings.example.json` to `appsettings.Development.json` and update connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PhoneForwardDB;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

5. **Create and Apply Migration**
   ```bash
   cd backend/PhoneForwardAPI
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

### Step 2: Create Your First API Endpoint (10-15 minutes)

1. **Create PhoneForwardsController**

   Create `backend/PhoneForwardAPI/Controllers/PhoneForwardsController.cs`:
   ```csharp
   [ApiController]
   [Route("api/[controller]")]
   public class PhoneForwardsController : ControllerBase
   {
       private readonly ApplicationDbContext _context;

       public PhoneForwardsController(ApplicationDbContext context)
       {
           _context = context;
       }

       [HttpGet]
       public async Task<ActionResult<IEnumerable<PhoneForward>>> GetPhoneForwards()
       {
           return await _context.PhoneForwards
               .Where(f => f.Status == ForwardStatus.Active)
               .ToListAsync();
       }

       [HttpPost]
       public async Task<ActionResult<PhoneForward>> CreatePhoneForward(PhoneForward phoneForward)
       {
           phoneForward.ForwardedAt = DateTime.UtcNow;
           phoneForward.Status = ForwardStatus.Active;
           
           _context.PhoneForwards.Add(phoneForward);
           await _context.SaveChangesAsync();

           return CreatedAtAction(nameof(GetPhoneForwards), new { id = phoneForward.Id }, phoneForward);
       }
   }
   ```

2. **Test the API**

   Run the backend and navigate to: https://localhost:7000/swagger

   You should see your new endpoints!

### Step 3: Create Your First React Page (20-30 minutes)

1. **Set up Router**

   Update `frontend/src/App.tsx`:
   ```tsx
   import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
   
   function App() {
     return (
       <BrowserRouter>
         <div className="min-h-screen bg-gray-50">
           <Routes>
             <Route path="/" element={<Navigate to="/dashboard" replace />} />
             <Route path="/dashboard" element={<Dashboard />} />
           </Routes>
         </div>
       </BrowserRouter>
     );
   }
   ```

2. **Create Dashboard Page**

   Create `frontend/src/pages/Dashboard.tsx`:
   ```tsx
   export default function Dashboard() {
     return (
       <div className="container mx-auto px-4 py-8">
         <h1 className="text-3xl font-bold text-gray-900 mb-6">
           Active Phone Forwards
         </h1>
         <div className="bg-white shadow rounded-lg p-6">
           <p className="text-gray-600">No active forwards at this time.</p>
         </div>
       </div>
     );
   }
   ```

3. **Run and View**

   You should now see your dashboard at http://localhost:5173!

---

## Common Development Tasks

### Adding a New API Endpoint
1. Create method in appropriate controller
2. Add route attribute
3. Test in Swagger
4. Create frontend service function

### Adding a New React Component
1. Create component file in `frontend/src/components/`
2. Export the component
3. Import and use in pages or other components

### Database Changes
1. Modify entity models
2. Run `dotnet ef migrations add [MigrationName]`
3. Run `dotnet ef database update`
4. Update TypeScript types to match

### Installing New Packages

**Frontend:**
```bash
cd frontend
npm install [package-name]
```

**Backend:**
```bash
cd backend/PhoneForwardAPI
dotnet add package [PackageName]
```

---

## Troubleshooting

### Frontend won't start
- Check Node.js version: `node --version` (should be 18+)
- Delete `node_modules` and `package-lock.json`, then run `npm install`
- Check for port conflicts (default: 5173)

### Backend won't start
- Check .NET version: `dotnet --version` (should be 9.0+)
- Check SQL Server is running
- Verify connection string in appsettings.json
- Run `dotnet restore` to restore packages

### Database Issues
- Verify SQL Server is installed and running
- Check connection string format
- Try `sqllocaldb start MSSQLLocalDB` for LocalDB
- Delete Migrations folder and database, start fresh if needed

### CORS Errors
Add CORS configuration in `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// After var app = builder.Build();
app.UseCors();
```

---

## Useful Resources

### Documentation
- [PROJECT_OVERVIEW.md](PROJECT_OVERVIEW.md) - Complete specifications
- [TECHNICAL_SUMMARY.md](TECHNICAL_SUMMARY.md) - Current status and architecture
- [README.md](README.md) - Project summary

### External Resources
- [React Docs](https://react.dev/)
- [Tailwind CSS](https://tailwindcss.com/)
- [ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Hangfire Documentation](https://docs.hangfire.io/)

### Community
- Stack Overflow for questions
- GitHub Issues for bug reports
- Team chat for collaboration

---

## Development Workflow

### Daily Workflow
1. Pull latest changes (if using git)
2. Start both frontend and backend
3. Work on features
4. Test frequently
5. Commit changes regularly

### Before Committing
- [ ] Code compiles without errors
- [ ] No console errors in browser
- [ ] Test the feature works end-to-end
- [ ] Update documentation if needed

### Code Quality Checklist
- [ ] TypeScript types are properly defined
- [ ] Error handling is implemented
- [ ] Loading states are shown
- [ ] API responses are validated
- [ ] Code is formatted consistently

---

## What to Build Next

Based on the project requirements, here's a suggested order:

1. ✅ **Setup (Done!)**
2. **Database Models & Migrations** ⬅️ Start Here!
3. **Mock Ten4 API Client**
4. **CRUD API Endpoints**
5. **React Router Setup**
6. **Dashboard Page**
7. **Create Forward Wizard**
8. **Hangfire Background Jobs**
9. **Error Notifications**
10. **Polish & Testing**

---

**Need Help?**
- Check the troubleshooting section above
- Review the project documentation
- Search for similar issues online
- Ask your team for guidance

**Happy Coding! 🚀**

