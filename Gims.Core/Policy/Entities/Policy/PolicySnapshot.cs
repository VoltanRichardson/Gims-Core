using Gims.Core.Policy.Finance;
using Gims.Core.Reinsurance;

namespace Gims.Core.Policy.Entities.Policy;

public sealed class PolicySnapshot
{
    public TreatyVersion? TreatyVersion { get; private set; }
    public Allocation? Allocation { get; private set; }
    public FinancialState FinancialState { get; private set; }

    private PolicySnapshot() { } // EF

    public PolicySnapshot(
        TreatyVersion? treatyVersion,
        Allocation? allocation,
        FinancialState financialState)
    {
        TreatyVersion = treatyVersion;
        Allocation = allocation;
        FinancialState = financialState;
    }
}
