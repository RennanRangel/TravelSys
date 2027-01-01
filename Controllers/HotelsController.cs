using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ProjetoHotelAviao.Data;
using ProjetoHotelAviao.Models;
using System.Security.Claims;

namespace ProjetoHotelAviao.Controllers;

public class HotelsController : Controller
{
    private readonly ApplicationDbContext _context;

    public HotelsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Listing");
        }
        
        var recentHotels = await _context.Hotels
            .AsNoTracking()
            .OrderByDescending(h => h.Id)
            .Take(4)
            .ToListAsync();
            
        return View("Findstays", recentHotels);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Listing(string? sortOrder, string? pageNumber, string? minPrice, string? maxPrice, string[]? stars, string[]? amenities, string? location, string? propertyType, string? checkIn, string? checkOut, string? guests = null)
    {
        var filters = HotelListingViewModel.FromQuery(
            sortOrder,
            pageNumber,
            minPrice,
            maxPrice,
            stars,
            amenities,
            location,
            propertyType,
            checkIn,
            checkOut,
            guests);

        ViewData["Filters"] = filters;
        ViewData["CurrentSort"] = filters.SortOrder;
        ViewData["MinPrice"] = filters.MinPrice;
        ViewData["MaxPrice"] = filters.MaxPrice;
        ViewData["SelectedStars"] = filters.Stars.ToArray();
        ViewData["SelectedAmenities"] = filters.Amenities.ToArray();
        ViewData["CurrentLocation"] = filters.Location;
        ViewData["CurrentType"] = filters.PropertyType;
        ViewData["CheckIn"] = filters.CheckIn;
        ViewData["CheckOut"] = filters.CheckOut;
        ViewData["Guests"] = filters.Guests;

        var query = _context.Hotels.AsNoTracking();

        if (filters.Location != null)
        {
            var locationTerm = filters.Location.ToLowerInvariant();
            query = query.Where(h => h.Location.ToLower().Contains(locationTerm) || h.Name.ToLower().Contains(locationTerm));
        }

        if (filters.PropertyType != null)
        {
            query = query.Where(h => h.Type == filters.PropertyType);
        }

        if (filters.MinPrice.HasValue)
        {
            query = query.Where(h => h.Price >= filters.MinPrice.Value);
        }

        if (filters.MaxPrice.HasValue)
        {
            query = query.Where(h => h.Price <= filters.MaxPrice.Value);
        }

        if (filters.Stars.Count > 0)
        {
            var selectedStars = filters.Stars.ToArray();
            query = query.Where(h => h.Stars.HasValue && selectedStars.Contains(h.Stars.Value));
        }

        foreach (var amenity in filters.Amenities)
        {
            switch (amenity)
            {
                case "wifi":
                    query = query.Where(h => h.Amenities != null &&
                        (h.Amenities.ToLower().Contains("wifi") ||
                         h.Amenities.ToLower().Contains("wi-fi") ||
                         h.Amenities.ToLower().Contains("internet")));
                    break;
                case "estacionamento":
                    query = query.Where(h => h.Amenities != null &&
                        (h.Amenities.ToLower().Contains("estacionamento") ||
                         h.Amenities.ToLower().Contains("parking")));
                    break;
                case "ar-condicionado":
                    query = query.Where(h => h.Amenities != null &&
                        (h.Amenities.ToLower().Contains("ar-condicionado") ||
                         h.Amenities.ToLower().Contains("ar condicionado") ||
                         h.Amenities.ToLower().Contains("air-conditioned")));
                    break;
                case "piscina":
                    query = query.Where(h => h.Amenities != null &&
                        (h.Amenities.ToLower().Contains("piscina") ||
                         h.Amenities.ToLower().Contains("pool")));
                    break;
                case "academia":
                    query = query.Where(h => h.Amenities != null &&
                        (h.Amenities.ToLower().Contains("academia") ||
                         h.Amenities.ToLower().Contains("fitness") ||
                         h.Amenities.ToLower().Contains("gym")));
                    break;
                case "cafe-da-manha":
                    query = query.Where(h => h.Amenities != null &&
                        (h.Amenities.ToLower().Contains("café da manhã") ||
                         h.Amenities.ToLower().Contains("cafe da manha") ||
                         h.Amenities.ToLower().Contains("breakfast")));
                    break;
            }
        }

        ViewData["HotelCount"] = await _context.Hotels.CountAsync(h => h.Type == "Hotel");
        ViewData["MotelCount"] = await _context.Hotels.CountAsync(h => h.Type == "Motel");
        ViewData["ResortCount"] = await _context.Hotels.CountAsync(h => h.Type == "Resort");

        ViewData["AvailableLocations"] = await _context.Hotels
            .Select(h => h.Location)
            .Distinct()
            .OrderBy(l => l)
            .ToListAsync();

        var matchingHotels = await query.ToListAsync();
        ViewData["RecommendedHotels"] = matchingHotels
            .OrderByDescending(h => h.Rating)
            .ThenByDescending(h => h.Reviews)
            .Take(12)
            .ToList();
        ViewData["AffordableHotels"] = matchingHotels
            .OrderBy(h => h.Price)
            .Take(12)
            .ToList();

        query = sortOrder switch
        {
            "price_desc" => query.OrderByDescending(h => h.Price),
            "rating_desc" => query.OrderByDescending(h => h.Rating),
            _ => query.OrderBy(h => h.Price),
        };

        const int pageSize = 24;
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var pageIndex = totalPages == 0 ? 1 : Math.Min(filters.RequestedPageNumber, totalPages);
        var pageHotels = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        var paginatedHotels = new PaginatedList<Hotel>(pageHotels, totalCount, pageIndex, pageSize);

        return View("Listing", paginatedHotels);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, DateTime? checkIn, DateTime? checkOut, int guests = 1)
    {
        var hotel = await _context.Hotels.FindAsync(id);
        if (hotel == null) return NotFound();
        ViewData["CheckIn"] = checkIn?.ToString("yyyy-MM-dd");
        ViewData["CheckOut"] = checkOut?.ToString("yyyy-MM-dd");
        ViewData["Guests"] = Math.Max(1, guests);
        return View(hotel);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Booking(int id, string? roomType, DateTime? checkIn, DateTime? checkOut, int guests = 1)
    {
        var hotel = await _context.Hotels.FindAsync(id);
        if (hotel == null) return NotFound();
        if (!HotelDatesAreValid(checkIn, checkOut, out var dateError))
        {
            TempData["Error"] = dateError;
            return RedirectToAction(nameof(Payment), new { id, roomType, guests });
        }
        ViewBag.RoomType = roomType;
        ViewData["CheckIn"] = checkIn?.ToString("yyyy-MM-dd");
        ViewData["CheckOut"] = checkOut?.ToString("yyyy-MM-dd");
        ViewData["Guests"] = Math.Max(1, guests);
        return View("hotel-booking", hotel);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Payment(int id, string? roomType, DateTime? checkIn, DateTime? checkOut, int guests = 1)
    {
        var hotel = await _context.Hotels.FindAsync(id);
        if (hotel == null) return NotFound();

        if (!HotelDatesAreValid(checkIn, checkOut, out var dateError))
        {
            TempData["Error"] = dateError;
            // Mantém o usuário na tela de pagamento (que exibe TempData["Error"]) sem repassar datas inválidas.
            return RedirectToAction(nameof(Payment), new { id, roomType, guests });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        ViewBag.UserCards = await _context.UserCards
            .Where(c => c.UserId == userId)
            .ToListAsync();

        ViewBag.RoomType = roomType;
        ViewData["CheckIn"] = checkIn?.ToString("yyyy-MM-dd");
        ViewData["CheckOut"] = checkOut?.ToString("yyyy-MM-dd");
        ViewData["Guests"] = Math.Max(1, guests);
        ViewData["Nights"] = checkIn.HasValue && checkOut.HasValue
            ? (checkOut.Value.Date - checkIn.Value.Date).Days
            : 1;
        return View("hotel-payment", hotel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompletePayment(int hotelId, string paymentType, int nights = 1, string? roomType = null, DateTime? checkIn = null, DateTime? checkOut = null, int guests = 1, int? selectedCardId = null)
    {
        var hotel = await _context.Hotels.FindAsync(hotelId);
        if (hotel == null) return NotFound();

        if (!HotelDatesAreValid(checkIn, checkOut, out var dateError))
        {
            TempData["Error"] = dateError;
            return RedirectToAction(nameof(Payment), new { id = hotelId, roomType, guests });
        }
        if (checkIn.HasValue && checkOut.HasValue)
        {
            nights = (checkOut.Value.Date - checkIn.Value.Date).Days;
        }
        nights = Math.Max(1, nights);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var hasSavedCard = await _context.UserCards.AnyAsync(c => c.UserId == userId);
        if (!hasSavedCard)
        {
            TempData["Error"] = "Adicione um cartão para concluir a reserva.";
            return RedirectToAction("Payment", new { id = hotelId, roomType, checkIn = checkIn?.ToString("yyyy-MM-dd"), checkOut = checkOut?.ToString("yyyy-MM-dd"), guests });
        }

        if (!selectedCardId.HasValue || !await _context.UserCards.AnyAsync(c => c.Id == selectedCardId.Value && c.UserId == userId))
        {
            TempData["Error"] = "Selecione um cartão salvo para concluir a reserva.";
            return RedirectToAction("Payment", new { id = hotelId, roomType, checkIn = checkIn?.ToString("yyyy-MM-dd"), checkOut = checkOut?.ToString("yyyy-MM-dd"), guests });
        }

        var baseFare = hotel.Price * nights;
        var total = baseFare + (baseFare * 0.1m) + 15m;
        var bookingCheckIn = checkIn?.Date ?? DateTime.Now.AddDays(7).Date;

        var booking = new HotelBooking
        {
            UserId = userId ?? "anonymous",
            UserEmail = User.FindFirstValue(ClaimTypes.Email) ?? "anonymous@email.com",
            UserName = User.Identity?.Name,
            HotelId = hotelId,
            BookingDate = DateTime.Now,
            CheckIn = bookingCheckIn,
            CheckOut = checkOut?.Date ?? bookingCheckIn.AddDays(nights),
            Nights = nights,
            RoomType = roomType ?? "Standard Room",
            PaymentType = paymentType ?? "full",
            TotalPrice = total,
            Status = "Confirmed",
            ReservationNumber = $"RES{DateTime.Now:yyyyMMdd}{hotelId:D4}{new Random().Next(1000, 9999)}"
        };

        _context.HotelBookings.Add(booking);
        await _context.SaveChangesAsync();

        TempData["TicketId"] = booking.Id;
        return RedirectToAction("Ticket");
    }

    private static bool HotelDatesAreValid(DateTime? checkIn, DateTime? checkOut, out string? error)
    {
        error = null;
        if (checkIn.HasValue && checkIn.Value.Date < DateTime.Today)
        {
            error = "A data de entrada não pode ser anterior a hoje.";
            return false;
        }
        if (checkIn.HasValue && checkOut.HasValue && checkOut.Value.Date <= checkIn.Value.Date)
        {
            error = "A data de saída precisa ser posterior à data de entrada.";
            return false;
        }
        return true;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Ticket(int? id)
    {
        int ticketId = id ?? (TempData["TicketId"] as int? ?? 0);
        
        // Segurança: garantir que o ticket pertence ao usuário logado
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userEmail = User.FindFirstValue(ClaimTypes.Email);

        if (ticketId > 0)
        {
            var booking = await _context.HotelBookings
                .Include(b => b.Hotel)
                .FirstOrDefaultAsync(b => b.Id == ticketId &&
                    (b.UserId == userId || b.UserEmail == userEmail));

            if (booking != null)
                return View("hotel-ticket-booking", booking);
        }

        // Se não encontrou reserva do usuário, redireciona para conta
        TempData["ErrorMessage"] = "Reserva não encontrada ou sem permissão de acesso.";
        return RedirectToAction("Index", "Account", new { tab = "bookings" });
    }

    [HttpGet]
    public IActionResult Create() => View();

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Type,Location,Overview,MapUrl,MainImage,GalleryImages,Stars,Price,Rating,Reviews,Amenities,Region,BookingMode,CheckIn,CheckOut,ReceptionMode,ZipCode,Country")] Hotel hotel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(hotel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Listing));
        }
        return View(hotel);
    }
}
