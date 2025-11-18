
namespace CafeConsole.Domain.Beverages.Decorators
{
    public class ExtraShotDecorator:BeverageDecorator
    {
        public override string Name =>"ExtraShot";

        public ExtraShotDecorator(IBeverage beverage) : base(beverage) { }

        public override decimal Cost() => _beverage.Cost() + 0.80m;

        public override string Describe() => _beverage.Describe() + ", Extra Shot";
    }
}
