using MedicalSupplies.Mvc.ViewModels;
using MedicalSupplies.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        bool isSkuExists = await _supplyService.CheckSkuExistsAsync(model.Sku);
        if (isSkuExists)
        {
            ModelState.AddModelError("Sku", "Lỗi nghiệp vụ: Mã SKU này đã tồn tại trong hệ thống (hoặc đang nằm trong thùng rác)!");
            return View(model);
        }
        
        await _supplyService.CreateSupplyAsync(model);

        TempData["SuccessMessage"] = $"Thêm mới vật tư y tế '{model.Name}' thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var supply = await _supplyService.GetSupplyDetailAsync(id);
        if (supply == null) return NotFound();
        return View(supply);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var success = await _supplyService.SoftDeleteSupplyAsync(id);
        if (!success) return NotFound();

        TempData["SuccessMessage"] = "Đã chuyển vật tư vào thùng rác an toàn.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Trash()
    {
        var trash = await _supplyService.GetTrashAsync();
        return View(trash);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        var success = await _supplyService.RestoreSupplyAsync(id);
        if (!success) return NotFound();

        TempData["SuccessMessage"] = "Đã khôi phục vật tư thành công.";
        return RedirectToAction(nameof(Trash));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _supplyService.GetSupplyForEditAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplyEditViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        bool isSkuExists = await _supplyService.CheckSkuExistsAsync(model.Sku, model.Id);
        if (isSkuExists)
        {
            ModelState.AddModelError("Sku", "Lỗi nghiệp vụ: Mã SKU này đã được sử dụng cho một vật tư khác (hoặc đang nằm trong thùng rác)!");
            return View(model);
        }
        
        try
        {
            var success = await _supplyService.UpdateSupplyAsync(model);
            if (!success) return NotFound();

            TempData["SuccessMessage"] = "Cập nhật vật tư thành công!";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException) // Bắt lỗi 2 người sửa cùng lúc
        {
            ModelState.AddModelError(string.Empty, "LỖI ĐỤNG ĐỘ: Dữ liệu này vừa được người khác cập nhật! Vui lòng F5 tải lại trang để xem dữ liệu mới nhất trước khi lưu.");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> AdjustStock(int id)
    {
        var model = await _supplyService.GetSupplyForAdjustStockAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(int id, SupplyAdjustStockViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        
        try
        {
            var success = await _supplyService.AdjustStockAsync(model);
            if (!success) return NotFound();

            TempData["SuccessMessage"] = "Điều chỉnh số lượng tồn kho thành công!";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(string.Empty, "LỖI ĐỤNG ĐỘ: Số lượng tồn kho vừa bị nhân viên khác thay đổi! Hãy tải lại trang.");
            return View(model);
        }
    }
}