using Gims.Contracts.Policy;
using Gims.Core.Policy.Entities.Policy;
using Gims.Infrastructure.EF;
using Gims.Core.Policy.Enums;
using Gims.Core.Party;
using Gims.Core.Policy;
using Gims.Core.Policy.PolicyHolders;

public class CreatePolicyHandler
{
    private readonly GimsDbContext _db;

    public CreatePolicyHandler(GimsDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreatePolicyRequest request)
    {
        var termType = Enum.Parse<PolicyTermType>(request.TermType);

        // Build ContactInfo
        var contactInfo = new ContactInfo(
            request.PolicyHolder.Email,
            request.PolicyHolder.Phone,
            new Address(
                request.PolicyHolder.AddressLine1,
                request.PolicyHolder.AddressLine2,
                request.PolicyHolder.City,
                request.PolicyHolder.Parish,
                request.PolicyHolder.Country
            )
        );

        // Determine Party type
        Party party = request.PolicyHolder.Type switch
        {
            "Individual" => new Person(
                request.PolicyHolder.FirstName,
                request.PolicyHolder.LastName,
                contactInfo,
                request.PolicyHolder.DateOfBirth
            ),

            "Organization" => new Organization(
                request.PolicyHolder.Name,
                request.PolicyHolder.TradeName,
                contactInfo
            ),

            _ => throw new InvalidOperationException("Unsupported PolicyHolder type.")
        };

        // Create PolicyHolder
        var policyHolder = new PolicyHolder(
            party,
            DateTime.UtcNow
        );

        // Create Policy
        var policy = new Policy(
            request.PolicyNumber,
            request.ProductCode,
            termType,
            DateTime.UtcNow
        );

        // Assign PolicyHolder
        policy.AssignPolicyHolder(policyHolder);

        // Persist
        _db.Policies.Add(policy);
        await _db.SaveChangesAsync();

        return policy.Id;
    }
}
