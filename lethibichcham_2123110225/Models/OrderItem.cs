using System.ComponentModel.DataAnnotations;

namespace lethibichcham_2123110225.Models;

public class OrderItem
{
    [Key]
    public int OrderItemId { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Required]
    public decimal UnitPrice { get; set; }

    public string? Note { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "PENDING";

    // Không lưu trong DB, tính toán khi cần
    public decimal LineTotal => Quantity * UnitPrice;
}