using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;


namespace Cafe.Application.Factories
{
    public interface IBeverageFactory
    {
        IBeverage CreateBeverage(BeverageType beverageType);
    }
}
