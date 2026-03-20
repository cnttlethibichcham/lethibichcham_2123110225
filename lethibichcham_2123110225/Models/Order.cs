using System.ComponentModel.DataAnnotations;

namespace lethibichcham_2123110225.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Required]
    [StringLength(20)]
    public string OrderCode { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string OrderType { get; set; } = "DINE_IN";

    public int? TableId { get; set; }

    public int? CustomerId { get; set; }

    public int UserId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "PENDING";

    public decimal Subtotal { get; set; } = 0;

    public decimal DiscountValue { get; set; } = 0;

    public decimal Tax { get; set; } = 0;

    public decimal TotalAmount { get; set; } = 0;

    [StringLength(20)]
    public string PaymentStatus { get; set; } = "UNPAID";

    public string? Note { get; set; }
}