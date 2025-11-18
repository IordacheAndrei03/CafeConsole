using Cafe.Application.Interfaces;
using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;
using CafeConsole.Domain.Beverages.Decorators;

namespace Cafe.Application.Services
{
    public class AddOnsService:IAddOnsService
    {
        public IBeverage AddOns(IBeverage baseBeverage, AddOnsTypes type, string flavor = "")
        {
            var beverage = baseBeverage;

            switch (type)
            {
                case AddOnsTypes.milk:
                    return new MilkDecorator(beverage);

                case AddOnsTypes.syrup:
                    return new SyrupDecorator(beverage, flavor!);

                case AddOnsTypes.extrashot:
                    return new ExtraShotDecorator(beverage);

                default:
                    throw new ArgumentException("Invalid add-on type");
            }
        }
    }
}
