using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.ViewModels;

namespace MedicalSupplies.Mvc.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryListItemViewModel>> GetCategoriesAsync()
    {
        var categories = await _categoryRepository.GetAllWithSuppliesAsync();
        return categories.Select(c => new CategoryListItemViewModel
        {
            Id = c.Id,
            Name = c.Name,
            TotalSupplies = c.Supplies.Count // Đếm số lượng vật tư liên quan
        }).ToList();
    }
}