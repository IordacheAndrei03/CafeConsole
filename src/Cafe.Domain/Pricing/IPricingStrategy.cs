using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Domain.Pricing
{
    public interface IPricingStrategy
    {
        string Name { get; }

        decimal Apply(decimal subtotal);
    }
}
