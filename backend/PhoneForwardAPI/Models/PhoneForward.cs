using System.ComponentModel.DataAnnotations;

namespace PhoneForwardAPI.Models;

/// <summary>
/// Represents a phone forward operation with scheduled automatic removal
/// </summary>
public class PhoneForward
{
    /// <summary>
    /// Unique identifier for the forward record
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Oracle number for the clinic/site
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string OracleNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Friendly name of the Oracle site/clinic
    /// </summary>
    [MaxLength(200)]
    public string OracleName { get; set; } = string.Empty;
    
    /// <summary>
    /// Phone number being forwarded (source)
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Extension number if applicable
    /// </summary>
    [MaxLength(10)]
    public string? Extension { get; set; }
    
    /// <summary>
    /// Destination phone number (where calls are forwarded to)
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string DestinationNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Timestamp when forward was created and applied
    /// </summary>
    public DateTime ForwardedAt { get; set; }
    
    /// <summary>
    /// User who created the forward (email or username)
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string ForwardedBy { get; set; } = string.Empty;
    
    /// <summary>
    /// Scheduled time for automatic forward removal
    /// </summary>
    public DateTime ScheduledUnforwardAt { get; set; }
    
    /// <summary>
    /// Actual time when forward was removed (null if still active)
    /// </summary>
    public DateTime? UnforwardedAt { get; set; }
    
    /// <summary>
    /// Current status of the forward
    /// </summary>
    public ForwardStatus Status { get; set; }
    
    /// <summary>
    /// Ten4 system's internal ID for this forward (if available)
    /// </summary>
    [MaxLength(100)]
    public string? Ten4ForwardId { get; set; }
    
    /// <summary>
    /// Number of retry attempts for failed operations
    /// </summary>
    public int RetryCount { get; set; } = 0;
    
    /// <summary>
    /// Last error message if operation failed
    /// </summary>
    public string? LastErrorMessage { get; set; }
    
    /// <summary>
    /// Record creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    
    /// <summary>
    /// Navigation property for audit logs
    /// </summary>
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    
    /// <summary>
    /// Navigation property for error notifications
    /// </summary>
    public ICollection<ErrorNotification> ErrorNotifications { get; set; } = new List<ErrorNotification>();
}

