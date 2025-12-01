using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SecureOrderAPI.Models;


public class Order
{
    [Key]
    public int Id { get; set; }


    [Required]
    [MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;


    [Required]
    public int Quantity { get; set; }


    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }


    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }


    // Foreign key to Identity user
    [Required]
    public string UserId { get; set; } = string.Empty;
}