using Gims.Core.Policy.Enums;

namespace Gims.Core.Policy.Entities.PolicyEndorsement;

public sealed class Endorsement
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public EndorsementCategory Category { get; private set; }
    public EndorsementType Type { get; private set; }
    public EndorsementStatus Status { get; private set; } = EndorsementStatus.Draft;
    public bool IsApproved => Status == EndorsementStatus.Approved;
    public bool IsEffective => Status == EndorsementStatus.Effective;
    public DateTime RequestedEffectiveDate { get; private set; }
    public string Reason { get; private set; }

    // -----------------------------------
    // Treaty selection
    // -----------------------------------
    public Guid? SelectedTreatyId { get; private set; }
    public Guid? SelectedTreatyVersionId { get; private set; }

    // -----------------------------------
    // Risk grouping
    // -----------------------------------
    public string? RiskGroup { get; private set; }

    // -----------------------------------
    // Risk items
    // -----------------------------------
    private readonly List<Risk.RiskItem> _risks = new();
    public IReadOnlyList<Risk.RiskItem> Risks => _risks;
    public void SetRisks(IEnumerable<Risk.RiskItem> risks)
    {
        EnsureDraft();
        _risks.Clear();
        _risks.AddRange(risks);
    }

    // -----------------------------------
    // Risk grouping (financial pooling)
    // -----------------------------------

    public bool IsPending =>
        Status == EndorsementStatus.Draft ||
        Status == EndorsementStatus.Approved;

    // -----------------------------------
    // EF Core constructor
    // -----------------------------------
    private Endorsement() { }

    // -----------------------------------
    // Domain constructor (downstream expects 4 parameters)
    // -----------------------------------
    public Endorsement(
        EndorsementCategory category,
        EndorsementType type,
        DateTime requestedEffectiveDate,
        string reason)
    {
        Category = category;
        Type = type;
        RequestedEffectiveDate = requestedEffectiveDate;
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    // -----------------------------------
    // Risk management
    // -----------------------------------
    public void AddRisk(Risk.RiskItem risk)
    {
        EnsureDraft();

        if (risk == null)
            throw new ArgumentNullException(nameof(risk));

        _risks.Add(risk);
    }

    public void RemoveRisk(Guid riskId)
    {
        EnsureDraft();

        var risk = _risks.FirstOrDefault(r => r.Id == riskId);
        if (risk != null)
            _risks.Remove(risk);
    }

    // -----------------------------------
    // Treaty selection
    // -----------------------------------
    public void SelectTreaty(Guid treatyId, Guid treatyVersionId)
    {
        EnsureDraft();

        SelectedTreatyId = treatyId;
        SelectedTreatyVersionId = treatyVersionId;
    }

    // -----------------------------------
    // Risk Group assignment
    // -----------------------------------
    public void AssignRiskGroup(string group)
    {
        EnsureDraft();
        RiskGroup = group;
    }

    // -----------------------------------
    // Lifecycle
    // -----------------------------------
    public void Approve()
    {
        if (Status != EndorsementStatus.Draft)
            throw new InvalidOperationException("Only draft endorsements can be approved.");

        Status = EndorsementStatus.Approved;
    }

    public void MakeEffective()
    {
        if (Status != EndorsementStatus.Approved)
            throw new InvalidOperationException("Only approved endorsements can be made effective.");

        Status = EndorsementStatus.Effective;
    }

    // -----------------------------------
    // Guards
    // -----------------------------------
    private void EnsureDraft()
    {
        if (Status != EndorsementStatus.Draft)
            throw new InvalidOperationException("Changes are only allowed in Draft state.");
    }
}
