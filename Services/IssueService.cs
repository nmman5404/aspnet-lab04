using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace MedicalSupplies.Mvc.Services;

public class IssueService : IIssueService
{
    private readonly AppDbContext _context;

    public IssueService(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateIssueAsync(IssueCreateViewModel model)
    {
        // BẮT ĐẦU TRANSACTION
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Kiểm tra vật tư có tồn tại không và tồn kho có đủ không
            var supply = await _context.Supplies.FirstOrDefaultAsync(p => p.Id == model.SupplyId);
            if (supply == null) throw new Exception("Vật tư không tồn tại.");
            if (supply.Quantity < model.Quantity) throw new Exception("Tồn kho không đủ để xuất.");

            // 2. Tạo Phiếu xuất kho
            var ticket = new IssueTicket
            {
                CreatedAt = DateTime.Now,
                Note = model.Note,
                TotalAmount = supply.UnitPrice * model.Quantity
            };
            _context.IssueTickets.Add(ticket);
            await _context.SaveChangesAsync(); // Cần lưu để lấy ticket.Id

            // 3. Tạo Chi tiết phiếu xuất
            var item = new IssueTicketItem
            {
                IssueTicketId = ticket.Id,
                SupplyId = supply.Id,
                Quantity = model.Quantity,
                UnitPrice = supply.UnitPrice
            };
            _context.IssueTicketItems.Add(item);

            // 4. Trừ số lượng tồn kho
            supply.Quantity -= model.Quantity;

            // Lưu thay đổi của item và supply
            await _context.SaveChangesAsync();
            
            // XÁC NHẬN TRANSACTION (Thành công toàn bộ)
            await transaction.CommitAsync();
        }
        catch
        {
            // NẾU CÓ LỖI: HỦY BỎ TẤT CẢ (Rollback)
            await transaction.RollbackAsync();
            throw; // Ném lỗi ra ngoài để Controller hiển thị
        }
    }

    public async Task<List<IssueListItemViewModel>> GetIssueHistoryAsync() {
    var issues = await _context.IssueTickets.AsNoTracking().OrderByDescending(i => i.CreatedAt).ToListAsync();
    return issues.Select(i => new IssueListItemViewModel {
        Id = i.Id, CreatedAtText = i.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
        Note = i.Note, TotalAmount = i.TotalAmount
    }).ToList();
}
}