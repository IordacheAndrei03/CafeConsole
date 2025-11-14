using Cafe.Application;
using Cafe.Application.Services;
using Cafe.Domain.Events;
using Cafe.Domain.Pricing;
using CafeConsole.Domain.Beverages;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Tests.ApplicationTests
{
    public class PublisherNotifyAllTests
    {
        [Fact]
        public void Publish_Notifies_All_Subscribers()
        {
            var publisher = new SimpleOrderEventPublisher();
            var sub1 = new Mock<IOrderEventSubscriber>();
            var sub2 = new Mock<IOrderEventSubscriber>();
            publisher.Subscribe(sub1.Object);
            publisher.Subscribe(sub2.Object);
            var service = new OrderService(publisher);
            var beverage = new Espresso();
            var pricing = new RegularPricing();

            var receipt = service.FinalizeOrder(beverage, pricing);

            sub1.Verify(s => s.On(It.IsAny<OrderPlaced>()), Times.Once);
            sub2.Verify(s => s.On(It.IsAny<OrderPlaced>()), Times.Once);
        }
    }
}
