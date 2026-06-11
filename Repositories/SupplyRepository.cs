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
}