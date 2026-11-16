using Gims.Core.Policy.Enums;
using Gims.Core.Policy.Finance;
using Gims.Core.Policy.PolicyHolders;
using Gims.Core.Policy.Entities.PolicyEndorsement;
using Gims.Core.Reinsurance;

namespace Gims.Core.Policy.Entities.Policy;

public sealed partial class Policy
{
    // ============================================================
    // REGION A: Identity & Lifecycle
    // ============================================================

    public Guid Id { get; private set; } = Guid.NewGuid();
    public string PolicyNumber { get; private set; }
    public string ProductCode { get; private set; }
    public PolicyTermType TermType { get; private set; }
    public PolicyStatus Status { get; private set; } = PolicyStatus.Draft;

    public DateTime CreatedDate { get; private set; }
    public DateTime? ActivatedDate { get; private set; }
    public DateTime? ExpiryDate { get; private set; }
    public DateTime? CancelledDate { get; private set; }

    // ============================================================
    // REGION B: PolicyHolder
    // ============================================================

    public PolicyHolder PolicyHolder { get; private set; }

    public void AssignPolicyHolder(PolicyHolder holder)
    {
        EnsurePolicyIsDraftOrAdministrativeChange();
        PolicyHolder = holder ?? throw new ArgumentNullException(nameof(holder));
    }

    // ============================================================
    // REGION C: Product & Coverage (OPTIONAL)
    // ============================================================

    // If you want coverages to move to PolicyVersion later, we can do that.
    private readonly List<Coverage> _coverages = new();
    public IReadOnlyList<Coverage> Coverages => _coverages;

    public void AssignProduct(string productCode)
    {
        EnsurePolicyIsDraftOrAdministrativeChange();

        if (string.IsNullOrWhiteSpace(productCode))
            throw new ArgumentException("Product code is required.", nameof(productCode));

        ProductCode = productCode;
    }

    // ============================================================
    // REGION D: Risk (REMOVED IN OPTION B)
    // ============================================================

    // ❌ Entire region removed — Policy no longer owns risks.

    // ============================================================
    // REGION E: Endorsements
    // ============================================================

    private readonly List<Endorsement> _endorsements = new();
    public IReadOnlyList<Endorsement> Endorsements => _endorsements;

    public Endorsement CreateEndorsement(
        EndorsementCategory category,
        EndorsementType type,
        DateTime effectiveDate,
        string reason)
    {
        EnsureNoPendingEndorsement();

        var endorsement = new Endorsement(
            category,
            type,
            effectiveDate,
            reason
        );

        _endorsements.Add(endorsement);
        return endorsement;
    }

    public void ApproveEndorsement(Guid endorsementId)
    {
        var endorsement = GetEndorsement(endorsementId);

        if (endorsement.Status != EndorsementStatus.Draft)
            throw new InvalidOperationException("Only draft endorsements can be approved.");

        endorsement.Approve();
    }

    // ============================================================
    // REGION F: Versions
    // ============================================================

    private readonly List<PolicyVersion> _versions = new();
    public IReadOnlyList<PolicyVersion> Versions => _versions;

    public void AddVersion(PolicyVersion version)
    {
        if (version == null)
            throw new ArgumentNullException(nameof(version));

        // Close previous version if needed
        var previous = GetCurrentVersionOrNull();
        if (previous != null && previous.EffectiveTo >= version.EffectiveFrom)
        {
            previous.SetEndDate(version.EffectiveFrom.AddDays(-1));
        }

        _versions.Add(version);
    }

    public PolicyVersion GetVersionAt(DateTime date)
    {
        var version = _versions
            .FirstOrDefault(v => v.EffectiveFrom <= date && v.EffectiveTo >= date);

        if (version == null)
            throw new InvalidOperationException("No PolicyVersion found for given date.");

        return version;
    }

    public PolicyVersion GetCurrentVersion()
    {
        if (!_versions.Any())
            throw new InvalidOperationException("Policy has no versions.");

        return _versions
            .OrderByDescending(v => v.VersionNumber)
            .First();
    }

    public PolicyVersion? GetCurrentVersionOrNull()
    {
        if (!_versions.Any())
            return null;

        return _versions
            .OrderByDescending(v => v.VersionNumber)
            .First();
    }

    public bool HasCoverageAt(DateTime date)
    {
        return _versions.Any(v => v.EffectiveFrom <= date && v.EffectiveTo >= date);
    }

    public PolicyVersion? GetActiveVersionOrNull(DateTime date)
    {
        return _versions.FirstOrDefault(v => v.EffectiveFrom <= date && v.EffectiveTo >= date);
    }

    // ============================================================
    // REGION G: Snapshot (REWRITTEN FOR OPTION B)
    // ============================================================

    public PolicySnapshot CreateSnapshot()
    {
        // Extract treaty (if any)
        var treatyVersionId = _endorsements
            .Where(e => e.Status == EndorsementStatus.Effective)
            .Select(e => e.SelectedTreatyVersionId)
            .FirstOrDefault();

        TreatyVersion? treatyVersion = null;

        // TODO: resolve treatyVersion from repository later

        Allocation? allocation = null;
        // TODO: allocation engine later

        return new PolicySnapshot(
            treatyVersion,
            allocation,
            FinancialState.Draft
        );
    }

    // ============================================================
    // REGION H: Audit
    // ============================================================

    private readonly List<PolicyAuditEntry> _auditTrail = new();
    public IReadOnlyList<PolicyAuditEntry> AuditTrail => _auditTrail;

    private void AddAudit(string action, string? details = null)
    {
        var entry = new PolicyAuditEntry(
            action,
            details,
            DateTime.UtcNow
        );

        _auditTrail.Add(entry);
    }

    // ============================================================
    // REGION I: State Machine & Domain Rules
    // ============================================================

    private void EnsurePolicyIsDraft()
    {
        if (Status != PolicyStatus.Draft)
            throw new InvalidOperationException("Operation only allowed in Draft state.");
    }

    private void EnsurePolicyIsActive()
    {
        if (Status != PolicyStatus.Active)
            throw new InvalidOperationException("Operation only allowed when Policy is Active.");
    }

    private void EnsurePolicyIsDraftOrAdministrativeChange()
    {
        if (Status == PolicyStatus.Draft)
            return;

        if (!HasPendingAdministrativeEndorsement())
            throw new InvalidOperationException("Administrative changes require an Administrative endorsement.");
    }

    private void EnsurePolicyIsDraftOrRiskOrCompositeChange()
    {
        if (Status == PolicyStatus.Draft)
            return;

        if (!HasPendingRiskOrCompositeEndorsement())
            throw new InvalidOperationException("Risk/Coverage changes require a Risk or Composite endorsement.");
    }

    private bool HasPendingAdministrativeEndorsement()
    {
        return _endorsements.Any(e =>
            e.Status == EndorsementStatus.Draft &&
            e.Category == EndorsementCategory.Administrative);
    }

    private bool HasPendingRiskOrCompositeEndorsement()
    {
        return _endorsements.Any(e =>
            e.Status == EndorsementStatus.Draft &&
            (
                e.Category == EndorsementCategory.AddRisk ||
                e.Category == EndorsementCategory.ModifyRisk ||
                e.Category == EndorsementCategory.RemoveRisk ||
                e.Category == EndorsementCategory.Composite
            ));
    }

    private void EnsureNoPendingEndorsement()
    {
        if (_endorsements.Any(e => e.Status == EndorsementStatus.Draft))
            throw new InvalidOperationException("There is already a pending endorsement.");
    }

    public Endorsement GetEndorsement(Guid endorsementId)
    {
        var endorsement = _endorsements.FirstOrDefault(e => e.Id == endorsementId);

        if (endorsement == null)
            throw new InvalidOperationException("Endorsement not found.");

        return endorsement;
    }

    public PolicyVersion ApplyEndorsement(Guid endorsementId, PolicySnapshot snapshot)
    {
        var endorsement = GetEndorsement(endorsementId)
            ?? throw new InvalidOperationException("Endorsement not found.");

        endorsement.MakeEffective();

        //var newVersion = PolicyVersion.CreateNextVersion(this, snapshot);

        //_versions.Add(newVersion);

        //return newVersion;
    }


    // EF constructor
    private Policy() { }

    public Policy(
        string policyNumber,
        string productCode,
        PolicyTermType termType,
        DateTime createdDate)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
            throw new ArgumentException("Policy number is required.", nameof(policyNumber));

        if (string.IsNullOrWhiteSpace(productCode))
            throw new ArgumentException("Product code is required.", nameof(productCode));

        PolicyNumber = policyNumber;
        ProductCode = productCode;
        TermType = termType;
        CreatedDate = createdDate;
        Status = PolicyStatus.Draft;
    }
}
