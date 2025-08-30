using EcommerceCristiano.Domain.Entities;
using Xunit;

namespace EcommerceCristiano.Tests
{
    public class PaymentTests
    {
        [Fact]
        public void Constructor_Should_Throw_Exception_When_User_Is_Null()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new Payment(100m, "CreditCard", "Pending", null!)
            );
        }
    }
}
