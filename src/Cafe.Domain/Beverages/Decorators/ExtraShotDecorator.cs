using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeConsole.Domain.Beverages.Decorators
{
    public class ExtraShotDecorator:BeverageDecorator
    {
        public override string Name =>"ExtraShot";
        public ExtraShotDecorator(IBeverage beverage) : base(beverage)
        {
        }
        public override decimal Cost()
        {
            return _beverage.Cost() + 0.80m;
        }
        public override string Describe()
        {
            return _beverage.Describe() + ", Extra Shot";
        }
    }
}
