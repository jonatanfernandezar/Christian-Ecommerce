using System;
using System.Collections.Generic;
using System.Linq;

namespace EcommerceCristiano.Domain.Entities
{
    public class Cart
    {
        public Guid CartId { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

        public void AddItem(Guid productId, int quantity, decimal price)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                Items.Add(new CartItem
                {
                    CartItemId = Guid.NewGuid(),
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = price
                });
            }
        }

        public void RemoveItem(Guid productId)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void ClearItems()
        {
            Items.Clear();
        }

        public decimal GetTotal()
        {
            return Items.Sum(i => i.UnitPrice * i.Quantity);
        }
    }
}