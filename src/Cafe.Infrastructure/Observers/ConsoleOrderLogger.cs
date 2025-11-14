using Cafe.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Infrastructure.Observers
{
    public class ConsoleOrderLogger : IOrderEventSubscriber
    {
        public void On(OrderPlaced evt)
        {
            Console.WriteLine(
            $"[LOG] {evt.At:O} Order {evt.OrderId}: {evt.Description} Subtotal:${evt.Subtotal:0.00} Total:${evt.Total:0.00}");
            Console.WriteLine();
        }
    }
}
