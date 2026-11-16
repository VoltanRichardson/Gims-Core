using Gims.Core.Claims.Enums;

namespace Gims.Core.Claims.Entities;

public sealed class Claim
{
    public Guid Id { get; private set; }  // EF needs to set this
    public Guid PolicyVersionId { get; private set; }
    public string PolicyNumber { get; private set; } = string.Empty;

    public DateTime LossDate { get; private set; }
    public DateTime ReportedAtUtc { get; private set; }

    public string IncidentTypeCode { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public ClaimStatus Status { get; private set; }

    public Guid? AllocationSnapshotId { get; private set; }

    public string? AssessmentNotes { get; private set; }
    public string? CoverageInterpretationNotes { get; private set; }
    public string? AssessedBy { get; private set; }
    public DateTime? AssessedAtUtc { get; private set; }

    // ✅ EF Core needs this (it can be private)
    private Claim() { }

    // ✅ Your domain constructor stays
    public Claim(
        Guid policyVersionId,
        string policyNumber,
        DateTime lossDate,
        string incidentTypeCode,
        string description)
    {
        if (policyVersionId == Guid.Empty) throw new ArgumentException("PolicyVersionId is required.", nameof(policyVersionId));
        if (string.IsNullOrWhiteSpace(policyNumber)) throw new ArgumentException("PolicyNumber is required.", nameof(policyNumber));
        if (string.IsNullOrWhiteSpace(incidentTypeCode)) throw new ArgumentException("IncidentTypeCode is required.", nameof(incidentTypeCode));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.", nameof(description));

        Id = Guid.NewGuid();
        PolicyVersionId = policyVersionId;
        PolicyNumber = policyNumber;
        LossDate = lossDate;
        IncidentTypeCode = incidentTypeCode;
        Description = description;

        ReportedAtUtc = DateTime.UtcNow;
        Status = ClaimStatus.Registered;
    }

    public void Assess(Guid allocationSnapshotId, string assessmentNotes, string coverageInterpretationNotes, string actor, DateTime assessedAtUtc)
    {
        if (Status != ClaimStatus.Registered)
            throw new InvalidOperationException("Only Registered claims can be assessed.");

        if (allocationSnapshotId == Guid.Empty)
            throw new InvalidOperationException("Allocation snapshot is required for assessment.");

        if (AllocationSnapshotId.HasValue)
            throw new InvalidOperationException("Allocation snapshot already bound.");

        if (string.IsNullOrWhiteSpace(assessmentNotes))
            throw new ArgumentException("Assessment notes are required.", nameof(assessmentNotes));

        if (string.IsNullOrWhiteSpace(actor))
            throw new ArgumentException("Actor is required.", nameof(actor));

        AllocationSnapshotId = allocationSnapshotId;
        AssessmentNotes = assessmentNotes.Trim();
        CoverageInterpretationNotes = (coverageInterpretationNotes ?? string.Empty).Trim();
        AssessedBy = actor.Trim();
        AssessedAtUtc = assessedAtUtc;

        Status = ClaimStatus.Assessed;
    }

    public void Accept(string actor, DateTime acceptedAtUtc)
    {
        if (Status != ClaimStatus.Assessed)
            throw new InvalidOperationException("Only Assessed claims can be accepted.");

        if (string.IsNullOrWhiteSpace(actor))
            throw new ArgumentException("Actor is required.", nameof(actor));

        Status = ClaimStatus.Accepted;
    }

    public string? DenialReason { get; private set; }

    public void Deny(string denialReason, string actor, DateTime deniedAtUtc)
    {
        if (Status != ClaimStatus.Assessed)
            throw new InvalidOperationException("Only Assessed claims can be denied.");

        if (string.IsNullOrWhiteSpace(denialReason))
            throw new ArgumentException("Denial reason is required.", nameof(denialReason));

        if (string.IsNullOrWhiteSpace(actor))
            throw new ArgumentException("Actor is required.", nameof(actor));

        DenialReason = denialReason.Trim();
        Status = ClaimStatus.Denied;
    }

    public void Close(string actor, DateTime closedAtUtc)
    {
        if (Status != ClaimStatus.Accepted && Status != ClaimStatus.Denied)
            throw new InvalidOperationException("Only Accepted or Denied claims can be closed.");

        if (string.IsNullOrWhiteSpace(actor))
            throw new ArgumentException("Actor is required.", nameof(actor));

        Status = ClaimStatus.Closed;
    }
}