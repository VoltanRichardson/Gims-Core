using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gims.Core.Offer.ValueObject
{
    public sealed class CoverageItem
    {
        public string CoverageCode { get; private set; }
        public string CoverageName { get; private set; }

        public decimal Limit { get; private set; }
        public decimal Deductible { get; private set; }
        public decimal Rate { get; private set; }
        public decimal Premium { get; private set; }

        private CoverageItem() { }

        public CoverageItem(
            string coverageCode,
            string coverageName,
            decimal limit,
            decimal deductible,
            decimal rate,
            decimal premium)
        {
            CoverageCode = coverageCode;
            CoverageName = coverageName;
            Limit = limit;
            Deductible = deductible;
            Rate = rate;
            Premium = premium;
        }
    }
}

