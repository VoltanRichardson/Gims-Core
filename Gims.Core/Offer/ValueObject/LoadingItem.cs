using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Offer.ValueObject
{
    public sealed class LoadingItem
    {
        public string Code { get; private set; }
        public string Description { get; private set; }
        public decimal Amount { get; private set; }

        private LoadingItem() { }

        public LoadingItem(string code, string description, decimal amount)
        {
            Code = code;
            Description = description;
            Amount = amount;
        }
    }
}

