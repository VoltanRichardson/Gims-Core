namespace Gims.Contracts.Claims.Dtos;

public sealed record ClaimSummaryDto(
    Guid Id,
    string PolicyNumber,
    Guid PolicyVersionId,
    string Status,
    DateOnly LossDate,
    DateTime ReportedAtUtc,
    string IncidentTypeCode,
    string Description
);
