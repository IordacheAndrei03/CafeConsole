using Cafe.Application.Factories;
using Cafe.Application.Interfaces;
using Cafe.Domain.Enums;
using CafeConsole.Domain.Beverages;

namespace Cafe.Ui.Menus
{
    public static class ChooseBaseMenu
    {
        public static IBeverage ChooseBase(ICreateBaseBeverageService service)
        {
            while (true)
            {
                string chooseBaseText = " Choose base:\n" +
                                           "1) Espresso ($2.50)\n" +
                                           "2) Tea ($2.00)\n" +
                                           "3) Hot Chocolate ($3.00)\n" +
                                           "0) Exit";

                Console.WriteLine(chooseBaseText);

                var input = Console.ReadLine();
                Enum.TryParse<BeverageType>(input, out var beverageType);

                return service.ChooseBase(beverageType);
            }
        }
    }
}
