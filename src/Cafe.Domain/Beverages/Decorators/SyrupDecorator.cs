
namespace CafeConsole.Domain.Beverages.Decorators
{
    public class SyrupDecorator : BeverageDecorator
    {
        private string _flavor;
        public override string Name => "Syrup";

        public SyrupDecorator(IBeverage beverage, string flavor) : base(beverage)
        {
            _flavor = flavor;
        }

        public override decimal Cost() => _beverage.Cost() + 0.50m;

        public override string Describe()
        {
            if (string.IsNullOrEmpty(_flavor))
            {
                _flavor = "Vanilla";
            }
            return  _beverage.Describe() + $", {_flavor} Syrup";
        }
    }
}
