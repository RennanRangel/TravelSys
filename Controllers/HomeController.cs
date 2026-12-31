using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using ProjetoHotelAviao.Data;
using ProjetoHotelAviao.Models;

namespace ProjetoHotelAviao.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Listing", "Flights");
        }

        // Destinos em destaque: rotas de voos mais frequentes (top 3).
        var destinos = _context.Flights.AsNoTracking()
            .GroupBy(f => new { f.From, f.To })
            .Select(g => new
            {
                g.Key.From,
                g.Key.To,
                Count = g.Count(),
                MinPrice = g.Min(f => f.Price),
                MinDuration = g.Min(f => f.Duration)
            })
            .OrderByDescending(x => x.Count)
            .Take(3)
            .ToList()
            .Select(x => new
            {
                Nome = x.From + " -> " + x.To,
                Preco = "R$ " + x.MinPrice.ToString("0.00"),
                Meta = x.MinDuration
            })
            .ToList();
        ViewData["Destinos"] = destinos;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
