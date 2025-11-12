using Cafe.Application;
using Cafe.Application.Factories;
using Cafe.Application.Services;
using Cafe.Infrastructure.Factories;
using Cafe.Infrastructure.Observers;
using Cafe.Ui.Menus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Ui
{
    public class App
    {
        public void Run()
        {
            IBeverageFactory beverageFactory = new BeverageFactory();
            var publisher = new SimpleOrderEventPublisher();
            var consoleLogger = new ConsoleOrderLogger();
            var analytics = new InMemoryOrderAnalytics();
            var orderService = new OrderService(publisher);

            publisher.Subscribe(consoleLogger);
            publisher.Subscribe(analytics);

            Console.WriteLine("Welcome to Cafe Console!");

            bool running = true;
            while (running)
            {
                var beverage = ChooseBaseMenu.ChooseBase(beverageFactory);
                if (beverage == null)
                {
                    Console.WriteLine("No beverage selected. Exiting.");
                    return;
                }

                beverage = AddOnsMenu.Add(beverage);

                var pricing = ChoosePricingMenu.ChoosePricing();

                var receipt = orderService.FinalizeOrder(beverage, pricing);
                Console.WriteLine();
                Console.WriteLine(receipt);

                Console.WriteLine("Again? 1) New order  0) Exit");
                var again = Console.ReadLine();
                if (again == "1")
                {
                    Console.WriteLine();
                    continue;
                }
                else
                {
                    running = false;
                }
            }

            Console.WriteLine("Summary (Analytics): count=" + analytics.OrderCount + " revenue=" + "$" + analytics.Revenue);
            Console.WriteLine("Bye!");
        }
    }
}
