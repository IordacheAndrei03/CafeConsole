using Cafe.Application.Dtos;
using Cafe.Application.Factories;
using Cafe.Application.Interfaces;
using Cafe.Domain.Enums;
using Cafe.Domain.Events;
using Cafe.Domain.Pricing;
using CafeConsole.Domain.Beverages;

namespace Cafe.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderEventPublisher _publisher;

        public OrderService(IOrderEventPublisher publisher, IBeverageFactory factory)
        {
            _publisher = publisher;
        }

        public OrderReceipt FinalizeOrder(IBeverage beverage, IPricingStrategy pricing)
        {
            if (beverage == null) throw new ArgumentNullException(nameof(beverage));
            if (pricing == null) throw new ArgumentNullException(nameof(pricing));

            var subtotal = beverage.Cost();
            var total = pricing.Apply(subtotal);
            var discount = subtotal - total;

            var receipt = new OrderReceipt(
                Guid.NewGuid(),
                DateTimeOffset.Now,
                beverage.Describe(),
                subtotal,
                discount,
                total,
                pricing.Name);

            var orderEvent = new OrderPlaced
            {
                OrderId = receipt.OrderId,
                At = receipt.At,
                Description = receipt.Description,
                Subtotal = receipt.Subtotal,
                Total = receipt.Total
            };

            _publisher.Publish(orderEvent);
            return receipt;
        }

        public IPricingStrategy ApplyPricing(PricingTypes type)
        {
            switch (type)
            {
                case PricingTypes.regular:
                    return new RegularPricing();
                case PricingTypes.happyhour:
                    return new HappyHourPricing();
                default:
                    return null;
            }
        }

    }
}
