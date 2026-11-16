using Gims.Contracts.Policy;
using Gims.Core.Policy.Enums;

namespace Gims.App.Policy;

public record CreateEndorsementCommand(
    Guid PolicyId,
    EndorsementCategory Category,
    EndorsementType Type,
    DateTime EffectiveDate,
    string Reason,
    List<RiskInputDto> Risks
);