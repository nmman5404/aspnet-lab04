namespace MedicalSupplies.Mvc.ViewModels;

// Kế thừa toàn bộ Validation từ CreateViewModel để tái sử dụng
public class SupplyEditViewModel : SupplyCreateViewModel
{
    public int Id { get; set; }
    
    // Trường này dùng để giữ phiên bản của data khi User mở form
    public string? RowVersion { get; set; } = string.Empty; 
}