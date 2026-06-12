using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MedicalSupplies.Mvc.Models;
using MedicalSupplies.Mvc.Services;

namespace MedicalSupplies.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ISupplyService _supplyService;
    public HomeController(ILogger<HomeController> logger, ISupplyService supplyService)
    {
        _logger = logger;
        _supplyService = supplyService;
    }

    public async Task<IActionResult> Index()
    {
        // Lấy thống kê truyền ra trang chủ
        var stats = await _supplyService.GetStatsAsync();
        ViewBag.Stats = stats;
        return View();
    }

    // Action xử lý trang Privacy 
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}