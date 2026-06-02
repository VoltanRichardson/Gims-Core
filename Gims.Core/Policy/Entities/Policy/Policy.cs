using Gims.Core.Policy.Entities.PolicyEndorsement;
using Gims.Core.Policy.Enums;

namespace Gims.Core.Policy.Entities.Policy;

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
    // Create Draft Endorsement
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
    // Apply Endorsement → Creates new version with snapshot
    // -----------------------------------
    public PolicyVersion ApplyEndorsement(
        Guid endorsementId,
        PolicySnapshot snapshot)
    {
        var endorsement = _endorsements.FirstOrDefault(e => e.Id == endorsementId)
            ?? throw new InvalidOperationException("Endorsement not found.");

        if (endorsement.State != EndorsementState.Approved)
            throw new InvalidOperationException("Only approved endorsements can be applied.");

        if (snapshot == null)
            throw new ArgumentNullException(nameof(snapshot));

        // ✅ Enforce lifecycle
        endorsement.MakeEffective();

        var nextVersionNumber = _versions.Count == 0 ? 1 : _versions.Max(v => v.VersionNumber) + 1;

        var newVersion = new PolicyVersion(
            versionNumber: nextVersionNumber,
            from: endorsement.RequestedEffectiveDate,
            to: ResolveEndDate(),
            createdByEndorsementId: endorsement.Id,
            snapshot: snapshot
        );

        _versions.Add(newVersion);

        return newVersion;
    }

    // -----------------------------------
    // Resolve version by date (Claims, Billing)
    // -----------------------------------
    public PolicyVersion GetVersionAt(DateOnly date)
    {
        var version = _versions
            .FirstOrDefault(v => v.EffectiveFrom <= date && v.EffectiveTo >= date);

        if (version == null)
            throw new InvalidOperationException("No PolicyVersion found for given date.");

        return version;
    }

    // -----------------------------------
    // Current active version
    // -----------------------------------
    public PolicyVersion GetCurrentVersion()
    {
        if (!_versions.Any())
            throw new InvalidOperationException("Policy has no versions.");

        return _versions
            .OrderByDescending(v => v.VersionNumber)
            .First();
    }

    private DateOnly ResolveEndDate()
    {
        if (!_versions.Any())
            return DateOnly.FromDateTime(DateTime.Today).AddYears(1);

        return _versions.Max(v => v.EffectiveTo);
    }

}