using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;
using Gims.Core.Policy.Entities.Risk;
using Gims.Core.Policy.Finance;
using Gims.Core.Reinsurance;

namespace Gims.Core.Policy;

public static class PolicyVersionBuilder
{
    /// <summary>
    /// Builds a new PolicyVersion from the current Policy + Endorsement
    /// Phase 1: simple in-term version (no renewal, no term change)
    /// </summary>
    public static PolicyVersion BuildInTermVersion(Policyold policy, Endorsement endorsement)
    {
        if (policy is null) throw new ArgumentNullException(nameof(policy));
        if (endorsement is null) throw new ArgumentNullException(nameof(endorsement));

        // -----------------------------------
        // Determine next version number
        // -----------------------------------
        var nextVersionNumber =
            policy.Versions.Any()
                ? policy.Versions.Max(v => v.VersionNumber) + 1
                : 1;

        // -----------------------------------
        // Policy period → DateOnly
        // -----------------------------------
        var from = DateOnly.FromDateTime(policy.PolicyPeriod.StartDate);
        var to = DateOnly.FromDateTime(policy.PolicyPeriod.EndDate);

        // -----------------------------------
        // Build Snapshot (Phase 1)
        // -----------------------------------

        // ✅ Use real endorsement risks
        var risks = endorsement.Risks.ToList();

        // ✅ TEMP: placeholder treaty (will replace later)
        var treaty = new TreatyVersion(
            Guid.NewGuid(),
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1),
            "Default",
            "{}"
        );

        // ✅ TEMP: placeholder allocation
        var allocation = new Allocation(
            gross: risks.Sum(r => r.SumInsured), // slightly meaningful ✅
            retained: 0,
            ceded: 0
        );

        // ✅ Financial state starts as Draft
        var financialState = FinancialState.Draft;

        var snapshot = new PolicySnapshot(
            risks,
            treaty,
            allocation,
            financialState
        );

        // -----------------------------------
        // Create PolicyVersion (REQUIRED snapshot ✅)
        // -----------------------------------
        return new PolicyVersion(
            nextVersionNumber,
            from,
            to,
            endorsement.Id,
            snapshot
        );
    }
}
