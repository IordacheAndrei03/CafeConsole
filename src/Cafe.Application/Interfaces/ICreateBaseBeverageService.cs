using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;

namespace Cafe.Application.Interfaces
{
    public interface ICreateBaseBeverageService
    {
        public IBeverage ChooseBase(BeverageType beveragetype);
    }
}
