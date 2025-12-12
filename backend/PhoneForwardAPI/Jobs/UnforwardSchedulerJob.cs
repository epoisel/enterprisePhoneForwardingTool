using PhoneForwardAPI.Models;
using PhoneForwardAPI.Services;

namespace PhoneForwardAPI.Jobs;

/// <summary>
/// Background job that processes scheduled phone unforwards
/// </summary>
public class UnforwardSchedulerJob
{
    private readonly ITen4ApiClient _ten4Client;
    private readonly ILogger<UnforwardSchedulerJob> _logger;
    
    // Using the same in-memory storage as the controller for now
    // TODO: Replace with database access when DB is set up
    private static List<PhoneForward> _forwards => PhoneForwardAPI.Controllers.PhoneForwardsController.GetForwardsForJob();

    public UnforwardSchedulerJob(
        ITen4ApiClient ten4Client,
        ILogger<UnforwardSchedulerJob> logger)
    {
        _ten4Client = ten4Client;
        _logger = logger;
    }

    /// <summary>
    /// Process all forwards that are scheduled for removal
    /// </summary>
    public async Task ProcessScheduledUnforwards()
    {
        _logger.LogInformation("Checking for scheduled unforwards...");

        var now = DateTime.UtcNow;
        var forwardsToProcess = _forwards
            .Where(f => f.Status == ForwardStatus.Active && 
                       f.ScheduledUnforwardAt <= now)
            .ToList();

        if (!forwardsToProcess.Any())
        {
            _logger.LogInformation("No forwards scheduled for removal at this time");
            return;
        }

        _logger.LogInformation("Found {Count} forwards to process", forwardsToProcess.Count);

        foreach (var forward in forwardsToProcess)
        {
            await ProcessUnforward(forward);
        }
    }

    private async Task ProcessUnforward(PhoneForward forward)
    {
        _logger.LogInformation("Processing unforward for {Phone} (ID: {Id})", 
            forward.PhoneNumber, forward.Id);

        try
        {
            // Call Ten4 API to remove the forward
            var success = await _ten4Client.RemoveForwardAsync(
                forward.PhoneNumber, 
                forward.Ten4ForwardId);

            if (success)
            {
                // Update forward status
                forward.Status = ForwardStatus.Completed;
                forward.UnforwardedAt = DateTime.UtcNow;
                forward.UpdatedAt = DateTime.UtcNow;

                _logger.LogInformation(
                    "Successfully removed forward {Id} for {Phone} → {Destination}", 
                    forward.Id, forward.PhoneNumber, forward.DestinationNumber);
            }
            else
            {
                await HandleUnforwardFailure(forward, "Ten4 API returned failure");
            }
        }
        catch (Exception ex)
        {
            await HandleUnforwardFailure(forward, ex.Message);
        }
    }

    private async Task HandleUnforwardFailure(PhoneForward forward, string errorMessage)
    {
        forward.RetryCount++;
        forward.LastErrorMessage = errorMessage;
        forward.UpdatedAt = DateTime.UtcNow;

        _logger.LogError(
            "Failed to remove forward {Id} for {Phone}. Retry count: {RetryCount}. Error: {Error}",
            forward.Id, forward.PhoneNumber, forward.RetryCount, errorMessage);

        // If we've retried too many times, mark as failed
        if (forward.RetryCount >= 3)
        {
            forward.Status = ForwardStatus.Failed;
            _logger.LogError(
                "Forward {Id} marked as FAILED after {RetryCount} attempts",
                forward.Id, forward.RetryCount);
            
            // TODO: Send notification to help desk team
        }
        else
        {
            // Schedule retry in 5 minutes by adjusting the scheduled time
            forward.ScheduledUnforwardAt = DateTime.UtcNow.AddMinutes(5);
            _logger.LogInformation(
                "Scheduled retry for forward {Id} at {RetryTime}",
                forward.Id, forward.ScheduledUnforwardAt);
        }

        await Task.CompletedTask;
    }
}

