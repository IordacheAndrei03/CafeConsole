using Cafe.Application;
using Cafe.Application.Dtos;
using Cafe.Application.Factories;
using Cafe.Application.Interfaces;
using Cafe.Application.Services;
using Cafe.Domain.Events;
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
    public class App(IBeverageFactory beverageFactory,
                     IOrderService orderService,
                     IOrderAnalytics analytics)
    {
        private readonly IBeverageFactory _beverageFactory = beverageFactory;
        private readonly IOrderService _orderService = orderService;
        public readonly IOrderAnalytics _analytics = analytics;

        public void Run()
        {
            Console.WriteLine("Welcome to Cafe Console!");

            bool running = true;
            while (running)
            {
                var beverage = ChooseBaseMenu.ChooseBase(_beverageFactory);
                if (beverage == null)
                {
                    Console.WriteLine("No beverage selected. Exiting.");
                    return;
                }
                beverage = AddOnsMenu.Add(beverage);

                var pricing = ChoosePricingMenu.ChoosePricing();
                OrderReceipt receipt = _orderService.FinalizeOrder(beverage, pricing);

                ShowReceipt.Show(receipt);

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

            Console.WriteLine("Summary (Analytics): count=" + _analytics.OrderCount + " revenue=" + "$" + _analytics.Revenue);
            Console.WriteLine("Bye!");
        }
    }
}
