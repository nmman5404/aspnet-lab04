using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public interface ISupplyService
{
    Task<List<SupplyListItemViewModel>> GetSupplyListAsync();
    Task<SupplyDetailViewModel?> GetSupplyDetailAsync(int id);
    Task CreateSupplyAsync(SupplyCreateViewModel model);
    Task<SupplySearchViewModel> SearchSuppliesAsync(SupplySearchViewModel query);
    Task<SupplyStatsViewModel> GetStatsAsync();


    Task<bool> SoftDeleteSupplyAsync(int id);
    Task<List<SupplyTrashItemViewModel>> GetTrashAsync();
    Task<bool> RestoreSupplyAsync(int id);
    Task<SupplyEditViewModel?> GetSupplyForEditAsync(int id);
    Task<bool> UpdateSupplyAsync(SupplyEditViewModel model);
    
    Task<SupplyAdjustStockViewModel?> GetSupplyForAdjustStockAsync(int id);
    Task<bool> AdjustStockAsync(SupplyAdjustStockViewModel model);

    Task<bool> CheckSkuExistsAsync(string sku, int? excludeId = null);
}