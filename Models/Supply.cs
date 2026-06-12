using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.Models;

public class Supply
{
    public int Id { get; set; }
    
    [Required, MaxLength(50)]
    public string Sku { get; set; } = string.Empty;
    
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    
    public string Supplier { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    
    // Audit Fields (Theo dõi vòng đời dữ liệu)
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; } // Giữ lại của Lab cũ để không bị lỗi tương thích
    
    // Soft Delete (Xóa mềm)
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Concurrency Token (Chống đụng độ dữ liệu - Last Save Wins)
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}