using CafeConsole.Domain.Beverages;
using CafeConsole.Domain.Beverages.Decorators;
using Xunit;

namespace Cafe.Tests.DomainTests
{
    public class DecoratorTests
    {
        [Fact]
        public void Decorators_Espresso_With_ExtraShot_And_Milk()
        {
            IBeverage beverage = new Espresso();

            beverage = new MilkDecorator(beverage);
            beverage = new ExtraShotDecorator(beverage);

            Assert.Equal(3.70m, beverage.Cost());
            Assert.Contains("Milk", beverage.Describe());
            Assert.Contains("Extra Shot", beverage.Describe());
        }


        [Fact]
        public void Decorators_Tea_With_Syrup_And_Milk()
        {
            IBeverage beverage = new Tea();
            var flavor = "Vanila";

            beverage = new SyrupDecorator(beverage,flavor);
            beverage = new MilkDecorator(beverage);

            Assert.Equal(3.40m, beverage.Cost());
            Assert.Contains("Milk", beverage.Describe());
            Assert.Contains("Vanila Syrup", beverage.Describe());
        }

        [Fact]
        public void Decorators_HotChocolate_With_Syrup_Milk_ExtraShot()
        {
            IBeverage beverage = new HotChocolate();
            var flavor = "Caramel";

            beverage = new SyrupDecorator(beverage, flavor);
            beverage = new MilkDecorator(beverage);
            beverage = new ExtraShotDecorator(beverage);

            Assert.Equal(4.20m, beverage.Cost());
            Assert.Contains("Milk", beverage.Describe());
            Assert.Contains("Caramel Syrup", beverage.Describe());
            Assert.Contains("Extra Shot", beverage.Describe());
        }

        [Fact]
        public void Syrup_With_EmptyFlavor_Uses_Vanila()
        {
            IBeverage beverage = new Espresso();

            beverage = new SyrupDecorator(beverage,"");

            Assert.Contains("Vanila Syrup", beverage.Describe());
        }
    }
}