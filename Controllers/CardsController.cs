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

        // Validação do número do cartão: 13-19 dígitos, apenas dígitos e dígito verificador (Luhn)
        var cleanNumber = cardNumber?.Replace(" ", "").Replace("-", "") ?? "";
        if (cleanNumber.Length < 13 || cleanNumber.Length > 19 || !cleanNumber.All(char.IsDigit) || !PassesLuhn(cleanNumber))
        {
            TempData["Error"] = "Invalid card number.";
            return RedirectToLocal(returnUrl);
        }

        if (!IsExpiryValid(expiryDate))
        {
            TempData["Error"] = "Invalid or expired card expiry date.";
            return RedirectToLocal(returnUrl);
        }

        if (string.IsNullOrWhiteSpace(nameOnCard))
        {
            TempData["Error"] = "Card holder name is required.";
            return RedirectToLocal(returnUrl);
        }

        var cardType = GetCardType(cleanNumber);
        if (cardType == null)
        {
            TempData["Error"] = "Unsupported card brand.";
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
            CardType = cardType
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

    private static bool PassesLuhn(string number)
    {
        var sum = 0;
        var alternate = false;
        for (var i = number.Length - 1; i >= 0; i--)
        {
            var digit = number[i] - '0';
            if (alternate)
            {
                digit *= 2;
                if (digit > 9) digit -= 9;
            }
            sum += digit;
            alternate = !alternate;
        }
        return sum % 10 == 0;
    }

    private static bool IsExpiryValid(string? expiryDate)
    {
        if (string.IsNullOrWhiteSpace(expiryDate)) return false;
        var parts = expiryDate.Trim().Split('/');
        if (parts.Length != 2) return false;
        if (!int.TryParse(parts[0], out var month) || month < 1 || month > 12) return false;
        if (!int.TryParse(parts[1], out var year)) return false;
        if (parts[1].Length == 2) year += 2000;
        else if (parts[1].Length != 4) return false;
        // Cartão é válido até o fim do mês de validade
        var expiryEnd = new DateTime(year, month, 1).AddMonths(1).AddDays(-1).Date;
        return expiryEnd >= DateTime.Today;
    }

    private static string? GetCardType(string number)
    {
        if (number.StartsWith("4"))
        {
            // BINs Elo que começam com 4 devem ser testados antes de Visa
            if (IsElo(number)) return "Elo";
            return "Visa";
        }
        if (number.StartsWith("5") && number.Length >= 2 && int.TryParse(number[..2], out var prefix52) && prefix52 >= 51 && prefix52 <= 55)
            return "Mastercard";
        if (number.Length >= 4 && int.TryParse(number[..4], out var prefix4) && prefix4 >= 2221 && prefix4 <= 2720)
            return "Mastercard";
        if (number.StartsWith("34") || number.StartsWith("37")) return "Amex";
        if (IsElo(number)) return "Elo";
        return null;
    }

    private static bool IsElo(string number)
    {
        string[] eloPrefixes = { "401178", "401179", "431274", "438935", "451416", "457393", "457631", "457632", "504175", "506699", "5067", "509", "636297", "636368", "636369", "650031", "650033", "650035", "65036" };
        foreach (var p in eloPrefixes)
        {
            if (number.StartsWith(p)) return true;
        }
        if (number.Length >= 6)
        {
            var first6 = int.TryParse(number[..6], out var v) ? v : 0;
            if (first6 >= 506699 && first6 <= 506799) return true;
        }
        return false;
    }
}
