namespace PhoneForwardAPI.Models;

/// <summary>
/// Categories of errors that can occur
/// </summary>
public enum ErrorType
{
    /// <summary>
    /// Ten4 API connection failure
    /// </summary>
    ApiConnectionError,
    
    /// <summary>
    /// Ten4 API returned an error response
    /// </summary>
    ApiResponseError,
    
    /// <summary>
    /// Oracle number not found in Ten4 system
    /// </summary>
    OracleNotFound,
    
    /// <summary>
    /// Phone number not found for Oracle
    /// </summary>
    PhoneNotFound,
    
    /// <summary>
    /// Phone is already forwarded to a different number
    /// </summary>
    PhoneAlreadyForwarded,
    
    /// <summary>
    /// Invalid phone number format
    /// </summary>
    InvalidPhoneNumber,
    
    /// <summary>
    /// Scheduled unforward job failed
    /// </summary>
    UnforwardJobFailed,
    
    /// <summary>
    /// Database operation failed
    /// </summary>
    DatabaseError,
    
    /// <summary>
    /// Generic validation error
    /// </summary>
    ValidationError
}

