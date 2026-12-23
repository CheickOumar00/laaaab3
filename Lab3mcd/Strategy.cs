
using System;

namespace Lab3mcd.Strategy
{
    // Абстрактная стратегия оплаты
    public abstract class PaymentStrategy
    {
        public abstract void ProcessPayment(decimal amount);
    }

    // Оплата банковской картой
    public class CreditCardPayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine(
                "Оплата банковской картой: " + amount + " руб.");
        }
    }

    // Оплата через PayPal
    public class PayPalPayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine(
                "Оплата через PayPal: " + amount + " руб.");
        }
    }

    // Наличными при получении
    public class CashPayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine(
                "Наличными при получении: " + amount + " руб.");
        }
    }

    // Перевод при получении
    public class TransferPayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine(
                "Перевод при получении: " + amount + " руб.");
        }
    }

    // Интерфейс API Сбербанка
    public interface ISberbankApi
    {
        void Pay(decimal amount);
    }

    // Имитация API Сбербанка
    public class SberbankApiMock : ISberbankApi
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine(
                "Тестовая оплата через API Сбербанка: "
                + amount + " руб.");
        }
    }

    // Оплата через Сбербанк Онлайн
    public class SberbankPayment : PaymentStrategy
    {
        private readonly ISberbankApi api;

        public SberbankPayment(ISberbankApi api)
        {
            this.api = api;
        }

        public override void ProcessPayment(decimal amount)
        {
            api.Pay(amount);
        }
    }

    // Класс "Заказ"
    public class Order
    {
        private PaymentStrategy strategy;
        private decimal amount;

        public Order(decimal amount, PaymentStrategy strategy)
        {
            this.amount = amount;
            this.strategy = strategy;
        }

        public void SetPaymentStrategy(PaymentStrategy strategy)
        {
            this.strategy = strategy;
        }

        public void Pay()
        {
            strategy.ProcessPayment(amount);
        }
    }
}
