using Gims.Contracts.Policy;
using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyRisk;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

public class GetPolicySummaryHandler
{
    private readonly GimsDbContext _db;

    public GetPolicySummaryHandler(GimsDbContext db)
    {
        _db = db;
    }

    public async Task<PolicySummaryDto?> Handle(Guid id)
    {
        var policy = await _db.Policies
            .Include(p => p.Versions)
            .Include(p => p.Endorsements)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (policy == null)
            return null;

        var versions = policy.Versions ?? Enumerable.Empty<PolicyVersion>();
        var endorsements = policy.Endorsements ?? Enumerable.Empty<Endorsements>();


        var currentVersion = versions
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefault();

        var risks = currentVersion?.Snapshot?.Risks
    ?? Enumerable.Empty<PolicyRisk>();

        var latestEndorsement = endorsements
            .OrderByDescending(e => e.RequestedEffectiveDate)
            .FirstOrDefault();

        return new PolicySummaryDto
        {
            PolicyId = policy.Id,
            PolicyNumber = policy.PolicyNumber ?? "N/A",
            //CustomerName = policy.PolicyHolder?.Name ?? "N/A",

            Status = currentVersion != null
                ? "Active"
                : latestEndorsement != null
                    ? latestEndorsement.Status.ToString()
                    : "Draft",

            VersionCount = versions.Count(),

            EffectiveDate = currentVersion?.EffectiveFrom,
            ExpiryDate = currentVersion?.EffectiveTo,

            EndorsementCount = endorsements.Count(),
            LatestEndorsementId = latestEndorsement?.Id,
            LatestEndorsementStatus = latestEndorsement?.Status.ToString(),

            RiskCount = risks.Count(),
            TotalRiskValue = risks.Sum(r => r.SumInsured),
            MainRiskType = risks.Any()
                ? risks.First().Description: "",

            HasCoverage = currentVersion != null,

            GrossPremium = 0,
            CededPremium = 0,

            CurrentBalance = 0,
            LastPaymentDate = null,
            NextDueDate = null
        };
    }
}
