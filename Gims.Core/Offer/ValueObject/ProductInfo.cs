using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Offer.ValueObject
{
    public sealed class ProductInfo
    {
        public Guid ProductId { get; private set; }
        public string ProductCode { get; private set; }
        public string ProductName { get; private set; }

        private ProductInfo() { }

        public ProductInfo(Guid productId, string productCode, string productName)
        {
            if (productId == Guid.Empty)
                throw new ArgumentException("ProductId is required.", nameof(productId));

            if (string.IsNullOrWhiteSpace(productCode))
                throw new ArgumentException("Product Code is required.", nameof(productCode));

            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product Name is required.", nameof(productName));

            ProductId = productId;
            ProductCode = productCode;
            ProductName = productName;
        }
    }
}

