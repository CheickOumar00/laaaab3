
using System;
using System.Collections.Generic;

namespace Lab3mcd.Visitor
{
    // Общий интерфейс элементов
    public interface IElement
    {
        decimal GetPrice();
        decimal Accept(Visitor visitor);
    }

    // Класс "Продукт" из лабораторной работы №2
    public class Product : IElement
    {
        public string Name { get; }
        public decimal Price { get; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public decimal GetPrice()
        {
            return Price;
        }

        public decimal Accept(Visitor visitor)
        {
            return visitor.VisitProduct(this);
        }
    }

    // Класс "Коробка"
    public class Box : IElement
    {
        private List<IElement> items = new List<IElement>();

        public IReadOnlyList<IElement> Items
            => items.AsReadOnly();

        public void Add(IElement item)
        {
            items.Add(item);
        }

        public decimal GetPrice()
        {
            decimal total = 0;

            foreach (IElement item in items)
            {
                total += item.GetPrice();
            }

            return total;
        }

        public decimal Accept(Visitor visitor)
        {
            return visitor.VisitBox(this);
        }
    }

    // Данные для расчёта скидки
    public class Discount
    {
        public decimal Amount { get; }
        public decimal Rate { get; }

        public Discount(decimal amount, decimal rate)
        {
            Amount = amount;
            Rate = rate;
        }

        public decimal Accept(Visitor visitor)
        {
            return visitor.VisitDiscount(this);
        }
    }

    // Данные для расчёта налога
    public class Tax
    {
        public decimal Amount { get; }
        public decimal Rate { get; }

        public Tax(decimal amount, decimal rate)
        {
            Amount = amount;
            Rate = rate;
        }

        public decimal Accept(Visitor visitor)
        {
            return visitor.VisitTax(this);
        }
    }

    // Абстрактный посетитель
    public abstract class Visitor
    {
        public abstract decimal VisitProduct(Product product);

        public abstract decimal VisitBox(Box box);

        public virtual decimal VisitDiscount(Discount discount)
        {
            return 0;
        }

        public virtual decimal VisitTax(Tax tax)
        {
            return 0;
        }
    }

    // Расчёт стоимости доставки
    public class DeliveryCostCalculator : Visitor
    {
        public override decimal VisitProduct(Product product)
        {
            return 50;
        }

        public override decimal VisitBox(Box box)
        {
            decimal total = 30;

            foreach (IElement item in box.Items)
            {
                total += item.Accept(this);
            }

            return total;
        }
    }

    // Расчёт налогов
    public class TaxCalculator : Visitor
    {
        public override decimal VisitProduct(Product product)
        {
            Tax tax = new Tax(product.Price, 0.20m);

            return tax.Accept(this);
        }

        public override decimal VisitBox(Box box)
        {
            decimal total = 0;

            foreach (IElement item in box.Items)
            {
                total += item.Accept(this);
            }

            return total;
        }

        public override decimal VisitTax(Tax tax)
        {
            return tax.Amount * tax.Rate;
        }
    }

    // Расчёт скидки
    public class DiscountCalculator : Visitor
    {
        public override decimal VisitProduct(Product product)
        {
            Discount discount =
                new Discount(product.Price, 0.10m);

            return discount.Accept(this);
        }

        public override decimal VisitBox(Box box)
        {
            decimal total = 0;

            foreach (IElement item in box.Items)
            {
                total += item.Accept(this);
            }

            return total;
        }

        public override decimal VisitDiscount(Discount discount)
        {
            return discount.Amount * discount.Rate;
        }
    }
}
