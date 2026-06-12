using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyAdjustStockViewModel
{
    public int Id { get; set; }
    
    // Thêm dấu ? để tắt lỗi Required ngầm định
    public string? Name { get; set; } 
    public string? Sku { get; set; } 
    public string? RowVersion { get; set; } 

    [Required(ErrorMessage = "Vui lòng nhập số lượng.")]
    [Range(0, 100000, ErrorMessage = "Số lượng tồn kho không được nhỏ hơn 0.")]
    public int Quantity { get; set; }
}