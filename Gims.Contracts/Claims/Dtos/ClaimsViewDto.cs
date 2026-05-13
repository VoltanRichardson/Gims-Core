namespace Gims.Contracts.Claims.Dtos;

public sealed class ClaimViewDto
{
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;

    public int StatusCode { get; set; }
    public string Status { get; set; } = string.Empty;

    public DateOnly LossDate { get; set; }
    public string IncidentTypeCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Guid? AllocationSnapshotId { get; set; }

    public string? AssessedBy { get; set; }
    public DateTime? AssessedAtUtc { get; set; }

    public string? DenialReason { get; set; }
}