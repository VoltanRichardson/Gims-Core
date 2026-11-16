using Gims.App.Claims.Commands;
using Gims.App.Claims.Interfaces;
using Gims.Core.Claims.Entities;

namespace Gims.App.Claims.Handlers;

public sealed class AssessClaimHandler
{
    private readonly IClaimRepository _repo;

    public AssessClaimHandler(IClaimRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(AssessClaimCommand cmd, CancellationToken ct)
    {
        var claim = await _repo.GetById(cmd.ClaimId, ct);

        if (claim is null)
            throw new InvalidOperationException();

        var now = DateTime.UtcNow;
        var fromStatus = claim.Status;

        // ✅ DOMAIN BEHAVIOR
        claim.Assess(
            allocationSnapshotId: cmd.AllocationSnapshotId,
            assessmentNotes: cmd.AssessmentNotes,
            coverageInterpretationNotes: cmd.CoverageInterpretationNotes,
            actor: cmd.Actor,
            assessedAtUtc: now
        );

        // ✅ SIDE EFFECT (AUDIT)
        _repo.AddHistory(new ClaimHistory(
            claim.Id,
            fromStatus,
            claim.Status,
            cmd.Actor,
            now,
            "Claim assessed"
        ));

        await _repo.SaveChanges(ct);
    }
}
