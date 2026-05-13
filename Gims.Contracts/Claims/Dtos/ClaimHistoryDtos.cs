namespace Gims.Contracts.Claims.Dtos;

public sealed class ClaimHistoryDto
{
    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; }
    public string Actor { get; set; } = string.Empty;
    public string? Notes { get; set; }
}