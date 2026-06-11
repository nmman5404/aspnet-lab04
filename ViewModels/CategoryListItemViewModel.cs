namespace MedicalSupplies.Mvc.ViewModels;

public class CategoryListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TotalSupplies { get; set; } // Số lượng vật tư thuộc danh mục này
}