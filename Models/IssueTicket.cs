namespace MedicalSupplies.Mvc.Models;

public class IssueTicket
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }
    public string Note { get; set; } = string.Empty; 

    // 1 Phiếu xuất kho có nhiều chi tiết vật tư
    public ICollection<IssueTicketItem> IssueItems { get; set; } = new List<IssueTicketItem>();
}