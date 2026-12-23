
using Lab3mcd.Command;
using Lab3mcd.Command;
using Lab3mcd.Iterator;
using Lab3mcd.Iterator;
using Lab3mcd.Memento;
using Lab3mcd.Strategy;
using System;
using System.Text;
using Lab3mcd.Memento;
using Lab3mcd.ChainOfResponsibility;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Паттерн Strategy");

        Order order = new Order(
            5000, new CreditCardPayment());

        order.Pay();

        order.SetPaymentStrategy(new PayPalPayment());
        order.Pay();

        order.SetPaymentStrategy(new CashPayment());
        order.Pay();

        order.SetPaymentStrategy(new TransferPayment());
        order.Pay();

        order.SetPaymentStrategy(
            new SberbankPayment(new SberbankApiMock()));

        order.Pay();

        /*
        Добавление нового способа оплаты:

        1. Создать класс CryptocurrencyPayment.
        2. Наследовать класс PaymentStrategy.
        3. Переопределить метод ProcessPayment().
        4. Передать новую стратегию в SetPaymentStrategy().
        5. Вызвать метод Pay().

        Изменять класс Order не требуется.
        */
        Console.WriteLine();
        Console.WriteLine("Паттерн Observer");

        Lab3mcd.Observer.Order observedOrder =
            new Lab3mcd.Observer.Order();

        var client = new Lab3mcd.Observer.ClientNotification();

        var manager = new Lab3mcd.Observer.ManagerNotification();

        var analytics = new Lab3mcd.Observer.AnalyticsSystem();

        // Добавление наблюдателей
        observedOrder.AddObserver(client);
        observedOrder.AddObserver(manager);
        observedOrder.AddObserver(analytics);

        // Изменение статуса заказа
        observedOrder.SetStatus("Оформлен");
        observedOrder.SetStatus("В обработке");
        observedOrder.SetStatus("Проверен");
        observedOrder.SetStatus("Отправлен");

        // Удаление наблюдателя
        observedOrder.RemoveObserver(analytics);

        observedOrder.SetStatus("Доставлен");
        Console.WriteLine();
        Console.WriteLine("Паттерн Command");

        Lift lift = new Lift();
        LiftControl controller = new LiftControl();

        // Выполнение команд
        controller.ExecuteCommand(new MoveUpCommand(lift));
        controller.ExecuteCommand(new MoveUpCommand(lift));
        controller.ExecuteCommand(new OpenDoorCommand(lift));
        controller.ExecuteCommand(new CloseDoorCommand(lift));

        Console.WriteLine("Количество команд: "
            + controller.History.Count);

        Console.WriteLine("Первая команда: "
            + controller.History.GetCommand(0).GetType().Name);

        // Отмена нескольких команд
        controller.Undo();
        controller.Undo();
        controller.Undo();

        Console.WriteLine("Текущий этаж: " + lift.Floor);

        Console.WriteLine("Количество оставшихся команд: "
            + controller.History.Count);

        // Очистка истории
        controller.History.ClearHistory();

        Console.WriteLine("История очищена");
        Console.WriteLine();
Console.WriteLine("Паттерн Template Method");

// Стандартный заказ
Console.WriteLine("\nСтандартный заказ:");

var standardOrder = new Lab3mcd.TemplateMethod.Order(
    new Lab3mcd.TemplateMethod.StandardOrderProcessing());

standardOrder.Execute();

// Экспресс-заказ
Console.WriteLine("\nЭкспресс-заказ:");

var expressOrder = new Lab3mcd.TemplateMethod.Order(
    new Lab3mcd.TemplateMethod.ExpressOrderProcessing());

expressOrder.Execute();

// Заказ с предоплатой
Console.WriteLine("\nЗаказ с предоплатой:");

var prepaidOrder = new Lab3mcd.TemplateMethod.Order(
    new Lab3mcd.TemplateMethod.PrepaidOrderProcessing(true));

prepaidOrder.Execute();
        Console.WriteLine();
        Console.WriteLine("Паттерн Iterator");

        List<Product> catalogProducts = new List<Product>
{
    new Product("Ноутбук", "Электроника", 45000, 90),
    new Product("Смартфон", "Электроника", 25000, 95),
    new Product("Футболка", "Одежда", 1500, 70),
    new Product("Книга", "Книги", 800, 50),
    new Product("Кроссовки", "Одежда", 5000, 85)
};

        // Обход по категориям
        Console.WriteLine("\nСортировка по категориям:");

        Catalog catalog = new Catalog(
            new CategoryIterator(catalogProducts));

        catalog.ShowProducts();

        // Обход по цене
        Console.WriteLine("\nСортировка по цене:");

        catalog.SetIterator(new PriceIterator(catalogProducts));
        catalog.ShowProducts();

        // Обход по популярности
        Console.WriteLine("\nСортировка по популярности:");

        catalog.SetIterator(
            new PopularityIterator(catalogProducts));

        catalog.ShowProducts();

        // Проверка Next(int count)
        Console.WriteLine("\nДва самых дешёвых товара:");

        PriceIterator priceIterator =
            new PriceIterator(catalogProducts);

        foreach (Product product in priceIterator.Next(2))
        {
            Console.WriteLine(product);
        }

        // Проверка Reset и GetNext
        priceIterator.Reset();

        Console.WriteLine("\nПервый товар без перемещения:");

        foreach (Product product in priceIterator.GetNext(1))
        {
            Console.WriteLine(product);
        }

        // Проверка отсутствующей категории
        Console.WriteLine("\nКатегория: Мебель");

        catalog.SetIterator(
            new CategoryIterator(catalogProducts, "Мебель"));

        catalog.ShowProducts();
        Console.WriteLine();
        Console.WriteLine("Паттерн State");

        // Первый заказ
        Console.WriteLine("\nЗаказ №1:");

        var stateOrder = new Lab3mcd.State.Order();

        stateOrder.ShowStatus();

        stateOrder.ProcessOrder();
        stateOrder.ProcessOrder();
        stateOrder.ProcessOrder();

        // Попытка отменить доставленный заказ
        stateOrder.CancelOrder();

        // Второй заказ
        Console.WriteLine("\nЗаказ №2:");

        var cancelledOrder = new Lab3mcd.State.Order();

        cancelledOrder.ShowStatus();
        cancelledOrder.ProcessOrder();
        cancelledOrder.CancelOrder();

        // Попытка обработать отменённый заказ
        cancelledOrder.ProcessOrder();
        Console.WriteLine();
        Console.WriteLine("Паттерн Memento");

        ShoppingCart cart = new ShoppingCart();
        Caretaker caretaker = new Caretaker();

        // Добавление первого товара
        cart.AddProduct("Книга");

        // Сохранение первого состояния
        caretaker.Save(cart);

        // Добавление второго товара
        cart.AddProduct("Ноутбук");

        // Сохранение второго состояния
        caretaker.Save(cart);

        // Добавление третьего товара
        cart.AddProduct("Мышь");

        Console.WriteLine("\nТекущее состояние:");
        cart.ShowProducts();

        // Первая отмена
        Console.WriteLine("\nПервая отмена:");

        caretaker.Undo(cart);
        cart.ShowProducts();

        // Вторая отмена
        Console.WriteLine("\nВторая отмена:");

        caretaker.Undo(cart);
        cart.ShowProducts();

        Console.WriteLine("\nКоличество сохранений: "
            + caretaker.Count);
        Console.WriteLine();
        Console.WriteLine("Паттерн Visitor");

        var visitorBook =
            new Lab3mcd.Visitor.Product("Книга", 500);

        var visitorKeyboard =
            new Lab3mcd.Visitor.Product("Клавиатура", 900);

        var visitorMouse =
            new Lab3mcd.Visitor.Product("Мышь", 400);

        // Внутренняя коробка
        var visitorBox = new Lab3mcd.Visitor.Box();

        visitorBox.Add(visitorKeyboard);
        visitorBox.Add(visitorMouse);

        // Основная коробка
        var visitorOrder = new Lab3mcd.Visitor.Box();

        visitorOrder.Add(visitorBook);
        visitorOrder.Add(visitorBox);

        // Расчёты
        decimal visitorPrice = visitorOrder.GetPrice();

        decimal deliveryCost = visitorOrder.Accept(
            new Lab3mcd.Visitor.DeliveryCostCalculator());

        decimal taxCost = visitorOrder.Accept(
            new Lab3mcd.Visitor.TaxCalculator());

        decimal discountCost = visitorOrder.Accept(
            new Lab3mcd.Visitor.DiscountCalculator());

        decimal finalPrice = visitorPrice + deliveryCost
            + taxCost - discountCost;

        Console.WriteLine("Стоимость товаров: "
            + visitorPrice + " руб.");

        Console.WriteLine("Стоимость доставки: "
            + deliveryCost + " руб.");

        Console.WriteLine("Налог: " + taxCost + " руб.");

        Console.WriteLine("Скидка: " + discountCost + " руб.");

        Console.WriteLine("Итоговая стоимость: "
            + finalPrice + " руб.");
        Console.WriteLine();
        Console.WriteLine("Паттерн Mediator");

        // Создание посредника
        var orderMediator =
            new Lab3mcd.Mediator.OrderMediator();

        // Создание компонентов
        var mediatorClient =
            new Lab3mcd.Mediator.Client(orderMediator);

        var mediatorManager =
            new Lab3mcd.Mediator.Manager(orderMediator);

        var mediatorWarehouse =
            new Lab3mcd.Mediator.Warehouse(orderMediator);

        // Регистрация компонентов
        orderMediator.Register(
            mediatorClient,
            mediatorManager,
            mediatorWarehouse);

        // Клиент оформляет заказ
        mediatorClient.Send("Новый заказ: Ноутбук");

        Console.WriteLine();

        // Менеджер отправляет запрос на склад
        mediatorManager.Send("Подготовить ноутбук к отправке");

        Console.WriteLine();

        // Склад подтверждает отправку
        mediatorWarehouse.Send("Заказ отправлен клиенту");

        Console.WriteLine();

        // Проверка недопустимого сообщения
        mediatorClient.Send("");
        Console.WriteLine();
        Console.WriteLine("Паттерн Chain of Responsibility");

        // Создание обработчиков
        Handler managerHandler = new ManagerHandler();
        Handler supervisorHandler = new SupervisorHandler();
        Handler supportHandler = new SupportHandler();

        // Создание цепочки
        managerHandler.SetNext(supervisorHandler)
                      .SetNext(supportHandler);

        // Первый запрос
        Console.WriteLine("\nЗапрос №1: 3000 руб.");

        managerHandler.HandleRequest(
            new ReturnRequest("Наушники", 3000));

        // Второй запрос
        Console.WriteLine("\nЗапрос №2: 15000 руб.");

        managerHandler.HandleRequest(
            new ReturnRequest("Монитор", 15000));

        // Третий запрос
        Console.WriteLine("\nЗапрос №3: 45000 руб.");

        managerHandler.HandleRequest(
            new ReturnRequest("Ноутбук", 45000));

        // Четвёртый запрос
        Console.WriteLine("\nЗапрос №4: 80000 руб.");

        managerHandler.HandleRequest(
            new ReturnRequest("Телевизор", 80000));

        // Проверка некорректной суммы
        Console.WriteLine("\nЗапрос №5: -100 руб.");

        managerHandler.HandleRequest(
            new ReturnRequest("Товар", -100));
    }
}
