namespace MedicalSupplies.Mvc.Models;

public class IssueTicketItem
{
    public int Id { get; set; }
    public int IssueTicketId { get; set; }
    public IssueTicket? IssueTicket { get; set; }

    public int SupplyId { get; set; }
    public Supply? Supply { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}