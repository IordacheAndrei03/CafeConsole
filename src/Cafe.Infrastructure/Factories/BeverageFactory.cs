using Cafe.Application.Factories;
using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;

namespace Cafe.Infrastructure.Factories
{
    public class BeverageFactory : IBeverageFactory
    {
        public IBeverage CreateBeverage(BeverageType beverageType)
        {
            switch(beverageType)
            {
                case BeverageType.espresso:
                    return new Espresso();
                case BeverageType.tea:
                    return new Tea();
                case BeverageType.hotchocolate:
                    return new HotChocolate();
                default:
                    throw new ArgumentException($"Beverage type '{beverageType}' is not recognized.");
            }
        }
    }
}
