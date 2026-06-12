using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.ViewModels;

public class IssueCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn vật tư cần xuất.")]
    public int SupplyId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng.")]
    [Range(1, 10000, ErrorMessage = "Số lượng xuất phải từ 1 đến 10.000")]
    public int Quantity { get; set; }

    public string? Note { get; set; } = string.Empty;
}