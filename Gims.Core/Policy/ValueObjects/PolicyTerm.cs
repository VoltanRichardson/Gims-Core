namespace Gims.Core.Policy.ValuObjects;

public sealed record PolicyTerm(DateOnly Start, DateOnly End)
{
    public static PolicyTerm Create(DateOnly start, DateOnly end)
    {
        if (end < start) throw new ArgumentException("Term End cannot be before start.");
        var maxEnd = start.AddYears(1).AddDays(-1);
        if (end > maxEnd) throw new ArgumentException("Coverage window cannot exceed one policy year (or part thereof).");
        return new PolicyTerm(start, end);
    }
}