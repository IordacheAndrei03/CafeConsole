using Cafe.Application.Dtos;
using System.Text;

namespace Cafe.Ui.Menus
{
    public static class ShowReceipt
    {
        public static void Show(OrderReceipt receipt)
        {
            var sb = new StringBuilder()
            .AppendLine($"Order {receipt.OrderId} @ {receipt.At:O}")
            .AppendLine($"Items: {receipt.Description}")
            .AppendLine($"Subtotal: ${receipt.Subtotal:F2}")
            .AppendLine($"Pricing: {receipt.PricingName}");

            if (receipt.Discount > 0)
                sb.AppendLine($"Discount: ${receipt.Discount:F2}");

            sb.AppendLine($"Total: ${receipt.Total:F2}");

            Console.WriteLine(sb.ToString());
        }
    }
}
