using MedicalSupplies.Mvc.Services;
using MedicalSupplies.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MedicalSupplies.Mvc.Controllers;

public class IssuesController : Controller
{
    private readonly IIssueService _issueService;
    private readonly ISupplyService _supplyService;

    public IssuesController(IIssueService issueService, ISupplyService supplyService)
    {
        _issueService = issueService;
        _supplyService = supplyService;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        // Lấy danh sách vật tư để nạp vào thẻ <select> (Dropdown)
        ViewBag.Supplies = await _supplyService.GetSupplyListAsync();
        return View(new IssueCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IssueCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Supplies = await _supplyService.GetSupplyListAsync();
            return View(model);
        }

        try
        {
            await _issueService.CreateIssueAsync(model);
            TempData["SuccessMessage"] = "Tạo phiếu xuất kho và trừ tồn kho thành công!";
            return RedirectToAction("Index", "Supplies"); // Chuyển về danh sách vật tư
        }
        catch (Exception ex)
        {
            // Bắt lỗi Transaction Rollback
            ModelState.AddModelError(string.Empty, "Lỗi khi xuất kho: " + ex.Message);
            ViewBag.Supplies = await _supplyService.GetSupplyListAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Index() {
        var history = await _issueService.GetIssueHistoryAsync();
        return View(history);
    }
}