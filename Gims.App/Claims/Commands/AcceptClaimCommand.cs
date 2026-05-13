namespace Gims.App.Claims.Commands;

public sealed record AcceptClaimCommand(
    Guid ClaimId,
    string Actor
);