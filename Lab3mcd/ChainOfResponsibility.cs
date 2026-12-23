
using System;

namespace Lab3mcd.ChainOfResponsibility
{
    // Запрос на возврат товара
    public class ReturnRequest
    {
        public string ProductName { get; }
        public decimal Amount { get; }

        public ReturnRequest(string productName, decimal amount)
        {
            ProductName = productName;
            Amount = amount;
        }
    }

    // Абстрактный обработчик
    public abstract class Handler
    {
        protected Handler? nextHandler;

        public Handler SetNext(Handler handler)
        {
            nextHandler = handler;
            return handler;
        }

        public abstract void HandleRequest(
            ReturnRequest request);

        protected void PassToNext(ReturnRequest request)
        {
            if (nextHandler != null)
            {
                nextHandler.HandleRequest(request);
            }
            else
            {
                Console.WriteLine(
                    "Запрос передан на ручное рассмотрение");
            }
        }
    }

    // Менеджер
    public class ManagerHandler : Handler
    {
        public override void HandleRequest(
            ReturnRequest request)
        {
            if (request.Amount <= 0)
            {
                Console.WriteLine("Некорректная сумма возврата");
                return;
            }

            if (request.Amount <= 5000)
            {
                Console.WriteLine(
                    "Менеджер одобрил возврат: "
                    + request.ProductName);
            }
            else
            {
                Console.WriteLine(
                    "Менеджер передал запрос руководителю");

                PassToNext(request);
            }
        }
    }

    // Руководитель
    public class SupervisorHandler : Handler
    {
        public override void HandleRequest(
            ReturnRequest request)
        {
            if (request.Amount <= 20000)
            {
                Console.WriteLine(
                    "Руководитель одобрил возврат: "
                    + request.ProductName);
            }
            else
            {
                Console.WriteLine(
                    "Руководитель передал запрос в службу поддержки");

                PassToNext(request);
            }
        }
    }

    // Служба поддержки
    public class SupportHandler : Handler
    {
        public override void HandleRequest(
            ReturnRequest request)
        {
            if (request.Amount <= 50000)
            {
                Console.WriteLine(
                    "Служба поддержки одобрила возврат: "
                    + request.ProductName);
            }
            else
            {
                Console.WriteLine(
                    "Служба поддержки не может обработать запрос");

                PassToNext(request);
            }
        }
    }
}
