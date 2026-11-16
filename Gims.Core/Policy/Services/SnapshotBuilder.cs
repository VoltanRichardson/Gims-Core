using Gims.Core.Policy.Entities;
using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Finance;
using Gims.Core.Policy.ValueObjects;
using Gims.Core.Reinsurance;

namespace Gims.Core.Policy.Services;

public sealed class SnapshotBuilder
{
//    public PolicySnapshot BuildSnapshot(Gims.Core.Policy.Entities.Policy.Policy policy)

//    {
//        if (policy == null)
//            throw new ArgumentNullException(nameof(policy));

//        // ------------------------------------------------------------
//        // Extract Risks
//        // ------------------------------------------------------------
//        //var risks = policy.Risks
//        //    .Select(r => new PolicyRisk(r.Description, r.SumInsured))
//        //    .ToList();

//        // ------------------------------------------------------------
//        // Extract Coverages
//        // ------------------------------------------------------------
//        var coverages = policy.Coverages
//            .Select(c => new Coverage(
//                c.CoverageTypeId,
//                c.Name,
//                c.SumInsured,
//                c.Premium))
//            .ToList();

//        // ------------------------------------------------------------
//        // Treaty (future: resolve from repository)
//        // ------------------------------------------------------------
//        TreatyVersion? treatyVersion = null;

//        // ------------------------------------------------------------
//        // Allocation (future: allocation engine)
//        // ------------------------------------------------------------
//        Allocation? allocation = null;

//        // ------------------------------------------------------------
//        // Build Snapshot
//        // ------------------------------------------------------------
//        //var snapshot = new PolicySnapshot(
//        //    risks,
//        //    coverages,
//        //    treatyVersion,
//        //    allocation,
//        //    FinancialState.Draft
//        //);

//        //return snapshot;
//    }
}
