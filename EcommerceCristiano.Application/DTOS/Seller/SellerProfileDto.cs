using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceCristiano.Application.DTOs
{
    public class SellerProfileDto
    {
        public Guid Id { get; set; }
        public string StoreName { get; set; }
        public string Description { get; set; }
        public string ContactEmail { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public Guid UserId { get; set; }
    }
}