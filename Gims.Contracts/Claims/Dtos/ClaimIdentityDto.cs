using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Claims.Dtos
{
// -----------------------------
// CLAIMS DOMAIN
// -----------------------------

public sealed class ClaimIdentityDto
    {
        public Guid ClaimId { get; set; }
        public string ClaimReference { get; set; } = default!;
        public string Status { get; set; } = default!; // Registered | Assessed | Accepted | Denied | Closed
        public DateTime LossDate { get; set; }
        public DateTime ReportedDate { get; set; }
        public string IncidentTypeCode { get; set; } = default!;
        public string Description { get; set; } = default!;
    }
}
