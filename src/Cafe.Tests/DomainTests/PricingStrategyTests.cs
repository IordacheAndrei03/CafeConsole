using Cafe.Domain.Pricing;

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
