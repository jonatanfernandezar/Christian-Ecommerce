using EcommerceCristiano.Domain.Entities;
using Xunit;

namespace EcommerceCristiano.Tests
{
    public class CartTests
    {
        [Fact]
        public void AddItem_Should_Add_New_Item_When_Not_Exists()
        {
            var cart = new Cart();
            cart.AddItem(Guid.NewGuid(), 2, 10m);

            Assert.Single(cart.Items);
            Assert.Equal(20m, cart.GetTotal());
        }

        [Fact]
        public void AddItem_Should_Increase_Quantity_When_Item_Already_Exists()
        {
            var productId = Guid.NewGuid();
            var cart = new Cart();
            cart.AddItem(productId, 1, 10m);

            cart.AddItem(productId, 2, 10m);

            Assert.Single(cart.Items);
            Assert.Equal(3, cart.Items.First().Quantity);
            Assert.Equal(30m, cart.GetTotal());
        }

        [Fact]
        public void RemoveItem_Should_Remove_Existing_Item()
        {
            var productId = Guid.NewGuid();
            var cart = new Cart();
            cart.AddItem(productId, 1, 10m);

            cart.RemoveItem(productId);

            Assert.Empty(cart.Items);
        }
    }
}
