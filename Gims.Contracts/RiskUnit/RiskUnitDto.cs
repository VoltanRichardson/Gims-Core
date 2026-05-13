using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.RiskUnit
{
    public sealed class RiskUnitDto
    {
        public Guid RiskUnitId { get; set; }
        public string RiskTypeCode { get; set; } = default!;
        public string DisplayLabel { get; set; } = default!;
    }
}
