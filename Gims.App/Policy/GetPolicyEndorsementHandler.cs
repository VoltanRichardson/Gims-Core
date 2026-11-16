using Gims.Contracts.Policy;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Gims.App.Policy
{
    public class GetPolicyEndorsementsHandler
    {
        private readonly GimsDbContext _db;

        public GetPolicyEndorsementsHandler(GimsDbContext db)
        {
            _db = db;
        }

        public async Task<List<PolicyEndorsementDto>> Handle(Guid policyId)
        {
            var policy = await _db.Policies
                .Include(p => p.Endorsements)
                .FirstOrDefaultAsync(p => p.Id == policyId);

            if (policy == null)
                return new();

            return policy.Endorsements
                .OrderByDescending(e => e.RequestedEffectiveDate)
                .Select(e => new PolicyEndorsementDto
                {
                    Id = e.Id,
                    Category = e.Category.ToString(),
                    Type = e.Type.ToString(),
                    Status = e.Status.ToString(),
                    EffectiveDate = e.RequestedEffectiveDate
                })
                .ToList();
        }
    }
}
