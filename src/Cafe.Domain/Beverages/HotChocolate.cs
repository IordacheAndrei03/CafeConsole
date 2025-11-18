
namespace CafeConsole.Domain.Beverages
{
    public class HotChocolate:IBeverage
    {
        public string Name => "HotChocolate";

        public decimal Cost() => 2.50m;

        public string Describe() => "HotChocolate";
    }
}
