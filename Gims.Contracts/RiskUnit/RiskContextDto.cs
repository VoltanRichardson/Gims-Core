using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.RiskUnit
{
    public sealed class RiskContextDto
    {
        public List<RiskUnitDto> AffectedRisks { get; set; } = new();
    }
}
