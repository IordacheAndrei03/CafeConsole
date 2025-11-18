using Cafe.Domain.Enums;
using Cafe.Infrastructure.Factories;

namespace Cafe.Tests.InfrastructureTets
{
    public class FactoryTests
    {
        [Fact]
        public void Factory_Creates_Correct_Beverages()
        {
            var factory = new BeverageFactory();

            var espresso = factory.CreateBeverage(BeverageType.espresso);
            var tea = factory.CreateBeverage(BeverageType.tea);
            var hotChocolate = factory.CreateBeverage(BeverageType.hotchocolate);

            Assert.NotNull(espresso);
            Assert.NotNull(tea);
            Assert.NotNull(hotChocolate);
            Assert.Equal("Espresso",espresso.Name);
            Assert.Equal("Tea", tea.Name);
            Assert.Equal("HotChocolate", hotChocolate.Name);

        }
    }
}
