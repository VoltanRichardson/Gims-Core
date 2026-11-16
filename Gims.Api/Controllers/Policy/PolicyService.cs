using Gims.Core.Policy.Entities;
using Gims.Core.Policy.Entities.PolicyRisk;
using Gims.Core.Policy.Enums;
using Gims.Core.Policy.Finance;
using Gims.Core.Reinsurance;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Gims.Api.Policy
{
    public class PolicyService
    {
        private readonly GimsDbContext _db;

        public PolicyService(GimsDbContext db)
        {
            _db = db;
        }

        // ✅ CREATE ENDORSEMENT
        public async Task<Guid> CreateEndorsementAsync(Guid policyId)
        {

            var policy = await _db.Policies
                .Include(p => p.Endorsements)
                .FirstAsync(p => p.Id == policyId);

            var endorsement = policy.CreateEndorsement(
                EndorsementCategory.NewBusiness,
                EndorsementType.NewBusiness,
                DateTime.UtcNow,
                "Initial endorsement"
            );

            Console.WriteLine($">>> Before SaveChanges: endorsementId={endorsement.Id}");

            await _db.SaveChangesAsync();

            Console.WriteLine($">>> After SaveChanges");

            return endorsement.Id;
        }

        // ✅ APPROVE ENDORSEMENT
        public async Task ApproveEndorsementAsync(Guid policyId, Guid endorsementId)
        {
            var policy = await _db.Policies
                .Include(p => p.Endorsements)
                .FirstAsync(p => p.Id == policyId);

            var endorsement = policy.Endorsements
                .FirstOrDefault(e => e.Id == endorsementId)
                ?? throw new InvalidOperationException("Endorsement not found.");

            endorsement.Approve();

            Console.WriteLine($">>> ApproveEndorsement start: policyId={policyId}, endorsementId={endorsementId}");

            await _db.SaveChangesAsync();

            Console.WriteLine($">>> Approve saved");

        }

        public async Task MakeEffectiveAsync(Guid policyId, Guid endorsementId)
        {   
            var policy = await _db.Policies
              .Include(p => p.Endorsements)
              .Include(p => p.Versions)
              .FirstAsync(p => p.Id == policyId);

            var endorsement = policy.Endorsements
              .FirstOrDefault(e => e.Id == endorsementId)
              ?? throw new InvalidOperationException("Endorsement not found");

            //// ✅ Build a SIMPLE snapshot (Phase 1)
            var snapshot = new PolicySnapshot(
                risks: new List<PolicyRisk>(),
                coverages: new List<Coverage>(),          // ✅ NEW
                treaty: TreatyVersion.Empty(),
                allocation: Allocation.Empty(),
                financialState: FinancialState.Initialized
            );
            // ✅ Use domain method (this creates Version)
            policy.ApplyEndorsement(endorsementId, snapshot);

            await _db.SaveChangesAsync();
        }
    }
}
