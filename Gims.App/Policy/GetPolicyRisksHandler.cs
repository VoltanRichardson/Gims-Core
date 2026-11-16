using Gims.Contracts.Policy;
using Gims.Core.Policy.Entities.Risk;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Gims.App.Policy
{
    public class GetPolicyRisksHandler
    {
        private readonly GimsDbContext _db;

        public GetPolicyRisksHandler(GimsDbContext db)
        {
            _db = db;
        }

        public async Task<List<PolicyRiskDto>> Handle(Guid policyId)
        {
            var policy = await _db.Policies
                .Include(p => p.Versions)
                    .ThenInclude(v => v.Risks)
                .FirstOrDefaultAsync(p => p.Id == policyId);

            if (policy == null)
                return new();

            var currentVersion = policy.Versions
                .OrderByDescending(v => v.VersionNumber)
                .FirstOrDefault();

            if (currentVersion == null)
                return new();

            var risks = currentVersion.Risks;

            return risks
                .Select(r => new PolicyRiskDto
                {
                    Id = r.Id,
                    Description = r.Description,
                    SumInsured = r.SumInsured
                })
                .ToList();
        }
    }
}
