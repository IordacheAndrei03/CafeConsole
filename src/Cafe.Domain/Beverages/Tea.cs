
namespace CafeConsole.Domain.Beverages
{
    public class Tea:IBeverage
    {
        public string Name => "Tea";

        public decimal Cost() => 2.50m;

        public string Describe() => "Tea";
    }
}
