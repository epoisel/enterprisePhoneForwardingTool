namespace PhoneForwardAPI.Models;

/// <summary>
/// Types of actions that can be audited
/// </summary>
public enum AuditAction
{
    /// <summary>
    /// Forward record created in database
    /// </summary>
    ForwardCreated,
    
    /// <summary>
    /// Forward successfully applied via Ten4 API
    /// </summary>
    ForwardApplied,
    
    /// <summary>
    /// Unforward scheduled for future execution
    /// </summary>
    UnforwardScheduled,
    
    /// <summary>
    /// Forward successfully removed (manual or automatic)
    /// </summary>
    UnforwardCompleted,
    
    /// <summary>
    /// Forward creation or application failed
    /// </summary>
    ForwardFailed,
    
    /// <summary>
    /// Scheduled unforward operation failed
    /// </summary>
    UnforwardFailed,
    
    /// <summary>
    /// Forward was manually cancelled by user
    /// </summary>
    ForwardCancelled,
    
    /// <summary>
    /// Unforward time was rescheduled
    /// </summary>
    UnforwardRescheduled
}

