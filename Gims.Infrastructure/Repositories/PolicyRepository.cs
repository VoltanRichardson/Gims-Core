using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Interfaces;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Gims.Infrastructure.Repositories;

public sealed class PolicyRepository : IPolicyRepository
{
    private readonly GimsDbContext _context;

    public PolicyRepository(GimsDbContext context)
    {
        _context = context;
    }

    public async Task<Policy?> GetByIdAsync(Guid id)
    {
        return await _context.Policies
            .Include(p => p.Endorsements)
            .Include(p => p.Versions)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Policy policy)
    {
        await _context.Policies.AddAsync(policy);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Policy policy)
    {
        // In many EF aggregate cases, just SaveChangesAsync is enough if the entity
        // was loaded from the same DbContext. Keeping UpdateAsync explicit is fine for now.
        _context.Policies.Update(policy);
        await _context.SaveChangesAsync();
    }
}