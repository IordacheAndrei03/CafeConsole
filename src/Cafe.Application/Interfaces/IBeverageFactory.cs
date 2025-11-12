using CafeConsole.Domain.Beverages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Application.Factories
{
    public interface IBeverageFactory
    {
        IBeverage CreateBeverage(string beverageType);
    }
}
