using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Policy
{
    public class PolicyVm
    {
        public Guid PolicyId { get; set; }
        public string PolicyNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string ProductName { get; set; } = "";
        public string Status { get; set; } = "";
    }
}

