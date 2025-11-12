using Cafe.Application.Factories;
using CafeConsole.Domain.Beverages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Infrastructure.Factories
{
    public class BeverageFactory : IBeverageFactory
    {
        public IBeverage CreateBeverage(string beverageType)
        {
            switch(beverageType.ToLower())
            {
                case "espresso":
                    return new Espresso();
                case "tea":
                    return new Tea();
                case "hotchocolate":
                    return new HotChocolate();
                default:
                    throw new ArgumentException($"Beverage type '{beverageType}' is not recognized.");
            }
        }
    }
}
