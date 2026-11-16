using Gims.Contracts.Policy;
using Gims.Infrastructure;
using Gims.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

public class GetPoliciesHandler
{
    private readonly GimsDbContext _db;

    public GetPoliciesHandler(GimsDbContext db)
    {
        _db = db;
    }

    public async Task<List<PolicyVm>> Handle()
    {
        return await _db.Policies
            .Select(p => new PolicyVm
            {
                PolicyId = p.Id,
                PolicyNumber = p.PolicyNumber,

                // ✅ Temporary placeholders
                CustomerName = "N/A",
                ProductName = "N/A",
                Status = p.Versions.Any() 
                ? p.GetCurrentVersion().ToString() : "Draft"

            })
            .ToListAsync();
    }
}