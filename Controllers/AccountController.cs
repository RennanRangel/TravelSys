using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjetoHotelAviao.Data;
using ProjetoHotelAviao.Models;
using ProjetoHotelAviao.Models.ViewModels;
using ProjetoHotelAviao.Services.Email;
using Microsoft.EntityFrameworkCore;

namespace ProjetoHotelAviao.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context,
        IEmailSender emailSender,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _context = context;
        _emailSender = emailSender;
        _configuration = configuration;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Index(string tab)
    {
        ViewBag.ActiveTab = tab ?? "account";
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        var viewModel = new AccountIndexViewModel
        {
            User = user,
            FlightBookings = await _context.Bookings
                .Include(b => b.Flight)
                .Where(b => b.UserId == user.Id || b.UserEmail == user.Email)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync(),
            StayBookings = await _context.HotelBookings
                .Include(b => b.Hotel)
                .Where(b => b.UserId == user.Id || b.UserEmail == user.Email)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync(),
            PaymentMethods = await _context.UserCards
                .Where(c => c.UserId == user.Id)
                .ToListAsync()
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe, string? returnUrl = null)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user != null && await _userManager.IsLockedOutAsync(user))
        {
            // Mensagem genérica: não revela se a conta existe nem quando o bloqueio termina.
            ModelState.AddModelError(string.Empty, "Invalid login attempt. If this account exists, it may be temporarily locked after too many failed attempts. Please try again later.");
            return View();
        }

        if (user != null)
        {
            bool passwordValid = false;
            
            if (user.IsBCryptPassword)
            {
                if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    passwordValid = true;
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    await _userManager.ResetPasswordAsync(user, token, password);
                    user.IsBCryptPassword = false;
                    await _userManager.UpdateAsync(user);
                }
            }
            else
            {
                passwordValid = await _userManager.CheckPasswordAsync(user, password);
            }
            
            if (passwordValid)
            {
                await _userManager.ResetAccessFailedCountAsync(user);
                await _signInManager.SignInAsync(user, rememberMe);
                
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                
                return RedirectToAction("Index", "Home");
            }

            // Conta as tentativas falhas (bloqueia após 5 conforme Program.cs) apenas para contas existentes.
            await _userManager.AccessFailedAsync(user);
        }

        ModelState.AddModelError(string.Empty, "Invalid login attempt. If this account exists, it may be temporarily locked after too many failed attempts. Please try again later.");
        return View();
    }

    [HttpGet]
    public IActionResult Signup()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Signup(string email, string password, string confirmPassword, 
        string? firstName, string? lastName, string? phone)
    {
        if (password != confirmPassword)
        {
            ModelState.AddModelError(string.Empty, "Passwords do not match.");
            return View();
        }

        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            ModelState.AddModelError(string.Empty, "Email already registered.");
            return View();
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phone,
            CreatedAt = DateTime.UtcNow,
            IsBCryptPassword = false
        };

        var result = await _userManager.CreateAsync(user, password);
        
        if (result.Succeeded)
        {
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }
            await _userManager.AddToRoleAsync(user, "User");
            await _signInManager.SignInAsync(user, isPersistent: false);
            
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SwitchAccount()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(string email)
    {
        // Resposta sempre genérica: nunca revelar se o e-mail está cadastrado.
        if (!string.IsNullOrWhiteSpace(email))
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var baseUrl = _configuration["Email:PublicBaseUrl"];
                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    baseUrl = $"{Request.Scheme}://{Request.Host}";
                }

                var targetEmail = user.Email ?? email;
                var resetLink = $"{baseUrl.TrimEnd('/')}/Account/SetPassword?email={Uri.EscapeDataString(targetEmail)}&token={Uri.EscapeDataString(token)}";
                await _emailSender.SendPasswordResetAsync(targetEmail, resetLink);
            }
        }

        return RedirectToAction("ForgotPasswordConfirmation");
    }

    [HttpGet]
    public IActionResult ForgotPasswordConfirmation()
    {
        return View();
    }

    [HttpGet]
    public IActionResult SetPassword(string? email, string? token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
        {
            TempData["ErrorMessage"] = "Link inválido ou expirado.";
            return RedirectToAction("ForgotPassword");
        }

        ViewData["Email"] = email;
        ViewData["Token"] = token;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPassword(string email, string password, string confirmPassword, string? token)
    {
        ViewData["Email"] = email;
        ViewData["Token"] = token;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
        {
            ModelState.AddModelError(string.Empty, "Link inválido ou expirado.");
            return View();
        }

        if (password != confirmPassword)
        {
            ModelState.AddModelError(string.Empty, "Passwords do not match.");
            return View();
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Link inválido ou expirado.");
            return View();
        }

        // Apenas o token recebido no link é aceito; nunca gerar token no servidor aqui.
        var result = await _userManager.ResetPasswordAsync(user, token, password);

        if (result.Succeeded)
        {
            user.IsBCryptPassword = false;
            await _userManager.UpdateAsync(user);

            TempData["SuccessMessage"] = "Password successfully reset. You can now login.";
            return RedirectToAction("Login");
        }

        // Token inválido/expirado, usuário inexistente ou senha fora da política: erro genérico.
        ModelState.AddModelError(string.Empty, "Link inválido ou expirado.");
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
        {
            await _signInManager.SignOutAsync();
            await _userManager.DeleteAsync(user);
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile([FromBody] ProfileUpdateModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false, message = "User not found" });

        bool basicModified = false;
        if (model.FirstName != null && user.FirstName != model.FirstName) { user.FirstName = model.FirstName; basicModified = true; }
        if (model.LastName != null && user.LastName != model.LastName) { user.LastName = model.LastName; basicModified = true; }
        if (model.PhoneNumber != null && user.PhoneNumber != model.PhoneNumber) { user.PhoneNumber = model.PhoneNumber; basicModified = true; }
        if (model.Address != null && user.Address != model.Address) { user.Address = model.Address; basicModified = true; }

        if (basicModified)
        {
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            user = await _userManager.FindByIdAsync(user.Id);
            if (user == null) return Json(new { success = false, message = "User not found." });
        }

        if (!string.IsNullOrEmpty(model.Email) && model.Email != user.Email)
        {
            var emailExists = await _userManager.FindByEmailAsync(model.Email);
            if (emailExists != null) return Json(new { success = false, message = "Email already in use." });
            
            var emailResult = await _userManager.SetEmailAsync(user, model.Email);
            if (!emailResult.Succeeded) return Json(new { success = false, message = "Failed to update email." });

            await _userManager.SetUserNameAsync(user, model.Email);
         
            user = await _userManager.FindByIdAsync(user.Id);
            if (user == null) return Json(new { success = false, message = "User not found after update." });
        }

        if (!string.IsNullOrEmpty(model.NewPassword))
        {
            if (string.IsNullOrEmpty(model.CurrentPassword))
                return Json(new { success = false, message = "Current password is required to change password." });

            if (user == null) return Json(new { success = false, message = "User not found." });
            var passResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (!passResult.Succeeded)
                return Json(new { success = false, message = string.Join(", ", passResult.Errors.Select(e => e.Description)) });
        }

        return Json(new { success = true });
    }
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFlightBooking(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false, message = "User not found" });

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return Json(new { success = false, message = "Booking not found" });

        if (booking.UserId != user.Id && booking.UserEmail != user.Email)
            return Json(new { success = false, message = "Unauthorized" });

        var consumedDates = new List<DateTime>();
        if (booking.TravelDate.HasValue) consumedDates.Add(booking.TravelDate.Value.Date);
        if (booking.ReturnTravelDate.HasValue) consumedDates.Add(booking.ReturnTravelDate.Value.Date);

        var passengers = Math.Max(0, booking.PassengerCount);
        var pets = Math.Max(0, booking.PetCount);

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        foreach (var consumedDate in consumedDates)
        {
            await DecrementFlightDateCapacityAsync(_context, booking.FlightId, consumedDate, passengers, pets);
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Json(new { success = true });
    }

    private static async Task DecrementFlightDateCapacityAsync(
        ApplicationDbContext context,
        int flightId,
        DateTime travelDate,
        int passengers,
        int pets)
    {
        var date = travelDate.Date;
        var isMySql = string.Equals(context.Database.ProviderName, "Pomelo.EntityFrameworkCore.MySql", StringComparison.OrdinalIgnoreCase);

        if (isMySql)
        {
            await context.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE FlightDateCapacities
                SET ReservedPassengers = GREATEST(0, ReservedPassengers - {passengers}),
                    ReservedPets = GREATEST(0, ReservedPets - {pets})
                WHERE FlightId = {flightId} AND TravelDate = {date}");
        }
        else
        {
            // SQLite (testes automatizados) não possui GREATEST; MAX(a, b) escalar tem o mesmo piso em 0.
            await context.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE FlightDateCapacities
                SET ReservedPassengers = MAX(0, ReservedPassengers - {passengers}),
                    ReservedPets = MAX(0, ReservedPets - {pets})
                WHERE FlightId = {flightId} AND TravelDate = {date}");
        }
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteStayBooking(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false, message = "User not found" });

        var booking = await _context.HotelBookings.FindAsync(id);
        if (booking == null) return Json(new { success = false, message = "Booking not found" });

        if (booking.UserId != user.Id && booking.UserEmail != user.Email)
            return Json(new { success = false, message = "Unauthorized" });

        _context.HotelBookings.Remove(booking);
        await _context.SaveChangesAsync();

        return Json(new { success = true });
    }
}
// ProfileUpdateModel foi movido para Models/ViewModels/ProfileUpdateModel.cs
