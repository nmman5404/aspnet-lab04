namespace MedicalSupplies.Mvc.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Relationship: 1 Category có nhiều Supplies
    public ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}