namespace PhoneForwardAPI.Models;

/// <summary>
/// Status of a phone forward operation
/// </summary>
public enum ForwardStatus
{
    /// <summary>
    /// Forward is currently active and scheduled for automatic removal
    /// </summary>
    Active,
    
    /// <summary>
    /// Forward has been successfully removed (either manually or automatically)
    /// </summary>
    Completed,
    
    /// <summary>
    /// Forward operation failed (creation or removal)
    /// </summary>
    Failed,
    
    /// <summary>
    /// Forward was manually cancelled before scheduled unforward time
    /// </summary>
    Cancelled
}

