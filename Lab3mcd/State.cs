
using System;

namespace Lab3mcd.State
{
    // Абстрактное состояние заказа
    public abstract class OrderState
    {
        public abstract OrderState ProcessOrder();

        public abstract string GetStatus();

        public virtual OrderState Cancel()
        {
            Console.WriteLine("Отмена заказа невозможна");
            return this;
        }
    }

    // Новый заказ
    public class NewState : OrderState
    {
        public override OrderState ProcessOrder()
        {
            return new ProcessingState();
        }

        public override string GetStatus()
        {
            return "Новый";
        }

        public override OrderState Cancel()
        {
            return new CancelledState();
        }
    }

    // Заказ в обработке
    public class ProcessingState : OrderState
    {
        public override OrderState ProcessOrder()
        {
            return new ShippedState();
        }

        public override string GetStatus()
        {
            return "В обработке";
        }

        public override OrderState Cancel()
        {
            return new CancelledState();
        }
    }

    // Отправленный заказ
    public class ShippedState : OrderState
    {
        public override OrderState ProcessOrder()
        {
            return new DeliveredState();
        }

        public override string GetStatus()
        {
            return "Отправлен";
        }
    }

    // Доставленный заказ
    public class DeliveredState : OrderState
    {
        public override OrderState ProcessOrder()
        {
            Console.WriteLine("Заказ уже доставлен");
            return this;
        }

        public override string GetStatus()
        {
            return "Доставлен";
        }
    }

    // Отменённый заказ
    public class CancelledState : OrderState
    {
        public override OrderState ProcessOrder()
        {
            Console.WriteLine(
                "Обработка отменённого заказа невозможна");

            return this;
        }

        public override string GetStatus()
        {
            return "Отменен";
        }
    }

    // Класс "Заказ"
    public class Order
    {
        private OrderState state = new NewState();

        public void ProcessOrder()
        {
            state = state.ProcessOrder();
            ShowStatus();
        }

        public void CancelOrder()
        {
            state = state.Cancel();
            ShowStatus();
        }

        public string GetStatus()
        {
            return state.GetStatus();
        }

        public void ShowStatus()
        {
            Console.WriteLine(
                "Статус заказа: " + GetStatus());
        }
    }
}
