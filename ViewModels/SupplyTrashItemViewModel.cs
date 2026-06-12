namespace MedicalSupplies.Mvc.ViewModels;

public class SupplyTrashItemViewModel
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DeletedAtText { get; set; } = string.Empty;
}