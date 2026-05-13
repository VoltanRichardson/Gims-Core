namespace Gims.App.Claims.Commands;

public sealed record DenyClaimCommand(
    Guid ClaimId,
    string DenialReason,
    string Actor
);