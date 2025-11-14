using CafeConsole.Domain.Beverages;
using CafeConsole.Domain.Beverages.Decorators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Ui.Menus
{
    public static class AddOnsMenu
    {
        public static IBeverage Add(IBeverage baseBeverage)
        {
            var current = baseBeverage;

            while (true)
            {
                Console.WriteLine("Add-ons:");
                Console.WriteLine("1) Milk (+$0.40)");
                Console.WriteLine("2) Syrup (+$0.50)");
                Console.WriteLine("3) Extra shot (+$0.80)");
                Console.WriteLine("0) Done");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        current = new MilkDecorator(current);
                        break;

                    case "2":
                        Console.Write("Flavor (e.g., vanilla): ");
                        var flavor = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(flavor))
                            flavor = "vanilla";
                        current = new SyrupDecorator(current, flavor);
                        break;

                    case "3":
                        current = new ExtraShotDecorator(current);
                        break;

                    case "0":
                        return current;

                    default:
                        Console.WriteLine("Invalid input. Try again.");
                        continue;
                }

                Console.WriteLine("Current: " + current.Describe() + " | Subtotal so far: $" + current.Cost());
            }
        }
    }
}
