using System.ComponentModel.DataAnnotations;

namespace lethibichcham_2123110225.Models;

public class Table
{
    [Key]
    public int TableId { get; set; }

    [Required]
    [StringLength(10)]
    public string TableNumber { get; set; } = string.Empty;

    public int Capacity { get; set; } = 2;

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Available";

    [StringLength(50)]
    public string? Area { get; set; }

    public bool IsActive { get; set; } = true;
}