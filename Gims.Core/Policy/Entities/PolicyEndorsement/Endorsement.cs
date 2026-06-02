using Gims.Core.Policy.Entities.Risk;
using Gims.Core.Reinsurance;
using Gims.Core.Policy.Enums;

namespace Gims.Core.Policy.Entities.PolicyEndorsement;

public sealed class Endorsement
{
    public Guid Id { get; } = Guid.NewGuid();

    public EndorsementCategory Category { get; }
    public DateOnly RequestedEffectiveDate { get; }

    public string Reason { get; }

    public EndorsementState State { get; private set; } = EndorsementState.Draft;

    // -----------------------------------
    // Risk input (editable in Draft)
    // -----------------------------------
    private readonly List<PolicyRisk> _risks = new();
    public IReadOnlyList<PolicyRisk> Risks => _risks;

    // -----------------------------------
    // Treaty selection (applied at endorsement)
    // -----------------------------------
    public Guid? SelectedTreatyId { get; private set; }
    public Guid? SelectedTreatyVersionId { get; private set; }

    // -----------------------------------
    // Risk grouping (financial pooling)
    // -----------------------------------
    public string? RiskGroup { get; private set; }
    public bool IsPending =>
    State == EndorsementState.Draft ||
    State == EndorsementState.Approved;

    private Endorsement() { } // EF Core

    public Endorsement(
        EndorsementCategory category,
        DateOnly requestedEffectiveDate,
        string reason)
    {
        Category = category;
        RequestedEffectiveDate = requestedEffectiveDate;
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    // -----------------------------------
    // Risk management
    // -----------------------------------
    public void AddRisk(PolicyRisk risk)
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
        if (State != EndorsementState.Draft)
            throw new InvalidOperationException("Only draft endorsements can be approved.");

        State = EndorsementState.Approved;
    }

    public void MakeEffective()
    {
        if (State != EndorsementState.Approved)
            throw new InvalidOperationException("Only approved endorsements can be made effective.");

        State = EndorsementState.Effective;
    }

    // -----------------------------------
    // Guards
    // -----------------------------------
    private void EnsureDraft()
    {
        if (State != EndorsementState.Draft)
            throw new InvalidOperationException("Changes are only allowed in Draft state.");
    }
}