using Gims.App.Claims.Commands;
using Gims.App.Claims.Interfaces;

namespace Gims.App.Claims.Handlers;

public sealed class CloseClaimHandler
{
    private readonly IClaimRepository _repo;

    public CloseClaimHandler(IClaimRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(CloseClaimCommand cmd, CancellationToken ct = default)
    {
        // ----------------------------
        // 1) Validation
        // ----------------------------
        if (cmd.ClaimId == Guid.Empty)
            throw new ArgumentException("ClaimId is required.", nameof(cmd.ClaimId));

        if (string.IsNullOrWhiteSpace(cmd.Actor))
            throw new ArgumentException("Actor is required.", nameof(cmd.Actor));
    }        // ----------------------------
             // 2) Load claim
             // ----------------------------
}
