using Cafe.Domain.Events;
using Cafe.Infrastructure.Observers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Tests.InfrastructureTets
{
    public class AnalyticsTests
    {
        [Fact]
        public void Analytics_Accumulates_Count_And_Revenue()
        {
            var analytics = new InMemoryOrderAnalytics();

            analytics.On(new OrderPlaced { Total = 3.50m });
            analytics.On(new OrderPlaced { Total = 2.00m });

            Assert.Equal(2, analytics.OrderCount);
            Assert.Equal(5.50m, analytics.Revenue);
        }
    }
}

