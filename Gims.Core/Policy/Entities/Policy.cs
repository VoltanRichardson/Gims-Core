using Gims.Core.Policy.Entities;
using Gims.Core.Policy.Enums;

namespace Gims.Core.Policy.Entities;

public sealed class Policy
{
    public Guid Id { get; } = Guid.NewGuid();
    public string PolicyNumber { get; }

    private readonly List<Endorsement> _endorsements = new();
    private readonly List<PolicyVersion> _versions = new();

    public IReadOnlyList<Endorsement> Endorsements => _endorsements;
    public IReadOnlyList<PolicyVersion> Versions => _versions;

    public Policy(string policyNumber)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
            throw new ArgumentException("Policy number is required", nameof(policyNumber));

        PolicyNumber = policyNumber;
    }

    // -----------------------------------
    // Create initial version (policy inception)
    // -----------------------------------
    public PolicyVersion CreateInitialVersion(DateOnly from, DateOnly to)
    {
        if (_versions.Any())
            throw new InvalidOperationException("Initial version already created.");

        var version = new PolicyVersion(
            versionNumber: 1,
            from: from,
            to: to,
            createdByEndorsementId: Guid.Empty // no endorsement for initial
        );

        _versions.Add(version);
        return version;
    }

    // -----------------------------------
    // Add endorsement (Draft)
    // -----------------------------------
    public Endorsement CreateEndorsement(
        EndorsementCategory category,
        DateOnly requestedEffectiveDate,
        string reason)
    {
        var endorsement = new Endorsement(category, requestedEffectiveDate, reason);
        _endorsements.Add(endorsement);
        return endorsement;
    }

    // -----------------------------------
    // Make endorsement effective → creates new PolicyVersion
    // -----------------------------------
    public PolicyVersion ApplyEndorsement(Guid endorsementId)
    {
        var endorsement = _endorsements.FirstOrDefault(e => e.Id == endorsementId)
            ?? throw new InvalidOperationException("Endorsement not found.");

        if (endorsement.State != EndorsementState.Approved)
            throw new InvalidOperationException("Only approved endorsements can be applied.");

        // enforce effectivity lifecycle
        endorsement.MakeEffective();

        var nextVersionNumber = _versions.Count + 1;

        var latestVersion = _versions.OrderByDescending(v => v.VersionNumber).First();

        var newVersion = new PolicyVersion(
            versionNumber: nextVersionNumber,
            from: endorsement.RequestedEffectiveDate,
            to: latestVersion.EffectiveTo,
            createdByEndorsementId: endorsement.Id
        );

        _versions.Add(newVersion);

        return newVersion;
    }

    // -----------------------------------
    // Find version by loss date (used by claims)
    // -----------------------------------
    public PolicyVersion GetVersionAt(DateOnly date)
    {
        var version = _versions
            .FirstOrDefault(v => v.EffectiveFrom <= date && v.EffectiveTo >= date);

        if (version == null)
            throw new InvalidOperationException("No PolicyVersion found for given date.");

        return version;
    }
}
