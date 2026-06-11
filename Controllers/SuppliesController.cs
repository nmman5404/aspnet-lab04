using MedicalSupplies.Mvc.ViewModels;
using MedicalSupplies.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicalSupplies.Mvc.Controllers;

public class SuppliesController : Controller
{
    private readonly ISupplyService _supplyService;

    public SuppliesController(ISupplyService supplyService)
    {
        _supplyService = supplyService;
    }

    public async Task<IActionResult> Index()
    {
        var supplies = await _supplyService.GetSupplyListAsync();
        return View(supplies);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var viewModel = await _supplyService.GetSupplyDetailAsync(id);
        if (viewModel == null) return NotFound($"Không tìm thấy vật tư y tế có mã id = {id}");
        return View(viewModel);
    }

    public async Task<IActionResult> Stats()
    {
        var stats = await _supplyService.GetStatsAsync();
        return View(stats);
    }

    [HttpGet]
    public async Task<IActionResult> Search(SupplySearchViewModel query)
    {
        var result = await _supplyService.SearchSuppliesAsync(query);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SupplyCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplyCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        await _supplyService.CreateSupplyAsync(model);

        TempData["SuccessMessage"] = $"Thêm mới vật tư y tế '{model.Name}' thành công!";
        return RedirectToAction(nameof(Index));
    }
}