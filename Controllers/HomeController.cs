using Microsoft.AspNetCore.Mvc;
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
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g =>
            {
                var primeira = g.OrderBy(f => f.Price).First();
                return new
                {
                    Nome = g.Key.From + " -> " + g.Key.To,
                    Preco = "R$ " + primeira.Price.ToString("0.00"),
                    Meta = primeira.Duration
                };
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
