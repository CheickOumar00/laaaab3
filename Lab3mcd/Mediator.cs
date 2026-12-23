
using System;

namespace Lab3mcd.Mediator
{
    // Абстрактный посредник
    public abstract class Mediator
    {
        public abstract void Notify(
            Component sender, string message);
    }

    // Базовый компонент
    public abstract class Component
    {
        protected Mediator mediator;

        protected Component(Mediator mediator)
        {
            this.mediator = mediator;
        }

        public void Send(string message)
        {
            mediator.Notify(this, message);
        }

        public abstract void Receive(string message);
    }

    // Клиент
    public class Client : Component
    {
        public Client(Mediator mediator) : base(mediator)
        {
        }

        public override void Receive(string message)
        {
            Console.WriteLine(
                "Клиент получил сообщение: " + message);
        }
    }

    // Менеджер
    public class Manager : Component
    {
        public Manager(Mediator mediator) : base(mediator)
        {
        }

        public override void Receive(string message)
        {
            Console.WriteLine(
                "Менеджер получил сообщение: " + message);
        }
    }

    // Склад
    public class Warehouse : Component
    {
        public Warehouse(Mediator mediator) : base(mediator)
        {
        }

        public override void Receive(string message)
        {
            Console.WriteLine(
                "Склад получил сообщение: " + message);
        }
    }

    // Посредник управления заказами
    public class OrderMediator : Mediator
    {
        private Client? client;
        private Manager? manager;
        private Warehouse? warehouse;

        public void Register(
            Client client,
            Manager manager,
            Warehouse warehouse)
        {
            this.client = client;
            this.manager = manager;
            this.warehouse = warehouse;
        }

        public override void Notify(
            Component sender, string message)
        {
            // Проверка регистрации компонентов
            if (client == null || manager == null
                || warehouse == null)
            {
                Console.WriteLine("Компоненты не зарегистрированы");
                return;
            }

            // Проверка сообщения
            if (string.IsNullOrWhiteSpace(message)
                || message.Length > 500)
            {
                Console.WriteLine("Недопустимое сообщение");
                return;
            }

            // Сообщение от клиента
            if (ReferenceEquals(sender, client))
            {
                Console.WriteLine("Клиент -> Посредник");

                manager.Receive(message);
            }

            // Сообщение от менеджера
            else if (ReferenceEquals(sender, manager))
            {
                Console.WriteLine("Менеджер -> Посредник");

                warehouse.Receive(message);
            }

            // Сообщение со склада
            else if (ReferenceEquals(sender, warehouse))
            {
                Console.WriteLine("Склад -> Посредник");

                manager.Receive(message);
                client.Receive(message);
            }

            // Неизвестный отправитель
            else
            {
                Console.WriteLine("Доступ запрещён");
            }
        }
    }
}
