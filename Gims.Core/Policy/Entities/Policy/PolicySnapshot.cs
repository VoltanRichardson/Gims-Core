using Gims.Core.Policy.Entities.Risk;
using Gims.Core.Policy.Finance;
using Gims.Core.Reinsurance;

namespace Gims.Core.Policy.Entities.Policy;

public sealed class PolicySnapshot
{
    public IReadOnlyList<PolicyRisk> Risks { get; }
    public TreatyVersion Treaty { get; }
    public Allocation Allocation { get; }
    public FinancialState FinancialState { get; }

    public PolicySnapshot(
        IReadOnlyList<PolicyRisk> risks,
        TreatyVersion treaty,
        Allocation allocation,
        FinancialState financialState)
    {
        Risks = risks ?? throw new ArgumentNullException(nameof(risks));
        Treaty = treaty ?? throw new ArgumentNullException(nameof(treaty));
        Allocation = allocation ?? throw new ArgumentNullException(nameof(allocation));
        FinancialState = financialState;
    }
}