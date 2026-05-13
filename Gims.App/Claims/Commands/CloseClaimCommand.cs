namespace Gims.App.Claims.Commands;

public sealed record CloseClaimCommand(Guid ClaimId, string Actor);