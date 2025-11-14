using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Application.Dtos
{
    public record OrderReceipt(
        Guid OrderId,
        DateTimeOffset At,
        string Description,
        decimal Subtotal,
        decimal Discount,
        decimal Total,
        string PricingName);
}
