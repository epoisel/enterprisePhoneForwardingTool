using PhoneForwardAPI.Models.DTOs;

namespace PhoneForwardAPI.Services;

/// <summary>
/// Mock implementation of Ten4 API client for development
/// Replace with real implementation once API access is granted
/// </summary>
public class MockTen4ApiClient : ITen4ApiClient
{
    private readonly ILogger<MockTen4ApiClient> _logger;
    
    // Mock data for testing
    private readonly List<OracleSearchResult> _mockOracles = new()
    {
        new OracleSearchResult
        {
            OracleNumber = "ORG001",
            OracleName = "Main Clinic - Downtown",
            Location = "123 Main St, Downtown",
            Phones = new List<PhoneInfo>
            {
                new() { PhoneNumber = "555-0100", PhoneType = "Main", IsForwarded = false },
                new() { PhoneNumber = "555-0101", Extension = "101", PhoneType = "Reception", IsForwarded = false },
                new() { PhoneNumber = "555-0102", Extension = "102", PhoneType = "Nurse Station", IsForwarded = false }
            }
        },
        new OracleSearchResult
        {
            OracleNumber = "ORG002",
            OracleName = "West Side Medical Center",
            Location = "456 Oak Ave, West Side",
            Phones = new List<PhoneInfo>
            {
                new() { PhoneNumber = "555-0200", PhoneType = "Main", IsForwarded = false },
                new() { PhoneNumber = "555-0201", Extension = "201", PhoneType = "Admin", IsForwarded = false }
            }
        },
        new OracleSearchResult
        {
            OracleNumber = "ORG003",
            OracleName = "East Valley Urgent Care",
            Location = "789 Pine Rd, East Valley",
            Phones = new List<PhoneInfo>
            {
                new() { PhoneNumber = "555-0300", PhoneType = "Main", IsForwarded = false },
                new() { PhoneNumber = "555-0301", Extension = "301", PhoneType = "Triage", IsForwarded = false },
                new() { PhoneNumber = "555-0302", Extension = "302", PhoneType = "Fax", IsForwarded = false }
            }
        }
    };

    // Track active forwards for mock responses
    private readonly Dictionary<string, string> _activeForwards = new();

    public MockTen4ApiClient(ILogger<MockTen4ApiClient> logger)
    {
        _logger = logger;
    }

    public async Task<List<OracleSearchResult>> SearchOracleAsync(string oracleNumber)
    {
        _logger.LogInformation("Mock: Searching for Oracle number: {OracleNumber}", oracleNumber);
        
        // Simulate API delay
        await Task.Delay(300);

        // Search for matching Oracles (partial match)
        var results = _mockOracles
            .Where(o => o.OracleNumber.Contains(oracleNumber, StringComparison.OrdinalIgnoreCase) ||
                       o.OracleName.Contains(oracleNumber, StringComparison.OrdinalIgnoreCase))
            .ToList();

        _logger.LogInformation("Mock: Found {Count} Oracle matches", results.Count);
        return results;
    }

    public async Task<List<PhoneInfo>> GetPhonesForOracleAsync(string oracleNumber)
    {
        _logger.LogInformation("Mock: Getting phones for Oracle: {OracleNumber}", oracleNumber);
        
        await Task.Delay(200);

        var oracle = _mockOracles.FirstOrDefault(o => 
            o.OracleNumber.Equals(oracleNumber, StringComparison.OrdinalIgnoreCase));

        if (oracle == null)
        {
            _logger.LogWarning("Mock: Oracle not found: {OracleNumber}", oracleNumber);
            return new List<PhoneInfo>();
        }

        // Update forward status based on tracked forwards
        foreach (var phone in oracle.Phones)
        {
            var key = phone.Extension != null 
                ? $"{phone.PhoneNumber}-{phone.Extension}" 
                : phone.PhoneNumber;
            
            if (_activeForwards.TryGetValue(key, out var forwardedTo))
            {
                phone.IsForwarded = true;
                phone.ForwardedTo = forwardedTo;
            }
        }

        return oracle.Phones;
    }

    public async Task<string> CreateForwardAsync(string phoneNumber, string destinationNumber)
    {
        _logger.LogInformation("Mock: Creating forward from {Phone} to {Destination}", 
            phoneNumber, destinationNumber);
        
        await Task.Delay(400);

        // Generate mock Ten4 forward ID
        var forwardId = $"FWD-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        
        // Track the forward
        _activeForwards[phoneNumber] = destinationNumber;

        _logger.LogInformation("Mock: Forward created with ID: {ForwardId}", forwardId);
        return forwardId;
    }

    public async Task<bool> RemoveForwardAsync(string phoneNumber, string? ten4ForwardId = null)
    {
        _logger.LogInformation("Mock: Removing forward for {Phone} (ID: {ForwardId})", 
            phoneNumber, ten4ForwardId ?? "N/A");
        
        await Task.Delay(350);

        // Remove from tracked forwards
        var removed = _activeForwards.Remove(phoneNumber);

        if (removed)
        {
            _logger.LogInformation("Mock: Forward removed successfully");
        }
        else
        {
            _logger.LogWarning("Mock: No active forward found for {Phone}", phoneNumber);
        }

        return true; // Always succeed in mock
    }

    public async Task<(bool IsForwarded, string? ForwardedTo)> CheckForwardStatusAsync(string phoneNumber)
    {
        _logger.LogInformation("Mock: Checking forward status for {Phone}", phoneNumber);
        
        await Task.Delay(150);

        if (_activeForwards.TryGetValue(phoneNumber, out var forwardedTo))
        {
            return (true, forwardedTo);
        }

        return (false, null);
    }
}

