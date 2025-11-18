
namespace Cafe.Domain.Events
{
    public sealed record OrderPlaced
    {
        public Guid OrderId { get; set; }
        public DateTimeOffset At { get; set; }
        public string Description { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }

        public OrderPlaced()
        {
            Description = "";
        }
    }
}
