using System;
using EcommerceCristiano.Domain.Entities;
using Xunit;

namespace EcommerceCristiano.Tests.Domain
{
    public class UserTests
    {
        [Fact]
        public void Constructor_Should_CreateUserWithValidProperties()
        {
            // Arrange
            var name = "Jonathan";
            var lastName = "Fernandez";
            var email = "jonathan@test.com";
            var passwordHash = "hashedPassword123";
            var role = EcommerceCristiano.Domain.Enums.UserRole.SuperAdmin;

            // Act
            var user = new User(name, lastName, email, passwordHash, role);

            // Assert
            Assert.NotEqual(Guid.Empty, user.Id); // Id debe generarse
            Assert.Equal(name, user.Name);
            Assert.Equal(lastName, user.LastName);
            Assert.Equal(email, user.Email);
            Assert.Equal(passwordHash, user.PasswordHash);
            Assert.Equal(role, user.Role);
        }

        [Fact]
        public void UpdateProfile_Should_UpdateNameAndLastName()
        {
            // Arrange
            var user = new User("Jonathan", "Fernandez", "jonathan@test.com", "hashedPassword123", EcommerceCristiano.Domain.Enums.UserRole.Customer);

            // Act
            user.UpdateProfile("Arturo", "Ruiz");

            // Assert
            Assert.Equal("Arturo", user.Name);
            Assert.Equal("Ruiz", user.LastName);
        }
    }
}
