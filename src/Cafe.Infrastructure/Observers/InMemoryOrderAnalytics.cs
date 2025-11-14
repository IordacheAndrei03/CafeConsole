using Cafe.Application.Interfaces;
using Cafe.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Infrastructure.Observers
{
    public class InMemoryOrderAnalytics : IOrderEventSubscriber, IOrderAnalytics
    {
        public int OrderCount { get; private set; }
        public decimal Revenue { get; private set; }

        public void On(OrderPlaced evt)
        {
            OrderCount++;
            Revenue += evt.Total;
        }
    }
}
