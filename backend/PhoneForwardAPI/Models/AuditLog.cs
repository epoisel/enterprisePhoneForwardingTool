using System.ComponentModel.DataAnnotations;

namespace PhoneForwardAPI.Models;

/// <summary>
/// Audit trail record for tracking all forward-related actions
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Unique identifier for the audit log entry
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Foreign key to the related phone forward
    /// </summary>
    public int PhoneForwardId { get; set; }
    
    /// <summary>
    /// Navigation property to the phone forward
    /// </summary>
    public PhoneForward PhoneForward { get; set; } = null!;
    
    /// <summary>
    /// Type of action performed
    /// </summary>
    public AuditAction Action { get; set; }
    
    /// <summary>
    /// User who performed the action (or "System" for automated actions)
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string PerformedBy { get; set; } = string.Empty;
    
    /// <summary>
    /// Timestamp when action was performed
    /// </summary>
    public DateTime PerformedAt { get; set; }
    
    /// <summary>
    /// Additional details about the action (stored as JSON)
    /// </summary>
    public string? Details { get; set; }
    
    /// <summary>
    /// Error message if the action failed
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// IP address of the user who performed the action
    /// </summary>
    [MaxLength(50)]
    public string? IpAddress { get; set; }
}

