
namespace Cafe.Domain.Pricing
{
    public class RegularPricing : IPricingStrategy
    {
        public string Name => "Regular Pricing";
        public decimal Apply(decimal subtotal) => subtotal;
    }
}
