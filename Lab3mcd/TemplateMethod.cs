
using System;

namespace Lab3mcd.TemplateMethod
{
    // Абстрактный класс обработки заказа
    public abstract class OrderProcessing
    {
        // Шаблонный метод
        public void ProcessOrder()
        {
            SelectProduct();
            CreateOrder();

            if (!Pay())
            {
                Console.WriteLine("Обработка заказа остановлена");
                return;
            }

            Deliver();

            Console.WriteLine("Заказ успешно обработан");
        }

        protected void SelectProduct()
        {
            Console.WriteLine("Выбор товара");
        }

        protected void CreateOrder()
        {
            Console.WriteLine("Оформление заказа");
        }

        protected virtual bool Pay()
        {
            Console.WriteLine("Оплата заказа");
            return true;
        }

        protected abstract void Deliver();
    }

    // Стандартная обработка заказа
    public class StandardOrderProcessing : OrderProcessing
    {
        protected override void Deliver()
        {
            Console.WriteLine("Стандартная доставка: 5 дней");
        }
    }

    // Экспресс-обработка заказа
    public class ExpressOrderProcessing : OrderProcessing
    {
        protected override void Deliver()
        {
            Console.WriteLine("Экспресс-доставка: 2 дня");
        }
    }

    // Обработка заказа с предоплатой
    public class PrepaidOrderProcessing
        : StandardOrderProcessing
    {
        private bool isPaid;

        public PrepaidOrderProcessing(bool isPaid)
        {
            this.isPaid = isPaid;
        }

        protected override bool Pay()
        {
            if (isPaid)
            {
                Console.WriteLine("Предоплата подтверждена");
                return true;
            }

            Console.WriteLine("Предоплата не получена");
            return false;
        }
    }

    // Класс "Заказ"
    public class Order
    {
        private OrderProcessing processing;

        public Order(OrderProcessing processing)
        {
            this.processing = processing;
        }

        public void Execute()
        {
            processing.ProcessOrder();
        }
    }
}
