using Cafe.Infrastructure.Factories;
using CafeConsole.Domain.Beverages.Decorators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Tests.InfrastructureTets
{
    public class FactoryTests
    {
        [Fact]
        public void Factory_Creates_Correct_Beverages()
        {
            var factory = new BeverageFactory();

            var espresso = factory.CreateBeverage("espresso");
            var tea = factory.CreateBeverage("tea");
            var hotChocolate = factory.CreateBeverage("hotchocolate");

            Assert.NotNull(espresso);
            Assert.NotNull(tea);
            Assert.NotNull(hotChocolate);
            Assert.Equal("Espresso",espresso.Name);
            Assert.Equal("Tea", tea.Name);
            Assert.Equal("HotChocolate", hotChocolate.Name);

        }
    }
}
