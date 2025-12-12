using PhoneForwardAPI.Models.DTOs;

namespace PhoneForwardAPI.Services;

/// <summary>
/// Interface for Ten4 phone system API operations
/// </summary>
public interface ITen4ApiClient
{
    /// <summary>
    /// Search for Oracle sites by Oracle number
    /// </summary>
    Task<List<OracleSearchResult>> SearchOracleAsync(string oracleNumber);
    
    /// <summary>
    /// Get phones for a specific Oracle number
    /// </summary>
    Task<List<PhoneInfo>> GetPhonesForOracleAsync(string oracleNumber);
    
    /// <summary>
    /// Create a phone forward
    /// </summary>
    Task<string> CreateForwardAsync(string phoneNumber, string destinationNumber);
    
    /// <summary>
    /// Remove a phone forward
    /// </summary>
    Task<bool> RemoveForwardAsync(string phoneNumber, string? ten4ForwardId = null);
    
    /// <summary>
    /// Check if a phone is currently forwarded
    /// </summary>
    Task<(bool IsForwarded, string? ForwardedTo)> CheckForwardStatusAsync(string phoneNumber);
}

