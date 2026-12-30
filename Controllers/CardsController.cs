using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoHotelAviao.Data;
using ProjetoHotelAviao.Models;

namespace ProjetoHotelAviao.Controllers;

[Authorize]
public class CardsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CardsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCard(string cardNumber, string expiryDate, string nameOnCard, string country, bool saveCard, string returnUrl)
    {
        // CVC removido do parâmetro — nunca deve ser recebido/persistido pelo servidor.
        // Em produção, o processamento do pagamento deve ser feito via gateway (Stripe, PagSeguro, etc.)

        if (!saveCard)
        {
            TempData["Error"] = "Card not saved: 'Securely save' checkbox was not checked.";
            return RedirectToLocal(returnUrl);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) 
        {
            TempData["Error"] = "Card not saved: User not logged in.";
            return Unauthorized();
        }

        // Validação básica do número do cartão
        var cleanNumber = cardNumber?.Replace(" ", "").Replace("-", "") ?? "";
        if (cleanNumber.Length < 4)
        {
            TempData["Error"] = "Invalid card number.";
            return RedirectToLocal(returnUrl);
        }

        // Salvar APENAS os últimos 4 dígitos — nunca o número completo
        var lastFour = cleanNumber.Substring(cleanNumber.Length - 4);

        var card = new UserCard
        {
            UserId = userId,
            LastFourDigits = lastFour,
            ExpiryDate = expiryDate,
            CardHolderName = nameOnCard,
            Country = country,
            CardType = GetCardType(cleanNumber)
        };

        try
        {
            _context.UserCards.Add(card);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Card saved successfully!";
        }
        catch (Exception)
        {
            TempData["Error"] = "Error saving card. Please try again.";
        }

        return RedirectToLocal(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCard(int id, string returnUrl)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var card = await _context.UserCards.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (card != null)
        {
            _context.UserCards.Remove(card);
            await _context.SaveChangesAsync();
        }

        return RedirectToLocal(returnUrl);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Account", new { tab = "payments" });
    }

    private string GetCardType(string number)
    {
        if (number.StartsWith("4")) return "Visa";
        if (number.StartsWith("5")) return "Mastercard";
        if (number.StartsWith("3")) return "Amex";
        return "Visa"; 
    }
}
