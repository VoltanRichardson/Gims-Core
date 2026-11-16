using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Product.CoverageOffers;

public sealed class CoverageTemplate
{
    private CoverageTemplate()
    {
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public CoverageTemplateStatus Status { get; private set; }

    public static CoverageTemplate Create(
        string code,
        string name,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Coverage offer code is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Coverage offer name is required.");

        return new CoverageTemplate
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = description,
            Status = CoverageTemplateStatus.Active
        };
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Coverage offer name is required.");

        Name = name;
    }

    public void ChangeDescription(string? description)
    {
        Description = description;
    }

    public void Activate()
    {
        Status = CoverageTemplateStatus.Active;
    }

    public void Deactivate()
    {
        Status = CoverageTemplateStatus.Inactive;
    }
}