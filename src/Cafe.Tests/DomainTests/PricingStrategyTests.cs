using Cafe.Domain.Pricing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Tests.DomainTests
{
    public class PricingStrategyTests
    {
        [Fact]
        public void RegularPricing()
        {
            var strategy = new RegularPricing();
            var subtotal = 10.00m;

            var total = strategy.Apply(subtotal);

            Assert.Equal(10.00m, total);
        }

        [Fact]
        public void HappyHourPricing()
        {
            var strategy = new HappyHourPricing();
            var subtotal = 10.00m;

            var total = strategy.Apply(subtotal);

            Assert.Equal(8.00m, total);
        }
    }
}
