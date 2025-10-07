using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class CreateOrderDto
    {
        [Required(ErrorMessage = "Country is required")]
        [MaxLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
        public string Country { get; set; }

        [Required(ErrorMessage = "State is required")]
        [MaxLength(100, ErrorMessage = "State cannot exceed 100 characters")]
        public string State { get; set; }

        public PaymentDto? Payment { get; set; }
    }
    public enum PaymentMethod
    {
        Credit = 0,
        PayPal = 1
    }

    public class PaymentDto
    {
        [Required(ErrorMessage = "Payment method is required")]
        public PaymentMethod Method { get; set; }

        [MaxLength(100, ErrorMessage = "Card name cannot exceed 100 characters")]
        public string? CardName { get; set; }

        [CreditCard(ErrorMessage = "Invalid card number")]
        public string? CardNumber { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        [Range(100, 9999, ErrorMessage = "CVV must be between 100 and 9999")]
        public int? CVV { get; set; }
    }
    public class OrderDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public List<OrderCourseDto> Courses { get; set; }
    }

    public class OrderCourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Cost { get; set; }
    }
    public class CheckoutResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public int CoursesCount { get; set; }
    }
}
