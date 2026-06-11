using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllWithSuppliesAsync();
}