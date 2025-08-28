using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public Guid SellerId { get; private set; }
        public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
        public Enums.OrderStatus Status { get; private set; } = Enums.OrderStatus.Pending;

        public List<OrderItem> Items { get; private set; } = new();

        private Order() { }

        public Order(Guid userId, Guid sellerId)
        {
            UserId = userId;
            SellerId = sellerId;
        }

        public void AddItem(Guid productId, int quantity, decimal price)
        {
            Items.Add(new OrderItem(productId, quantity, price));
        }
    }
}