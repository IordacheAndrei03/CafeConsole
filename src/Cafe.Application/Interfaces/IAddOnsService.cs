using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;

namespace Cafe.Application.Interfaces
{
    public interface IAddOnsService
    {
        public IBeverage AddOns(IBeverage baseBeverage, AddOnsTypes type, string flavor = "");
    }
}
