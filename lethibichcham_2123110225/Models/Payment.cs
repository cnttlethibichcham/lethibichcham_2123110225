using System.ComponentModel.DataAnnotations;

namespace lethibichcham_2123110225.Models;

public class Payment
{
    [Key]
    public int PaymentId { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    [StringLength(20)]
    public string PaymentCode { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required]
    public decimal Amount { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "PENDING";

    public DateTime? PaymentTime { get; set; }

    public int? ReceivedBy { get; set; }
}