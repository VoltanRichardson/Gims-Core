using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Claims.Dtos
{
    public sealed class ClaimAssessmentDto
    {
        public string AssessmentSummary { get; set; } = default!;
        public decimal? EstimatedLossAmount { get; set; }
        public string? Notes { get; set; }
    }
}
