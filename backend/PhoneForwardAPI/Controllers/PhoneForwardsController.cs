using Microsoft.AspNetCore.Mvc;
using PhoneForwardAPI.Models;
using PhoneForwardAPI.Models.DTOs;
using PhoneForwardAPI.Services;

namespace PhoneForwardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PhoneForwardsController : ControllerBase
{
    private readonly ITen4ApiClient _ten4Client;
    private readonly ILogger<PhoneForwardsController> _logger;
    
    // Temporary in-memory storage until database is set up
    private static List<PhoneForward> _forwards = new();
    private static int _nextId = 1;
    
    // Allow background jobs to access the forwards list
    public static List<PhoneForward> GetForwardsForJob() => _forwards;

    public PhoneForwardsController(
        ITen4ApiClient ten4Client,
        ILogger<PhoneForwardsController> logger)
    {
        _ten4Client = ten4Client;
        _logger = logger;
    }

    /// <summary>
    /// Get all active phone forwards
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<PhoneForwardResponse>), StatusCodes.Status200OK)]
    public ActionResult<List<PhoneForwardResponse>> GetActiveForwards()
    {
        _logger.LogInformation("Getting all active forwards");
        
        var activeForwards = _forwards
            .Where(f => f.Status == ForwardStatus.Active)
            .OrderBy(f => f.ScheduledUnforwardAt)
            .Select(PhoneForwardResponse.FromPhoneForward)
            .ToList();

        return Ok(activeForwards);
    }

    /// <summary>
    /// Get a specific phone forward by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PhoneForwardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<PhoneForwardResponse> GetForward(int id)
    {
        var forward = _forwards.FirstOrDefault(f => f.Id == id);
        
        if (forward == null)
        {
            return NotFound(new { message = $"Forward with ID {id} not found" });
        }

        return Ok(PhoneForwardResponse.FromPhoneForward(forward));
    }

    /// <summary>
    /// Create a new phone forward with scheduled removal
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PhoneForwardResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PhoneForwardResponse>> CreateForward([FromBody] CreateForwardRequest request)
    {
        _logger.LogInformation("Creating forward for {Phone} to {Destination}", 
            request.PhoneNumber, request.DestinationNumber);

        // Validation
        if (request.ScheduledUnforwardAt <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "Scheduled unforward time must be in the future" });
        }

        // Check if phone is already forwarded
        var existingForward = _forwards.FirstOrDefault(f => 
            f.PhoneNumber == request.PhoneNumber && 
            f.Status == ForwardStatus.Active);

        if (existingForward != null)
        {
            return BadRequest(new 
            { 
                message = "Phone is already forwarded",
                currentForward = PhoneForwardResponse.FromPhoneForward(existingForward)
            });
        }

        try
        {
            // Call Ten4 API to create the forward
            var ten4ForwardId = await _ten4Client.CreateForwardAsync(
                request.PhoneNumber, 
                request.DestinationNumber);

            // Create forward record
            var forward = new PhoneForward
            {
                Id = _nextId++,
                OracleNumber = request.OracleNumber,
                OracleName = request.OracleName,
                PhoneNumber = request.PhoneNumber,
                Extension = request.Extension,
                DestinationNumber = request.DestinationNumber,
                ForwardedAt = DateTime.UtcNow,
                ForwardedBy = request.ForwardedBy,
                ScheduledUnforwardAt = request.ScheduledUnforwardAt,
                Status = ForwardStatus.Active,
                Ten4ForwardId = ten4ForwardId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _forwards.Add(forward);

            _logger.LogInformation("Forward created successfully: ID={Id}, Ten4ID={Ten4Id}", 
                forward.Id, ten4ForwardId);

            var response = PhoneForwardResponse.FromPhoneForward(forward);
            return CreatedAtAction(nameof(GetForward), new { id = forward.Id }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create forward for {Phone}", request.PhoneNumber);
            return StatusCode(500, new { message = "Failed to create forward", error = ex.Message });
        }
    }

    /// <summary>
    /// Manually cancel/remove a phone forward before its scheduled time
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelForward(int id, [FromQuery] string cancelledBy)
    {
        var forward = _forwards.FirstOrDefault(f => f.Id == id);
        
        if (forward == null)
        {
            return NotFound(new { message = $"Forward with ID {id} not found" });
        }

        if (forward.Status != ForwardStatus.Active)
        {
            return BadRequest(new { message = "Forward is not active" });
        }

        _logger.LogInformation("Cancelling forward {Id} by {User}", id, cancelledBy);

        try
        {
            // Remove forward via Ten4 API
            await _ten4Client.RemoveForwardAsync(forward.PhoneNumber, forward.Ten4ForwardId);

            // Update forward status
            forward.Status = ForwardStatus.Cancelled;
            forward.UnforwardedAt = DateTime.UtcNow;
            forward.UpdatedAt = DateTime.UtcNow;

            _logger.LogInformation("Forward {Id} cancelled successfully", id);
            
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cancel forward {Id}", id);
            return StatusCode(500, new { message = "Failed to cancel forward", error = ex.Message });
        }
    }

    /// <summary>
    /// Update the scheduled unforward time
    /// </summary>
    [HttpPut("{id}/reschedule")]
    [ProducesResponseType(typeof(PhoneForwardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<PhoneForwardResponse> RescheduleUnforward(
        int id, 
        [FromBody] DateTime newScheduledTime)
    {
        var forward = _forwards.FirstOrDefault(f => f.Id == id);
        
        if (forward == null)
        {
            return NotFound(new { message = $"Forward with ID {id} not found" });
        }

        if (forward.Status != ForwardStatus.Active)
        {
            return BadRequest(new { message = "Can only reschedule active forwards" });
        }

        if (newScheduledTime <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "New scheduled time must be in the future" });
        }

        _logger.LogInformation("Rescheduling forward {Id} from {OldTime} to {NewTime}", 
            id, forward.ScheduledUnforwardAt, newScheduledTime);

        forward.ScheduledUnforwardAt = newScheduledTime;
        forward.UpdatedAt = DateTime.UtcNow;

        return Ok(PhoneForwardResponse.FromPhoneForward(forward));
    }

    /// <summary>
    /// Get all forwards (including completed and cancelled)
    /// </summary>
    [HttpGet("all")]
    [ProducesResponseType(typeof(List<PhoneForwardResponse>), StatusCodes.Status200OK)]
    public ActionResult<List<PhoneForwardResponse>> GetAllForwards()
    {
        var allForwards = _forwards
            .OrderByDescending(f => f.CreatedAt)
            .Select(PhoneForwardResponse.FromPhoneForward)
            .ToList();

        return Ok(allForwards);
    }
}

