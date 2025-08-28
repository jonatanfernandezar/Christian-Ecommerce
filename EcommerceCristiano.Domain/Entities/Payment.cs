using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public decimal Amount { get; private set; }
        public DateTime PaymentDate { get; private set; } = DateTime.UtcNow;
        public string PaymentMethod { get; private set; } // Ej: "CreditCard", "PayPal", "BankTransfer"
        public string Status { get; private set; } // Ej: "Pending", "Completed", "Failed"

        // Navegación
        public Guid UserId { get; private set; }
        public User User { get; private set; }

        private Payment() { } // Requerido por EF

        public Payment(decimal amount, string paymentMethod, string status, User user)
        {
            Amount = amount;
            PaymentMethod = paymentMethod;
            Status = status;
            User = user ?? throw new ArgumentNullException(nameof(user));
            UserId = user.Id;
        }
    }
}