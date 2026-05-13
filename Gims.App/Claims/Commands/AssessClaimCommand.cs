namespace Gims.App.Claims.Commands;

public sealed record AssessClaimCommand(
    Guid ClaimId,
    Guid AllocationSnapshotId,
    string AssessmentNotes,
    string CoverageInterpretationNotes,
    string Actor
);