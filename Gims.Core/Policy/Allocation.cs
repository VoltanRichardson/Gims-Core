namespace Gims.Core.Policy.Finance;

public sealed class Allocation
{
    public decimal Gross { get; }
    public decimal Retained { get; }
    public decimal Ceded { get; }

    public Allocation(decimal gross, decimal retained, decimal ceded)
    {
        Gross = gross;
        Retained = retained;
        Ceded = ceded;
    }
}