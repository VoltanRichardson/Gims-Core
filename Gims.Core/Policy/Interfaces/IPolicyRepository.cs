namespace Gims.Core.Policy.Interfaces;

public interface IPolicyRepository
{
    Task<Policyold?> GetByIdAsync(Guid id);
    Task AddAsync(Policyold policy);
    Task UpdateAsync(Policyold policy);
}