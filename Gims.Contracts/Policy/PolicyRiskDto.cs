using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Policy
{
    public class PolicyRiskDto
    {
        public Guid Id { get; set; }

        public string Description { get; set; } = "";

        public decimal SumInsured { get; set; }
    }
}
