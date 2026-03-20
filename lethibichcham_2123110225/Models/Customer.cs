using System.ComponentModel.DataAnnotations;

namespace lethibichcham_2123110225.Models;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(15)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Email { get; set; }

    public string? Address { get; set; }

    public int LoyaltyPoints { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}