using Gims.App.Claims.Commands;
using Gims.Core.Claims.Entities;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Gims.App.Claims.Handlers;

public sealed class DenyClaimHandler
{
    private readonly GimsDbContext _db;

    public DenyClaimHandler(GimsDbContext db) => _db = db;

    public async Task Handle(DenyClaimCommand cmd, CancellationToken ct = default)
    {
        // 1) Validation
        if (cmd.ClaimId == Guid.Empty)
            throw new ArgumentException("ClaimId is required.", nameof(cmd.ClaimId));

        if (string.IsNullOrWhiteSpace(cmd.Actor))
            throw new ArgumentException("Actor is required.", nameof(cmd.Actor));

        if (string.IsNullOrWhiteSpace(cmd.DenialReason))
            throw new ArgumentException("DenialReason is required.", nameof(cmd.DenialReason));

        // 2) Load claim
        var claim = await _db.Claims.SingleOrDefaultAsync(x => x.Id == cmd.ClaimId, ct);
        if (claim is null)
            throw new InvalidOperationException($"Claim {cmd.ClaimId} not found.");

        var actor = cmd.Actor.Trim();
        var now = DateTime.UtcNow;

        var fromStatus = claim.Status;

        // 3) Domain action
        claim.Deny(cmd.DenialReason.Trim(), actor, now);

        // 4) Audit
        _db.ClaimHistories.Add(new ClaimHistory(
            claim.Id,
            fromStatus,
            claim.Status,
            actor,
            now,
            $"Denied: {cmd.DenialReason.Trim()}"
        ));

        await _db.SaveChangesAsync(ct);
    }
}
