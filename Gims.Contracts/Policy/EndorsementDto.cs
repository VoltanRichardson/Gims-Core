using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Policy
{
    public class PolicyEndorsementDto
    {
        public Guid Id { get; set; }

        public string Category { get; set; } = "";

        public string Type { get; set; } = "";

        public string Status { get; set; } = "";

        public DateTime EffectiveDate { get; set; }
    }
}
