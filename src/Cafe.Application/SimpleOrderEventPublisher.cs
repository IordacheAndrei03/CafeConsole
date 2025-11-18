using Cafe.Domain.Events;

namespace Cafe.Application
{
    public class SimpleOrderEventPublisher : IOrderEventPublisher
    {
        private readonly List<IOrderEventSubscriber> _subscribers;

        public SimpleOrderEventPublisher()
        {
            _subscribers = new List<IOrderEventSubscriber>();
        }

        public void Publish(OrderPlaced orderEvent)
        {
            foreach (var subscriber in _subscribers)
            {
                subscriber.On(orderEvent);
            }
        }

        public void Subscribe(IOrderEventSubscriber subscriber)
        {
            if (subscriber != null)
            {
                _subscribers.Add(subscriber);
            }
        }

        public void Unsubscribe(IOrderEventSubscriber subscriber)
        {
            _subscribers.Remove(subscriber);
        }
    }
}
