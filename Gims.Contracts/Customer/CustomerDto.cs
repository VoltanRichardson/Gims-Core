using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Contracts.Customer
{
    public sealed class CustomerDto
    {
        public Guid PartyId { get; set; }
        public string LegalName { get; set; } = default!;
    }
}
