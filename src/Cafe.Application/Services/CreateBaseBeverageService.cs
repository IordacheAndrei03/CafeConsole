using Cafe.Application.Factories;
using Cafe.Application.Interfaces;
using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;

namespace Cafe.Application.Services
{
    public class CreateBaseBeverageService: ICreateBaseBeverageService
    {
        private readonly IBeverageFactory _factory;

        public CreateBaseBeverageService(IBeverageFactory factory)
        {
            _factory = factory;
        }

        public IBeverage ChooseBase(BeverageType beveragetype)
        {
            return _factory.CreateBeverage(beveragetype);
        }
    }
}
