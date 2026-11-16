using Gims.App.Claims.Commands;
using Gims.App.Claims.Interfaces;
using Gims.Core.Claims.Entities;

namespace Gims.App.Claims.Handlers;

public sealed class DenyClaimHandler
{
    private readonly IClaimRepository _repo;

    public DenyClaimHandler(IClaimRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(DenyClaimCommand cmd, CancellationToken ct = default)
    {
        // ----------------------------
        // 1) Validation
        // ----------------------------
        if (cmd.ClaimId == Guid.Empty)
            throw new ArgumentException("ClaimId is required.", nameof(cmd.ClaimId));

        if (string.IsNullOrWhiteSpace(cmd.Actor))
            throw new ArgumentException("Actor is required.", nameof(cmd.Actor));

        if (string.IsNullOrWhiteSpace(cmd.DenialReason))
            throw new ArgumentException("DenialReason is required.", nameof(cmd.DenialReason));

        // ----------------------------
        // 2) Load claim
        // ----------------------------
        var claim = await _repo.GetById(cmd.ClaimId, ct);
        if (claim is null)
            throw new InvalidOperationException($"Claim {cmd.ClaimId} not found.");

        var actor = cmd.Actor.Trim();
        var now = DateTime.UtcNow;

        var fromStatus = claim.Status;

        // ----------------------------
        // 3) Domain action
        // ----------------------------
        claim.Deny(cmd.DenialReason.Trim(), actor, now);

        // ----------------------------
        // 4) Audit
        // ----------------------------
        _repo.AddHistory(new ClaimHistory(
            claim.Id,
            fromStatus,
            claim.Status,
            actor,
            now,
            $"Denied: {cmd.DenialReason.Trim()}"
        ));

        // ----------------------------
        // 5) Save
        // ----------------------------
        await _repo.SaveChanges(ct);
    }
}