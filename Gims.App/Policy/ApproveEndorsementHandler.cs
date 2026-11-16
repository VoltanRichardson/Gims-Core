using Gims.App.Policy;
using Gims.Core.Policy.Interfaces;

public class ApproveEndorsementHandler
{
    private readonly IPolicyRepository _repo;

    public ApproveEndorsementHandler(IPolicyRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(ApproveEndorsementCommand cmd)
    {
        var policy = await _repo.GetByIdAsync(cmd.PolicyId)
                     ?? throw new InvalidOperationException("Policy not found.");

        policy.ApproveEndorsement(cmd.EndorsementId);

        await _repo.UpdateAsync(policy);
    }
}