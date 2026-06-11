using MedicalSupplies.Mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalSupplies.Mvc.Controllers;

public class DataHealthController : Controller
{
    private readonly AppDbContext _context;

    public DataHealthController(AppDbContext context) { _context = context; }

    public async Task<IActionResult> Index()
    {
        // Kiểm tra kết nối DB nhanh
        bool isDbConnected = await _context.Database.CanConnectAsync();
        int totalSupplies = isDbConnected ? await _context.Supplies.CountAsync() : 0;
        int totalCategories = isDbConnected ? await _context.Categories.CountAsync() : 0;

        ViewBag.IsDbConnected = isDbConnected;
        ViewBag.TotalSupplies = totalSupplies;
        ViewBag.TotalCategories = totalCategories;

        return View();
    }
}