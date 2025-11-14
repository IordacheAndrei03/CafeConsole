using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeConsole.Domain.Beverages.Decorators
{
    public class MilkDecorator:BeverageDecorator
    {
        public override string Name =>"Milk";

        public MilkDecorator(IBeverage beverage) : base(beverage) { }

        public override decimal Cost() => _beverage.Cost() + 0.40m;

        public override string Describe() => _beverage.Describe() + ", Milk";
    }
}
