namespace MedicalSupplies.Mvc.Options;

public class AppSettings
{
    public string AppName { get; set; } = string.Empty;
    public int LowStockThreshold { get; set; }
}