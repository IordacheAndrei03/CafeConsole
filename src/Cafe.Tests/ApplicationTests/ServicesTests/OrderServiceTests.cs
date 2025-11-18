using Cafe.Application.Services;
using Cafe.Domain.Events;
using Cafe.Domain.Pricing;
using Cafe.Infrastructure.Factories;
using CafeConsole.Domain.Beverages;
using CafeConsole.Domain.Beverages.Decorators;
using Moq;

namespace Cafe.Tests.ApplicationTests.ServicesTests
{
    public class OrderServiceTests
    {
        [Fact]
        public void FinalizeOrder_WhenBeverageIsNull_ThrowsArgumentNullException()
        {
            var factory = new BeverageFactory();
            var publisher = new Mock<IOrderEventPublisher>();
            var service = new OrderService(publisher.Object, factory);
            IPricingStrategy pricing = new RegularPricing();

            Assert.Throws<ArgumentNullException>(() => service.FinalizeOrder(null!, pricing));
        }

        [Fact]
        public void FinalizeOrder_WhenPricingIsNull_ThrowsArgumentNullException()
        {
            var factory = new BeverageFactory();
            var publisher = new Mock<IOrderEventPublisher>();
            var service = new OrderService(publisher.Object, factory);
            var beverage = new Espresso();

            Assert.Throws<ArgumentNullException>(() => service.FinalizeOrder(beverage, null!));
        }

        [Fact]
        public void FinalizeOrder_Regular_ReturnsSubtotalAndTotalEqual()
        {
            var factory = new BeverageFactory();
            var publisher = new Mock<IOrderEventPublisher>();
            var service = new OrderService(publisher.Object, factory);
            var beverage = new Espresso();
            var pricing = new RegularPricing();

            var receipt = service.FinalizeOrder(beverage, pricing);

            Assert.Equal(2.50m, receipt.Subtotal);
            Assert.Equal(2.50m, receipt.Total);
        }

        [Fact]
        public void FinalizeOrder_HappyHour_20_Percent_Off()
        {
            var factory = new BeverageFactory();
            var publisher = new Mock<IOrderEventPublisher>();
            var service = new OrderService(publisher.Object, factory);
            IBeverage beverage = new Tea();
            beverage = new MilkDecorator(beverage);
            beverage = new ExtraShotDecorator(beverage);
            var pricing = new HappyHourPricing();

            var receipt = service.FinalizeOrder(beverage, pricing);

            Assert.Equal(3.70m, receipt.Subtotal);
            Assert.Equal(2.96m, receipt.Total);
        }
    }
}
