
using System;
using System.Collections.Generic;

namespace Lab3mcd.Memento
{
    // Класс для сохранения состояния корзины
    public class Memento
    {
        private readonly List<string> products;

        public Memento(List<string> products)
        {
            this.products = new List<string>(products);
        }

        public List<string> GetState()
        {
            return new List<string>(products);
        }
    }

    // Класс "Корзина покупок"
    public class ShoppingCart
    {
        private List<string> products = new List<string>();

        public void AddProduct(string product)
        {
            products.Add(product);

            Console.WriteLine("Добавлен товар: " + product);
        }

        public void RemoveProduct(string product)
        {
            if (products.Remove(product))
            {
                Console.WriteLine(
                    "Удалён товар: " + product);
            }
            else
            {
                Console.WriteLine("Товар не найден");
            }
        }

        // Сохранение состояния
        public Memento SaveState()
        {
            return new Memento(products);
        }

        // Восстановление состояния
        public void RestoreState(Memento memento)
        {
            products = memento.GetState();

            Console.WriteLine("Состояние корзины восстановлено");
        }

        public void ShowProducts()
        {
            Console.WriteLine("Содержимое корзины:");

            if (products.Count == 0)
            {
                Console.WriteLine("Корзина пуста");
                return;
            }

            foreach (string product in products)
            {
                Console.WriteLine("- " + product);
            }
        }
    }

    // Управление историей состояний
    public class Caretaker
    {
        private Stack<Memento> history
            = new Stack<Memento>();

        public void Save(ShoppingCart cart)
        {
            history.Push(cart.SaveState());

            Console.WriteLine("Состояние сохранено");
        }

        public void Undo(ShoppingCart cart)
        {
            if (history.Count > 0)
            {
                cart.RestoreState(history.Pop());
            }
            else
            {
                Console.WriteLine("Нет сохранённых состояний");
            }
        }

        public int Count => history.Count;
    }
}
