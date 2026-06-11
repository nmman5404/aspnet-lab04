using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public interface ICategoryService
{
    Task<List<CategoryListItemViewModel>> GetCategoriesAsync();
}