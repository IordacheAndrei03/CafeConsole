using Cafe.Application.Factories;
using Cafe.Domain.Events;
using Cafe.Domain.Pricing;
using CafeConsole.Domain.Beverages;
using CafeConsole.Domain.Beverages.Decorators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Application.Services
{
    public class OrderService
    {
        private readonly IOrderEventPublisher _publisher;

        public OrderService(IOrderEventPublisher publisher)
        {
            _publisher = publisher;
        }

        public void FinalizeOrder(IBeverage beverage, IPricingStrategy pricing)
        {
            if (beverage == null) throw new ArgumentNullException(nameof(beverage));
            if (pricing == null) throw new ArgumentNullException(nameof(pricing));

            var subtotal = beverage.Cost();
            var total = pricing.Apply(subtotal);
            var discount = subtotal - total;

            var evt = new OrderPlaced
            {
                OrderId = Guid.NewGuid(),
                At = DateTimeOffset.Now,
                Description = beverage.Describe(),
                Subtotal = subtotal,
                Total = total
            };

            _publisher.Publish(evt);

            var discountText = "";
            if (pricing is HappyHourPricing)
            {
                discountText = $"Discount: : ${discount}\n";
            }

            var text =
                $"Order {evt.OrderId} @ {evt.At:O}\n" +
                $"Items: {evt.Description}\n" +
                $"Subtotal: ${subtotal}\n" +
                $"Pricing: {pricing.Name}\n" +
                discountText +
                $"Total: ${total}\n";

            Console.WriteLine(text);
        }
    }
}
