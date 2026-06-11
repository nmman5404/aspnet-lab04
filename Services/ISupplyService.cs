using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public interface ISupplyService
{
    Task<List<SupplyListItemViewModel>> GetSupplyListAsync();
    Task<SupplyDetailViewModel?> GetSupplyDetailAsync(int id);
    Task CreateSupplyAsync(SupplyCreateViewModel model);
    Task<SupplySearchViewModel> SearchSuppliesAsync(SupplySearchViewModel query);
    Task<SupplyStatsViewModel> GetStatsAsync();
}