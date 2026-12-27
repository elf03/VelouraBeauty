using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VelouraBeauty.Data;
using VelouraBeauty.Models;
using VelouraBeauty.ViewModels;

namespace VelouraBeauty.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var model = new HomeIndexViewModel
        {
            Products = _context.MakeupProducts.ToList(),
            Tutorials = _context.MakeupTutorials.ToList()
        };

        return View(model);
    }

public IActionResult Information()
{
    return View();
}

public IActionResult About()
{
    return View();
}

public IActionResult Contact()
{
    return View();
}
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}