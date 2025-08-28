using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid SellerId { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public string Category { get; private set; }

        private Product() { }

        public Product(Guid sellerId, string name, string description, decimal price, int stock, string category)
        {
            SellerId = sellerId;
            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
            Category = category;
        }

        public void Update(string name, string description, decimal price, int stock, string category)
        {
            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
            Category = category;
        }

    }
}