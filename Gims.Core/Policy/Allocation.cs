using Gims.Core.Reinsurance;

namespace Gims.Core.Policy.Finance;

public sealed class Allocation
{
    public decimal Gross { get; private set; }
    public decimal Retained { get; private set; }
    public decimal Ceded { get; private set; }
    private Allocation() { }
    public Allocation(decimal gross, decimal retained, decimal ceded)
    {
        if (gross < 0 || retained < 0 || ceded < 0)
            throw new ArgumentException("Values must be non-negative.");

        Gross = gross;
        Retained = retained;
        Ceded = ceded;
    }

    public static Allocation Empty()
    {
        return new Allocation(
            0,
            0,
            0
        );
    }
}