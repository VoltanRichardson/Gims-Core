using Gims.Core.Policy.Entities;
using System;
using System.Linq;

namespace Gims.Core.Policy;

public static class PolicyVersionBuilders
{
    public static PolicyVersion BuildInTermVersion(Policy policy, Endorsement endorsement)
    {
        if (policy is null) throw new ArgumentNullException(nameof(policy));
        if (endorsement is null) throw new ArgumentNullException(nameof(endorsement));

        var nextVersionNumber =
            policy.Versions.Any()
                ? policy.Versions.Max(v => v.VersionNumber) + 1
                : 1;

        // PolicyPeriod is DateTime-based in your existing model
        var from = DateOnly.FromDateTime(policy.PolicyPeriod.StartDate);
        var to = DateOnly.FromDateTime(policy.PolicyPeriod.EndDate);

        // Positional args to match your PolicyVersion constructor (avoid CS1739)
        return new PolicyVersion(nextVersionNumber, from, to, endorsement.Id);
    }
}