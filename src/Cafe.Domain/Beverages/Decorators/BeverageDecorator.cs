using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeConsole.Domain.Beverages.Decorators
{
    public abstract class BeverageDecorator : IBeverage
    {
        public abstract string Name { get; }
        protected IBeverage _beverage;

        protected BeverageDecorator(IBeverage beverage)
        {
            _beverage = beverage;
        }

        public abstract decimal Cost();

        public abstract string Describe();
    }
}
