using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public interface ISupplyRepository
{
    Task<List<Supply>> GetAllReadOnlyAsync();
    Task<Supply?> GetByIdAsync(int id);
    Task AddAsync(Supply supply);
    Task SaveChangesAsync();
    
    // Tìm kiếm và Thống kê
    IQueryable<Supply> GetQueryable(); 

    Task<List<Supply>> GetTrashAsync();
    Task<Supply?> GetByIdWithDeletedAsync(int id);
    void SetOriginalRowVersion(Supply supply, byte[] rowVersion);

    Task<bool> CheckSkuExistsAsync(string sku, int? excludeId = null);
}