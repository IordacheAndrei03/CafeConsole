using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Domain.Pricing
{
    public class HappyHourPricing : IPricingStrategy
    {
        public string Name => "Happy Hour Pricing";

        public decimal Apply(decimal subtotal) => subtotal - (subtotal * 0.2m);
    }
}
