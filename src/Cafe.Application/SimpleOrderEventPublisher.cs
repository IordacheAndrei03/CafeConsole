using Cafe.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe.Application
{
    public class SimpleOrderEventPublisher : IOrderEventPublisher
    {
        private readonly List<IOrderEventSubscriber> _subscribers;

        public SimpleOrderEventPublisher()
        {
            _subscribers = new List<IOrderEventSubscriber>();
        }

        public void Publish(OrderPlaced evt)
        {
            foreach (var s in _subscribers)
            {
                s.On(evt);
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
