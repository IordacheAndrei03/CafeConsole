
namespace Cafe.Domain.Pricing
{
    public interface IPricingStrategy
    {
        string Name { get; }

        decimal Apply(decimal subtotal);
    }
}
