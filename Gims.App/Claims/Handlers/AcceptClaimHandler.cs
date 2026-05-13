using Gims.App.Claims.Commands;
using Gims.Core.Claims.Entities;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Gims.App.Claims.Handlers;

public sealed class AcceptClaimHandler
{
    private readonly GimsDbContext _db;

    public AcceptClaimHandler(GimsDbContext db) => _db = db;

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
        var claim = await _db.Claims.SingleOrDefaultAsync(x => x.Id == cmd.ClaimId, ct);
        if (claim is null)
            throw new InvalidOperationException($"Claim {cmd.ClaimId} not found.");

        var now = DateTime.UtcNow; 
        var fromStatus = claim.Status;
        var actor = cmd.Actor.Trim();

        claim.Accept(actor,now);

        // ----------------------------
        // 3.1) Audit trail
        // ----------------------------
        _db.ClaimHistories.Add(new ClaimHistory(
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
        await _db.SaveChangesAsync(ct);
    }
}