namespace Cafe.Application.Interfaces
{
    public interface IOrderAnalytics
    {
        public int OrderCount { get; }

        public decimal Revenue { get; }
    }
}
