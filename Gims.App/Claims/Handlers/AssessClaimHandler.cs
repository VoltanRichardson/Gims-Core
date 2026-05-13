using Gims.App.Claims.Commands;
using Gims.Core.Claims.Entities;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Gims.App.Claims.Handlers;

public sealed class AssessClaimHandler
{
    private readonly GimsDbContext _db;

    public AssessClaimHandler(GimsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(AssessClaimCommand cmd, CancellationToken ct = default)
    {
        // ----------------------------
        // 1) Validation (input hygiene)
        // ----------------------------
        if (cmd.ClaimId == Guid.Empty)
            throw new ArgumentException("ClaimId is required.", nameof(cmd.ClaimId));

        if (cmd.AllocationSnapshotId == Guid.Empty)
            throw new ArgumentException("AllocationSnapshotId is required.", nameof(cmd.AllocationSnapshotId));

        if (string.IsNullOrWhiteSpace(cmd.AssessmentNotes))
            throw new ArgumentException("AssessmentNotes is required.", nameof(cmd.AssessmentNotes));

        if (string.IsNullOrWhiteSpace(cmd.Actor))
            throw new ArgumentException("Actor is required.", nameof(cmd.Actor));

        // ----------------------------
        // 2) Load claim
        // ----------------------------
        var claim = await _db.Claims.FirstOrDefaultAsync(x => x.Id == cmd.ClaimId, ct);
        if (claim is null)
            throw new InvalidOperationException($"Claim {cmd.ClaimId} not found.");


        // ----------------------------
        // 3) Domain operation (guards inside entity)
        // Registered -> Assessed + snapshot binding happens here
        // ----------------------------


        // ✅ Capture BEFORE change
        var fromStatus = claim.Status;

        claim.Assess(
            allocationSnapshotId: cmd.AllocationSnapshotId,
            assessmentNotes: cmd.AssessmentNotes,
            coverageInterpretationNotes: cmd.CoverageInterpretationNotes,
            actor: cmd.Actor,
            assessedAtUtc: DateTime.UtcNow
        );

        // ----------------------------
        // 3.1) Audit trail
        // ----------------------------
        _db.ClaimHistories.Add(new ClaimHistory(
            claim.Id,
            fromStatus,          // BEFORE
            claim.Status,        // AFTER
            cmd.Actor,
            DateTime.UtcNow,
            "Claim assessed"
        ));

        // ----------------------------
        // 4) Save
        // ----------------------------
        await _db.SaveChangesAsync(ct);
    }
}