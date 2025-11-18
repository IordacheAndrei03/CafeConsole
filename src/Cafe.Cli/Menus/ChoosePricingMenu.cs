using Cafe.Application.Interfaces;
using Cafe.Domain.Enums;
using Cafe.Domain.Pricing;

namespace Cafe.Ui.Menus
{
    public static class ChoosePricingMenu
    {
        public static IPricingStrategy ChoosePricing(IOrderService service)
        {
            while (true)
            {
                string choosePricingText = " Choose pricing policy:\n" +
                                           "1) Regular\n" +
                                           "2) Happy Hour (20% off)\n";

                Console.WriteLine(choosePricingText);

                var input = Console.ReadLine();
                Enum.TryParse<PricingTypes>(input, out var pricingType);

                var pricing = service.ApplyPricing(pricingType);
                if (pricing == null)
                {
                    Console.WriteLine("Invalid pricing option. Please try again.\n");
                    continue;
                }

                return pricing;
            }
        }
    }
}
