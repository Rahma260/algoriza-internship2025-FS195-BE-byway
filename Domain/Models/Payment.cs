using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public enum Method{
        Credit,
        PayPal
    }
    public class Payment
    {
        public int Id { get; set; }
        public Method Method { get; set; }
        [MaxLength(100)]
        public string? CardName { get; set; }
        [CreditCard]
        public string? CardNumber { get; set; }
        public DateOnly? ExpiryDate { get; set; }
        [Range(100, 9999)]
        public int? CVV { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }

    }
}
