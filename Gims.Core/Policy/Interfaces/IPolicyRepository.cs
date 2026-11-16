using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;

namespace Gims.Core.Policy.Interfaces;

public interface IPolicyRepository
{
    Task<PolicyEntity?> GetByIdAsync(Guid id);
    Task AddAsync(PolicyEntity policy);
    Task UpdateAsync(PolicyEntity policy);
}