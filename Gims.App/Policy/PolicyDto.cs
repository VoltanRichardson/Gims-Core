using Gims.Contracts.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.App.Policy
{
    public sealed class PolicyDto
    {
        public Guid PolicyId { get; set; }
        public string PolicyNumber { get; set; } = default!;
        public CustomerDto PolicyHolder { get; set; } = default!;
        public List<PolicyVersionDto> Versions { get; set; } = new();
    }
}
