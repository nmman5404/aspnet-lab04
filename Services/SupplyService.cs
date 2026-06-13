using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Options;
using MedicalSupplies.Mvc.Repositories;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MedicalSupplies.Mvc.Services;

public class SupplyService : ISupplyService
{
    private readonly ISupplyRepository _supplyRepository;
    private readonly AppSettings _settings;
    private readonly ILogger<SupplyService> _logger;

    public SupplyService(ISupplyRepository supplyRepository, IOptions<AppSettings> options, ILogger<SupplyService> logger)
    {
        _supplyRepository = supplyRepository;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<List<SupplyListItemViewModel>> GetSupplyListAsync()
    {
        var supplies = await _supplyRepository.GetAllReadOnlyAsync();
        return supplies.Select(MapToListItem).ToList();
    }

    public async Task<SupplyDetailViewModel?> GetSupplyDetailAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null) return null;

        return new SupplyDetailViewModel
        {
            Id = supply.Id, Sku = supply.Sku, Name = supply.Name,
            Category = supply.Category?.Name ?? "N/A", Supplier = supply.Supplier,
            UnitPrice = supply.UnitPrice, Quantity = supply.Quantity,
            MinStock = _settings.LowStockThreshold, // Cấu hình từ appsettings
            LastUpdatedAt = supply.LastUpdatedAt
        };
    }

    public async Task CreateSupplyAsync(SupplyCreateViewModel model)
    {
        var newSupply = new Supply
        {
            Sku = model.Sku, Name = model.Name,
            CategoryId = 1, // Tạm thời hardcode Category 1 cho chức năng Create, phần sau sẽ xử lý Form Select
            Supplier = model.Supplier, UnitPrice = model.UnitPrice,
            Quantity = model.Quantity, MinStock = model.MinStock,
            LastUpdatedAt = DateTime.Now
        };

        await _supplyRepository.AddAsync(newSupply);
        await _supplyRepository.SaveChangesAsync();
        _logger.LogInformation("Đã tạo mới vật tư. Sku={Sku}, Name={Name}", newSupply.Sku, newSupply.Name);
    }

    public async Task<SupplySearchViewModel> SearchSuppliesAsync(SupplySearchViewModel query)
    {
        var data = _supplyRepository.GetQueryable();

        if (!string.IsNullOrEmpty(query.Keyword))
            data = data.Where(s => s.Name.Contains(query.Keyword) || s.Sku.Contains(query.Keyword));
        
        if (!string.IsNullOrEmpty(query.Category))
            data = data.Where(s => s.Category!.Name.Contains(query.Category));
            
        if (!string.IsNullOrEmpty(query.Supplier))
            data = data.Where(s => s.Supplier.Contains(query.Supplier));

        if (query.MinPrice.HasValue)
            data = data.Where(s => s.UnitPrice >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            data = data.Where(s => s.UnitPrice <= query.MaxPrice.Value);

        var results = await data.ToListAsync();
        query.Results = results.Select(MapToListItem).ToList();
        return query;
    }

    public async Task<SupplyStatsViewModel> GetStatsAsync()
    {
        var data = await _supplyRepository.GetAllReadOnlyAsync();
        int totalSupplies = data.Count;
        int totalQuantity = data.Sum(s => s.Quantity);
        decimal totalValue = data.Sum(s => s.UnitPrice * s.Quantity);

        return new SupplyStatsViewModel
        {
            TotalSupplies = totalSupplies, TotalQuantity = totalQuantity, TotalInventoryValue = totalValue,
            OutOfStockCount = data.Count(s => s.Quantity <= 0),
            NeedReorderCount = data.Count(s => s.Quantity > 0 && s.Quantity <= _settings.LowStockThreshold),
            NormalStockCount = data.Count(s => s.Quantity > _settings.LowStockThreshold),
            AvgInventoryValue = totalSupplies > 0 ? totalValue / totalSupplies : 0,
            AvgQuantity = totalSupplies > 0 ? (double)totalQuantity / totalSupplies : 0
        };
    }

    private SupplyListItemViewModel MapToListItem(Supply s)
    {
        return new SupplyListItemViewModel
        {
            Id = s.Id, Sku = s.Sku, Name = s.Name,
            Category = s.Category?.Name ?? "N/A", UnitPrice = s.UnitPrice,
            Quantity = s.Quantity, MinStock = _settings.LowStockThreshold
        };
    }

    public async Task<bool> SoftDeleteSupplyAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null) return false;

        // Xóa mềm: Bật cờ IsDeleted và cập nhật thời gian
        supply.IsDeleted = true;
        supply.DeletedAt = DateTime.Now;
        supply.UpdatedAt = DateTime.Now;

        await _supplyRepository.SaveChangesAsync();
        _logger.LogWarning("Đã xóa mềm (Soft Delete) vật tư có Id={Id}", id);
        return true;
    }

    public async Task<List<SupplyTrashItemViewModel>> GetTrashAsync()
    {
        var trash = await _supplyRepository.GetTrashAsync();
        return trash.Select(s => new SupplyTrashItemViewModel
        {
            Id = s.Id,
            Sku = s.Sku,
            Name = s.Name,
            DeletedAtText = s.DeletedAt?.ToString("dd/MM/yyyy HH:mm") ?? ""
        }).ToList();
    }

    public async Task<bool> RestoreSupplyAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdWithDeletedAsync(id);
        if (supply == null || !supply.IsDeleted) return false;

        // Khôi phục: Tắt cờ IsDeleted
        supply.IsDeleted = false;
        supply.DeletedAt = null;
        supply.UpdatedAt = DateTime.Now;

        await _supplyRepository.SaveChangesAsync();
        _logger.LogInformation("Đã khôi phục (Restore) vật tư có Id={Id} từ thùng rác", id);
        return true;
    }

    public async Task<SupplyEditViewModel?> GetSupplyForEditAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null || supply.IsDeleted) return null;

        return new SupplyEditViewModel
        {
            Id = supply.Id, Sku = supply.Sku, Name = supply.Name,
            Category = supply.CategoryId.ToString(), // Tạm thời map string
            Supplier = supply.Supplier, UnitPrice = supply.UnitPrice,
            Quantity = supply.Quantity, MinStock = supply.MinStock,
            // Chuyển RowVersion (byte[]) sang chuỗi Base64 để nhét vào HTML
            RowVersion = Convert.ToBase64String(supply.RowVersion) 
        };
    }

    public async Task<bool> UpdateSupplyAsync(SupplyEditViewModel model)
    {
        var supply = await _supplyRepository.GetByIdAsync(model.Id);
        if (supply == null || supply.IsDeleted) return false;

        supply.Sku = model.Sku;
        supply.Name = model.Name;
        supply.Supplier = model.Supplier;
        supply.UnitPrice = model.UnitPrice;
        supply.Quantity = model.Quantity;
        supply.MinStock = model.MinStock;
        supply.UpdatedAt = DateTime.Now;

        supply.RowVersion = Guid.NewGuid().ToByteArray();

        string safeRowVersion = model.RowVersion ?? "";
        _supplyRepository.SetOriginalRowVersion(supply, Convert.FromBase64String(safeRowVersion));

        await _supplyRepository.SaveChangesAsync();
        _logger.LogInformation("Đã cập nhật thông tin vật tư có Id={Id}", model.Id);
        return true;
    }

    public async Task<SupplyAdjustStockViewModel?> GetSupplyForAdjustStockAsync(int id)
    {
        var supply = await _supplyRepository.GetByIdAsync(id);
        if (supply == null || supply.IsDeleted) return null;

        return new SupplyAdjustStockViewModel
        {
            Id = supply.Id, Name = supply.Name, Sku = supply.Sku,
            Quantity = supply.Quantity,
            RowVersion = Convert.ToBase64String(supply.RowVersion)
        };
    }

    public async Task<bool> AdjustStockAsync(SupplyAdjustStockViewModel model)
    {
        var supply = await _supplyRepository.GetByIdAsync(model.Id);
        if (supply == null || supply.IsDeleted) return false;

        supply.Quantity = model.Quantity;
        supply.UpdatedAt = DateTime.Now;

        supply.RowVersion = Guid.NewGuid().ToByteArray();
        
        string safeRowVersion = model.RowVersion ?? "";
        
        _supplyRepository.SetOriginalRowVersion(supply, Convert.FromBase64String(safeRowVersion));

        await _supplyRepository.SaveChangesAsync();
        return true;
    }

    public Task<bool> CheckSkuExistsAsync(string sku, int? excludeId = null)
    {
        return _supplyRepository.CheckSkuExistsAsync(sku, excludeId);
    }
}