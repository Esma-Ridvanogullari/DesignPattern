using System;

namespace DesignPattern.Observer
{
    public class ConcreteObserver : IObserver
    {
        public string UserName { get; set; }

        public ConcreteObserver(string userName)
        {
            UserName = userName;
        }

        public void AddSubscriber(ISubject subject)
        {
            subject.RegisterObserver(this);
        }

        public void RemoveSubscriber(ISubject subject)
        {
            subject.RemoveObserver(this);
        }

        public void Update(string availability)
        {
            Console.WriteLine($"Hello {UserName}, the product is now: {availability}");
        }
    }
}