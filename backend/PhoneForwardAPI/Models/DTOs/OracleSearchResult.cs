namespace PhoneForwardAPI.Models.DTOs;

/// <summary>
/// Result from Oracle search operations
/// </summary>
public class OracleSearchResult
{
    public string OracleNumber { get; set; } = string.Empty;
    public string OracleName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<PhoneInfo> Phones { get; set; } = new();
}

/// <summary>
/// Phone information for an Oracle site
/// </summary>
public class PhoneInfo
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Extension { get; set; }
    public string PhoneType { get; set; } = string.Empty;  // "Main", "Fax", "Direct", etc.
    public bool IsForwarded { get; set; }
    public string? ForwardedTo { get; set; }
}

