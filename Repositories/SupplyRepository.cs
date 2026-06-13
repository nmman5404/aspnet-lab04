using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalSupplies.Mvc.Repositories;

public class SupplyRepository : ISupplyRepository
{
    private readonly AppDbContext _context;

    public SupplyRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Supply>> GetAllReadOnlyAsync()
    {
        return _context.Supplies.Include(s => s.Category).AsNoTracking().ToListAsync();
    }

    public Task<Supply?> GetByIdAsync(int id)
    {
        return _context.Supplies.Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(Supply supply)
    {
        await _context.Supplies.AddAsync(supply);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public IQueryable<Supply> GetQueryable()
    {
        return _context.Supplies.Include(s => s.Category).AsNoTracking();
    }

    // Hàm lấy danh sách vật tư trong thùng rác (Bỏ qua bộ lọc ẩn)
    public Task<List<Supply>> GetTrashAsync()
    {
        return _context.Supplies.IgnoreQueryFilters()
                       .Where(s => s.IsDeleted)
                       .AsNoTracking()
                       .ToListAsync();
    }

    // Hàm tìm vật tư theo Id kể cả khi nó đã bị xóa (để khôi phục)
    public Task<Supply?> GetByIdWithDeletedAsync(int id)
    {
        return _context.Supplies.IgnoreQueryFilters()
                       .FirstOrDefaultAsync(s => s.Id == id);
    }

    public void SetOriginalRowVersion(Supply supply, byte[] rowVersion)
    {
        // Gán lại phiên bản (RowVersion) cũ từ giao diện gửi lên để EF Core đối chiếu
        _context.Entry(supply).Property(s => s.RowVersion).OriginalValue = rowVersion;
    }

    public Task<bool> CheckSkuExistsAsync(string sku, int? excludeId = null)
    {
        var query = _context.Supplies.IgnoreQueryFilters().Where(s => s.Sku == sku);
        
        // Nếu đang ở màn hình Sửa (có excludeId), ta bỏ qua việc so sánh với chính nó
        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }
        
        return query.AnyAsync();
    }
}