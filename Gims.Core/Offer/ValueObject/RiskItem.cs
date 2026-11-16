using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Offer.ValueObject
{
    public sealed class RiskItem
    {
        public string RiskType { get; private set; }
        public string Description { get; private set; }
        public decimal Value { get; private set; }

        public string AttributesJson { get; private set; }

        private RiskItem() { }

        public RiskItem(string riskType, string description, decimal value, string attributesJson)
        {
            RiskType = riskType;
            Description = description;
            Value = value;
            AttributesJson = attributesJson;
        }
    }
}
