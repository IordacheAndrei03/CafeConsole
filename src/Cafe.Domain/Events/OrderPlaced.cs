using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Domain.Events
{
    public class OrderPlaced
    {
        public Guid OrderId { get; set; }
        public DateTimeOffset At { get; set; }
        public string Description { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }

        public OrderPlaced()
        {
            Description = "";
        }
    }
}
