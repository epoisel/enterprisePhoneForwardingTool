namespace PhoneForwardAPI.Models.DTOs;

/// <summary>
/// Response containing phone forward details
/// </summary>
public class PhoneForwardResponse
{
    public int Id { get; set; }
    public string OracleNumber { get; set; } = string.Empty;
    public string OracleName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Extension { get; set; }
    public string DestinationNumber { get; set; } = string.Empty;
    public DateTime ForwardedAt { get; set; }
    public string ForwardedBy { get; set; } = string.Empty;
    public DateTime ScheduledUnforwardAt { get; set; }
    public DateTime? UnforwardedAt { get; set; }
    public ForwardStatus Status { get; set; }
    public int RetryCount { get; set; }
    public string? LastErrorMessage { get; set; }

    public static PhoneForwardResponse FromPhoneForward(PhoneForward forward)
    {
        return new PhoneForwardResponse
        {
            Id = forward.Id,
            OracleNumber = forward.OracleNumber,
            OracleName = forward.OracleName,
            PhoneNumber = forward.PhoneNumber,
            Extension = forward.Extension,
            DestinationNumber = forward.DestinationNumber,
            ForwardedAt = forward.ForwardedAt,
            ForwardedBy = forward.ForwardedBy,
            ScheduledUnforwardAt = forward.ScheduledUnforwardAt,
            UnforwardedAt = forward.UnforwardedAt,
            Status = forward.Status,
            RetryCount = forward.RetryCount,
            LastErrorMessage = forward.LastErrorMessage
        };
    }
}

