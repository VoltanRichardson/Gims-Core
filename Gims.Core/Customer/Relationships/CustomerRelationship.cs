using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Customer.Relationships
{
    public sealed class CustomerRelationship
    {
        public Guid Id { get; private set; }

        public Guid RelatedCustomerId { get; private set; }

        public RelationshipType Type { get; private set; }
    }
}
