using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeConsole.Domain.Beverages.Decorators
{
    public class SyrupDecorator : BeverageDecorator
    {
        private string _flavor;
        public override string Name => "Syrup";

        public SyrupDecorator(IBeverage beverage, string flavor) : base(beverage)
        {
            _flavor = flavor;
        }

        public override decimal Cost() => _beverage.Cost() + 0.50m;

        public override string Describe()
        {
            if (_flavor == "")
            {
                _flavor = "Vanila";
            }
            return  _beverage.Describe() + $", {_flavor} Syrup";
        }
    }
}
