namespace Gims.Contracts.Claims.Requests;

public sealed record AssessClaimRequest(
    Guid AllocationSnapshotId,
    string AssessmentNotes,
    string CoverageInterpretationNotes,
    string Actor
);