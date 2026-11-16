using Gims.App.Claims.Commands;
using Gims.App.Claims.Interfaces;
using Gims.Core.Claims.Entities;

namespace Gims.App.Claims.Handlers;

public sealed class AcceptClaimHandler
{
    private readonly IClaimRepository _repo;

    public AcceptClaimHandler(IClaimRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(AcceptClaimCommand cmd, CancellationToken ct = default)
    {
        // ----------------------------
        // 1) Validation (input hygiene)
        // ----------------------------
        if (cmd.ClaimId == Guid.Empty)
            throw new ArgumentException("ClaimId is required.", nameof(cmd.ClaimId));

        if (string.IsNullOrWhiteSpace(cmd.Actor))
            throw new ArgumentException("Actor is required.", nameof(cmd.Actor));

        // ----------------------------
        // 2) Load claim
        // ----------------------------
        var claim = await _repo.GetById(cmd.ClaimId, ct);
        if (claim is null)
            throw new InvalidOperationException($"Claim {cmd.ClaimId} not found.");

        var now = DateTime.UtcNow;
        var fromStatus = claim.Status;
        var actor = cmd.Actor.Trim();

        // ----------------------------
        // 3) Domain operation
        // ----------------------------
        claim.Accept(actor, now);

        // ----------------------------
        // 3.1) Audit trail
        // ----------------------------
        _repo.AddHistory(new ClaimHistory(
            claim.Id,
            fromStatus,
            claim.Status,
            actor,
            now,
            "Claim accepted"
        ));

        // ----------------------------
        // 4) Save
        // ----------------------------
        await _repo.SaveChanges(ct);
    }
}