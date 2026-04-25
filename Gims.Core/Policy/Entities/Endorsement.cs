using Gims.Core.Policy.Enums;

namespace Gims.Core.Policy.Entities;

public sealed class Endorsement
{
    public Guid Id { get; } = Guid.NewGuid();
    public EndorsementCategory Category { get; }
    public EndorsementState State { get; private set; } = EndorsementState.Draft;
    public DateOnly RequestedEffectiveDate { get; }
    public string Reason { get; }

    public Endorsement(EndorsementCategory category,
        DateOnly requestedEffectiveDate, 
        string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Reason cannot be empty.", nameof(reason));
        Category = category;
        RequestedEffectiveDate = requestedEffectiveDate;
        Reason = reason;
    }


    public void Approve()
    {
        if (State != EndorsementState.Draft)
            throw new InvalidOperationException("Only Draft endorsements may be approved.");

        State = EndorsementState.Approved;
    }


    public void MakeEffective()
    {
        if (State != EndorsementState.Approved) throw new InvalidOperationException("Only Approved may be made Effective.");
        State = EndorsementState.Effective;
    }
     public bool IsActiveWorkItem()
            => State == EndorsementState.Draft
            || State == EndorsementState.Approved;
 }