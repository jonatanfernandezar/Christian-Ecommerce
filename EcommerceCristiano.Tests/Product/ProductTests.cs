using EcommerceCristiano.Domain.Entities;
using Xunit;

namespace EcommerceCristiano.Tests
{
    public class ProductTests
    {
        [Fact]
        public void Update_Should_Change_Product_Properties()
        {
            var product = new Product(Guid.NewGuid(), "Biblia", "Biblia Reina Valera", 20m, 5, "Books");

            product.Update("Biblia NVI", "Biblia Nueva Versión Internacional", 25m, 10, "Books");

            Assert.Equal("Biblia NVI", product.Name);
            Assert.Equal(25m, product.Price);
            Assert.Equal(10, product.Stock);
        }
    }
}
