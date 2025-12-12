using Microsoft.AspNetCore.Mvc;
using PhoneForwardAPI.Models.DTOs;
using PhoneForwardAPI.Services;

namespace PhoneForwardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OracleSearchController : ControllerBase
{
    private readonly ITen4ApiClient _ten4Client;
    private readonly ILogger<OracleSearchController> _logger;

    public OracleSearchController(
        ITen4ApiClient ten4Client,
        ILogger<OracleSearchController> logger)
    {
        _ten4Client = ten4Client;
        _logger = logger;
    }

    /// <summary>
    /// Search for Oracle sites by number or name
    /// </summary>
    /// <param name="search">Oracle number or name to search for</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<OracleSearchResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<OracleSearchResult>>> SearchOracles([FromQuery] string search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return BadRequest(new { message = "Search parameter is required" });
        }

        if (search.Length < 2)
        {
            return BadRequest(new { message = "Search must be at least 2 characters" });
        }

        _logger.LogInformation("Searching for Oracle: {Search}", search);

        try
        {
            var results = await _ten4Client.SearchOracleAsync(search);
            
            _logger.LogInformation("Found {Count} Oracle results for '{Search}'", results.Count, search);
            
            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching for Oracle: {Search}", search);
            return StatusCode(500, new { message = "Error searching for Oracle sites", error = ex.Message });
        }
    }

    /// <summary>
    /// Get all phones for a specific Oracle number
    /// </summary>
    /// <param name="oracleNumber">The Oracle number</param>
    [HttpGet("{oracleNumber}/phones")]
    [ProducesResponseType(typeof(List<PhoneInfo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<PhoneInfo>>> GetPhones(string oracleNumber)
    {
        _logger.LogInformation("Getting phones for Oracle: {OracleNumber}", oracleNumber);

        try
        {
            var phones = await _ten4Client.GetPhonesForOracleAsync(oracleNumber);

            if (phones == null || !phones.Any())
            {
                return NotFound(new { message = $"No phones found for Oracle {oracleNumber}" });
            }

            return Ok(phones);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting phones for Oracle: {OracleNumber}", oracleNumber);
            return StatusCode(500, new { message = "Error retrieving phone information", error = ex.Message });
        }
    }

    /// <summary>
    /// Check if a specific phone is currently forwarded
    /// </summary>
    /// <param name="phoneNumber">Phone number to check</param>
    [HttpGet("check-forward/{phoneNumber}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<object>> CheckForwardStatus(string phoneNumber)
    {
        _logger.LogInformation("Checking forward status for: {Phone}", phoneNumber);

        try
        {
            var (isForwarded, forwardedTo) = await _ten4Client.CheckForwardStatusAsync(phoneNumber);

            return Ok(new
            {
                phoneNumber,
                isForwarded,
                forwardedTo
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking forward status for: {Phone}", phoneNumber);
            return StatusCode(500, new { message = "Error checking forward status", error = ex.Message });
        }
    }
}

