using Cafe.Application.Dtos;
using Cafe.Domain.Enums;
using Cafe.Domain.Pricing;
using CafeConsole.Domain.Beverages;

namespace Cafe.Application.Interfaces
{
    public interface IOrderService
    {
        public OrderReceipt FinalizeOrder(IBeverage beverage, IPricingStrategy pricing);

        public IPricingStrategy ApplyPricing(PricingTypes pricingType);
    }
}
