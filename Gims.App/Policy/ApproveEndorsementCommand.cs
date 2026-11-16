namespace Gims.App.Policy;

public record ApproveEndorsementCommand(
    Guid PolicyId,
    Guid EndorsementId
);