using Cafe.Application.Dtos;
using Cafe.Domain.Events;
using Cafe.Domain.Pricing;
using CafeConsole.Domain.Beverages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Application.Interfaces
{
    public interface IOrderService
    {
        public OrderReceipt FinalizeOrder(IBeverage beverage, IPricingStrategy pricing);
    }
}
