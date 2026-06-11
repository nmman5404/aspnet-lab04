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

    public SupplyService(ISupplyRepository supplyRepository, IOptions<AppSettings> options)
    {
        _supplyRepository = supplyRepository;
        _settings = options.Value;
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
}