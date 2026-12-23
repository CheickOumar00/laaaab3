
using System;
using System.Collections.Generic;

namespace Lab3mcd.Observer
{
    // Интерфейс наблюдателя
    public interface IObserver
    {
        void Update(string status);
    }

    // Уведомление клиента
    public class ClientNotification : IObserver
    {
        public void Update(string status)
        {
            Console.WriteLine(
                "Клиент: статус заказа — " + status);
        }
    }

    // Уведомление менеджера
    public class ManagerNotification : IObserver
    {
        public void Update(string status)
        {
            Console.WriteLine(
                "Менеджер: статус заказа — " + status);
        }
    }

    // Аналитическая система
    public class AnalyticsSystem : IObserver
    {
        public void Update(string status)
        {
            Console.WriteLine(
                "Аналитика: зарегистрирован статус — "
                + status);
        }
    }

    // Класс "Заказ"
    public class Order
    {
        private string status = "";

        private List<IObserver> observers
            = new List<IObserver>();

        public void AddObserver(IObserver observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void RemoveObserver(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            foreach (IObserver observer in observers.ToArray())
            {
                observer.Update(status);
            }
        }

        public void SetStatus(string newStatus)
        {
            if (status != newStatus)
            {
                status = newStatus;

                Console.WriteLine();
                Console.WriteLine("Новый статус: " + status);

                NotifyObservers();
            }
        }
    }
}
