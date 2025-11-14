using Cafe.Domain.Pricing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Ui.Menus
{
    public static class ChoosePricingMenu
    {
        public static IPricingStrategy ChoosePricing()
        {
            while (true)
            {
                Console.WriteLine("Pricing policy:");
                Console.WriteLine("1) Regular");
                Console.WriteLine("2) Happy Hour (20% off)");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1": return new RegularPricing();
                    case "2": return new HappyHourPricing();
                    default:
                        Console.WriteLine("Invalid input. Try again.");
                        continue; 
                }
            }
        }
    }
}
