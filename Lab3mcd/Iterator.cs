
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3mcd.Iterator
{
    // Класс "Товар"
    public class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Popularity { get; set; }

        public Product(string name, string category,
                       decimal price, int popularity)
        {
            Name = name;
            Category = category;
            Price = price;
            Popularity = popularity;
        }

        public override string ToString()
        {
            return Name + " | " + Category
                + " | " + Price + " руб."
                + " | Популярность: " + Popularity;
        }
    }

    // Интерфейс итератора
    public interface CatalogIterator
    {
        bool HasNext();
        Product Next();
        List<Product> Next(int count);
        List<Product> GetNext(int count);
        void Reset();
    }

    // Базовый итератор
    public abstract class BaseIterator : CatalogIterator
    {
        protected List<Product> products;
        private int position = 0;

        protected BaseIterator(List<Product> products)
        {
            this.products = products;
        }

        public bool HasNext()
        {
            return position < products.Count;
        }

        public Product Next()
        {
            if (!HasNext())
                throw new InvalidOperationException(
                    "Больше нет товаров");

            return products[position++];
        }

        public List<Product> Next(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            List<Product> result = GetNext(count);

            position += result.Count;

            return result;
        }

        public List<Product> GetNext(int count)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            return products.Skip(position)
                           .Take(count)
                           .ToList();
        }

        public void Reset()
        {
            position = 0;
        }
    }

    // Итератор по категориям
    public class CategoryIterator : BaseIterator
    {
        public CategoryIterator(List<Product> products,
                                string? category = null)
            : base(products
                .Where(p => category == null
                         || p.Category == category)
                .OrderBy(p => p.Category)
                .ToList())
        {
        }
    }

    // Итератор по цене
    public class PriceIterator : BaseIterator
    {
        public PriceIterator(List<Product> products)
            : base(products.OrderBy(p => p.Price)
                           .ToList())
        {
        }
    }

    // Итератор по популярности
    public class PopularityIterator : BaseIterator
    {
        public PopularityIterator(List<Product> products)
            : base(products.OrderByDescending(p => p.Popularity)
                           .ToList())
        {
        }
    }

    // Класс "Каталог"
    public class Catalog
    {
        private CatalogIterator iterator;

        public Catalog(CatalogIterator iterator)
        {
            this.iterator = iterator;
        }

        public void SetIterator(CatalogIterator iterator)
        {
            this.iterator = iterator;
        }

        public void ShowProducts()
        {
            if (!iterator.HasNext())
            {
                Console.WriteLine("Товары не найдены");
                return;
            }

            while (iterator.HasNext())
            {
                Console.WriteLine(iterator.Next());
            }
        }
    }
}
