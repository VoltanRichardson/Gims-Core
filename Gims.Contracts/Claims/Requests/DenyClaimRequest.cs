namespace Gims.Contracts.Claims.Requests;

public sealed record DenyClaimRequest(string DenialReason, string Actor);