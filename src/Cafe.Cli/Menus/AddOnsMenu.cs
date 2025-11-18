using Cafe.Application.Interfaces;
using Cafe.Application.Services;
using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;

namespace Cafe.Ui.Menus
{
    public static class AddOnsMenu
    {
        public static IBeverage Add(IBeverage baseBeverage, IAddOnsService service)
        {
            var current = baseBeverage;

            while (true)
            {
                string addOnsMenu = "Add-ons:\n" +
                                    "1) Milk (+$0.40)\n" +
                                    "2) Syrup (+$0.50)\n" +
                                    "3) Extra shot (+$0.80)\n" +
                                    "0) Done";

                Console.WriteLine(addOnsMenu);

                var input = Console.ReadLine();
                Enum.TryParse<AddOnsTypes>(input, out var addOnsType);

                if (addOnsType is AddOnsTypes.syrup)
                {
                    Console.Write("Flavor (e.g., vanilla): ");
                    var flavor = Console.ReadLine();
                    current = service.AddOns(current, addOnsType, flavor!);
                    continue;
                }
                else if (input == "0")
                {
                    Console.WriteLine("Current: " + current.Describe() + " | Subtotal so far: $" + current.Cost());
                    return current;
                }
                else
                {
                    current = service.AddOns(current, addOnsType);
                    continue;
                }
            }
        }
    }
}
