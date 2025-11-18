using Cafe.Application.Dtos;
using Cafe.Application.Interfaces;
using Cafe.Ui.Menus;

namespace Cafe.Ui
{
    public class App( IOrderService orderService,
                     IOrderAnalytics analytics,
                     IAddOnsService addOnsService,
                     ICreateBaseBeverageService createBaseBeverageService)
    {
        private readonly IOrderService _orderService = orderService;
        public readonly IOrderAnalytics _analytics = analytics;
        private readonly IAddOnsService _addOnsService = addOnsService;
        private readonly ICreateBaseBeverageService _createBaseBeverageService = createBaseBeverageService;

        public void Run()
        {
            Console.WriteLine("Welcome to Cafe Console!");

            bool running = true;
            while (running)
            {
                var beverage = ChooseBaseMenu.ChooseBase(_createBaseBeverageService);
                if (beverage == null)
                {
                    Console.WriteLine("No beverage selected. Exiting.");
                    return;
                }

                beverage = AddOnsMenu.Add(beverage, _addOnsService);

                var pricing = ChoosePricingMenu.ChoosePricing(_orderService);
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
