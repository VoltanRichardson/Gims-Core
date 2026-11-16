using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Gims.App.Policy;

public class CreateEndorsementHandler
{
    private readonly IPolicyRepository _repo;

    public CreateEndorsementHandler(IPolicyRepository repo)
    {
        _repo = repo;
    }

    public async Task<Guid> Handle(CreateEndorsementCommand cmd)
    {
        var policy = await _repo.GetByIdAsync(cmd.PolicyId)
                     ?? throw new InvalidOperationException("Policy not found.");

        var endorsement = policy.CreateEndorsement(
            cmd.Category,
            cmd.Type,
            cmd.EffectiveDate,
            cmd.Reason
        );


        // ✅ Convert DTO → Domain
        var risks = cmd.Risks.Select(r =>
            new PolicyRisk(r.Description, r.SumInsured)
        ).ToList();

        endorsement.SetRisks(risks);

        await _repo.UpdateAsync(policy);

        return endorsement.Id;
    }
}