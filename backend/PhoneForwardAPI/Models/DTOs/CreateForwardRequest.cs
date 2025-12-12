using System.ComponentModel.DataAnnotations;

namespace PhoneForwardAPI.Models.DTOs;

/// <summary>
/// Request to create a new phone forward
/// </summary>
public class CreateForwardRequest
{
    [Required]
    public string OracleNumber { get; set; } = string.Empty;
    
    public string OracleName { get; set; } = string.Empty;
    
    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;
    
    public string? Extension { get; set; }
    
    [Required]
    [Phone]
    public string DestinationNumber { get; set; } = string.Empty;
    
    [Required]
    public DateTime ScheduledUnforwardAt { get; set; }
    
    [Required]
    public string ForwardedBy { get; set; } = string.Empty;
}

