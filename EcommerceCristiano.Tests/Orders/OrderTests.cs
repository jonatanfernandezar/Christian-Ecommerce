using EcommerceCristiano.Domain.Entities;
using EcommerceCristiano.Domain.Enums;
using Xunit;

namespace EcommerceCristiano.Tests
{
    public class OrderTests
    {
        [Fact]
        public void Order_Should_Start_With_Pending_Status()
        {
            var order = new Order(Guid.NewGuid(), Guid.NewGuid());
            Assert.Equal(OrderStatus.Pending, order.Status);
        }

        [Fact]
        public void AddItem_Should_Add_Item_To_Order()
        {
            var order = new Order(Guid.NewGuid(), Guid.NewGuid());
            order.AddItem(Guid.NewGuid(), 2, 15m);

            Assert.Single(order.Items);
            Assert.Equal(30m, order.Items.First().Quantity * order.Items.First().UnitPrice);
        }
    }
}
