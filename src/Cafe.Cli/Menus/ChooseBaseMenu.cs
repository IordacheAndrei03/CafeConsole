using Cafe.Application.Factories;
using CafeConsole.Domain.Beverages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Ui.Menus
{
    public static class ChooseBaseMenu
    {
        public static IBeverage ChooseBase(IBeverageFactory factory)
        {
            while (true)
            {
                Console.WriteLine("Choose base:");
                Console.WriteLine("1) Espresso ($2.50)");
                Console.WriteLine("2) Tea ($2.00)");
                Console.WriteLine("3) Hot Chocolate ($3.00)");
                Console.WriteLine("0) Exit");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1": return factory.CreateBeverage("espresso");
                    case "2": return factory.CreateBeverage("tea");
                    case "3": return factory.CreateBeverage("hotchocolate");
                    case "0": return null;
                    default:
                        Console.WriteLine("Invalid input. Try again.");
                        continue;
                }
            }
        }
    }
}
