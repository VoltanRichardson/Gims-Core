using Gims.Contracts.RiskUnit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.App.Policy
{
    public sealed class PolicyVersionDto
    {
        public Guid PolicyVersionId { get; set; }
        public int PolicyVersionNumber { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
        public List<RiskUnitDto> RiskUnits { get; set; } = new();
        public List<CoverageDto> Coverages { get; set; } = new();
        public Guid AllocationSnapshotId { get; set; }
    }
}
