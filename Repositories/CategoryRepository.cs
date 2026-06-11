using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalSupplies.Mvc.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context) { _context = context; }

    public Task<List<Category>> GetAllWithSuppliesAsync()
    {
        // AsNoTracking() dùng cho truy vấn chỉ đọc, Include để join bảng
        return _context.Categories.Include(c => c.Supplies).AsNoTracking().ToListAsync();
    }
}