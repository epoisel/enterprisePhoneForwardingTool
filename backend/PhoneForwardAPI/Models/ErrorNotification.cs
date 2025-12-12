using System.ComponentModel.DataAnnotations;

namespace PhoneForwardAPI.Models;

/// <summary>
/// Represents an error that requires attention from help desk team
/// </summary>
public class ErrorNotification
{
    /// <summary>
    /// Unique identifier for the error notification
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
    /// Category of the error
    /// </summary>
    public ErrorType ErrorType { get; set; }
    
    /// <summary>
    /// Detailed error message
    /// </summary>
    [Required]
    public string ErrorMessage { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether notification email/alert has been sent
    /// </summary>
    public bool NotificationSent { get; set; }
    
    /// <summary>
    /// Timestamp when notification was sent
    /// </summary>
    public DateTime? NotificationSentAt { get; set; }
    
    /// <summary>
    /// Timestamp when error was resolved
    /// </summary>
    public DateTime? ResolvedAt { get; set; }
    
    /// <summary>
    /// User who resolved the error
    /// </summary>
    [MaxLength(100)]
    public string? ResolvedBy { get; set; }
    
    /// <summary>
    /// Notes about how the error was resolved
    /// </summary>
    public string? ResolutionNotes { get; set; }
    
    /// <summary>
    /// Error creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

