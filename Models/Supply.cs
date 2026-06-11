using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.Models;

public class Supply
{
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string Sku { get; set; } = string.Empty;
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    
    // Foreign Key liên kết với bảng Category
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    
    public string Supplier { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}