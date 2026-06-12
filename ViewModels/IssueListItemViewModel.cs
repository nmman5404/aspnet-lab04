namespace MedicalSupplies.Mvc.ViewModels;
public class IssueListItemViewModel {
    public int Id { get; set; }
    public string CreatedAtText { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}