using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ProjetoHotelAviao.Data;
using ProjetoHotelAviao.Models;
using System.Data;
using System.Security.Claims;

namespace ProjetoHotelAviao.Controllers;

public class FlightsController : Controller
{
    private readonly ApplicationDbContext _context;

    public FlightsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Listing");
        }
        return View("Findflight");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Listing(string sortOrder, int? pageNumber, int? minPrice, int? maxPrice, int? minTime, int? maxTime, int[] rating, string[] airlines, string[] tripType, string? route, DateTime? departureDate, DateTime? returnDate, int? flexibleDays, int adults = 1, int children = 0, int infants = 0, int pets = 0)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["MinPrice"] = minPrice;
        ViewData["MaxPrice"] = maxPrice;
        ViewData["MinTime"] = minTime;
        ViewData["MaxTime"] = maxTime;
        ViewData["SelectedRatings"] = rating;
        ViewData["SelectedAirlines"] = airlines;
        var selectedTripTypes = tripType?.Where(value => !string.IsNullOrWhiteSpace(value)).ToArray() ?? Array.Empty<string>();
        ViewData["SelectedTripTypes"] = selectedTripTypes;
        ViewData["SearchRoute"] = route;
        ViewData["SelectedDepartureDate"] = departureDate;
        ViewData["SelectedReturnDate"] = returnDate;
        ViewData["SelectedFlexibleDays"] = flexibleDays ?? 0;
        var passengerAdults = Math.Clamp(adults, 1, 9);
        var passengerChildren = Math.Clamp(children, 0, 9);
        var passengerInfants = Math.Clamp(infants, 0, 9);
        var passengerPets = Math.Clamp(pets, 0, 9);
        ViewData["PassengerAdults"] = passengerAdults;
        ViewData["PassengerChildren"] = passengerChildren;
        ViewData["PassengerInfants"] = passengerInfants;
        ViewData["PassengerPets"] = passengerPets;
        var requestedPassengerCount = passengerAdults + passengerChildren + passengerInfants;
        var requestedPetCount = passengerPets;
        
        var query = _context.Flights.AsNoTracking();

        ViewData["AvailableFlightRoutes"] = await _context.Flights
            .AsNoTracking()
            .Where(f => !string.IsNullOrEmpty(f.From) && !string.IsNullOrEmpty(f.To))
            .GroupBy(f => new { f.From, f.To })
            .Select(group => new ProjetoHotelAviao.Models.ViewModels.FlightRouteSuggestionViewModel
            {
                Origin = group.Key.From,
                Destination = group.Key.To,
                FlightCount = group.Count()
            })
            .OrderByDescending(routeSuggestion => routeSuggestion.FlightCount)
            .ThenBy(routeSuggestion => routeSuggestion.Origin)
            .ThenBy(routeSuggestion => routeSuggestion.Destination)
            .ToListAsync();

        if (!string.IsNullOrEmpty(route))
        {
            var routeParts = route.Split('→', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (routeParts.Length == 2)
            {
                var origin = routeParts[0].ToLower();
                var destination = routeParts[1].ToLower();
                query = query.Where(f => f.From.ToLower().Contains(origin) && f.To.ToLower().Contains(destination));
            }
            else
            {
                var searchTerm = route.Trim().ToLower();
                query = query.Where(f => f.From.ToLower().Contains(searchTerm) || f.To.ToLower().Contains(searchTerm) || f.Airline.ToLower().Contains(searchTerm));
            }
        }

        if (minPrice.HasValue) query = query.Where(f => f.Price >= (decimal)minPrice.Value);
        if (maxPrice.HasValue) query = query.Where(f => f.Price <= (decimal)maxPrice.Value);

        if (rating != null && rating.Length > 0)
        {
            var minRate = rating.Min();
            query = query.Where(f => f.Rating >= minRate);
        }

        if (airlines != null && airlines.Length > 0) query = query.Where(f => airlines.Contains(f.Airline));

        if (departureDate.HasValue && returnDate.HasValue && returnDate.Value.Date < departureDate.Value.Date)
        {
            returnDate = null;
            ViewData["SelectedReturnDate"] = null;
        }

        if (returnDate.HasValue)
        {
            query = query.Where(f => f.TripType == "Round trip");
        }

        if (departureDate.HasValue)
        {
            var selectedDepartureDate = departureDate.Value.Date;
            var selectedWeekday = (int)selectedDepartureDate.DayOfWeek;
            query = query.Where(f => !f.ScheduleStartDate.HasValue ||
                (f.ScheduleStartDate.Value.Date <= selectedDepartureDate &&
                 (f.Frequency == "daily" ||
                  (f.Frequency == "weekly" && f.OperatingDayOfWeek == selectedWeekday) ||
                  ((f.Frequency == "custom" || string.IsNullOrEmpty(f.Frequency)) && f.ScheduleStartDate.Value.Date == selectedDepartureDate))));
        }

        if (returnDate.HasValue)
        {
            var selectedReturnDate = returnDate.Value.Date;
            var returnWeekday = (int)selectedReturnDate.DayOfWeek;
            query = query.Where(f => !f.ScheduleStartDate.HasValue ||
                (f.ScheduleStartDate.Value.Date <= selectedReturnDate &&
                 (f.Frequency == "daily" ||
                  (f.Frequency == "weekly" && f.OperatingDayOfWeek == returnWeekday) ||
                  ((f.Frequency == "custom" || string.IsNullOrEmpty(f.Frequency)) && f.ScheduleStartDate.Value.Date == selectedReturnDate))));
        }

        // Keep legacy flights visible while their seat capacity is not registered yet.
        query = query.Where(f => f.SeatCapacity <= 0 || f.SeatCapacity >= requestedPassengerCount);
        if (departureDate.HasValue)
        {
            var seatDate = departureDate.Value.Date;
            query = query.Where(f => f.SeatCapacity <= 0 || f.SeatCapacity -
                (_context.Bookings.Where(booking => booking.FlightId == f.Id && booking.Status != "Cancelled" &&
                        (booking.TravelDate == seatDate || booking.ReturnTravelDate == seatDate))
                    .Sum(booking => (int?)booking.PassengerCount) ?? 0) >= requestedPassengerCount);
        }

        if (requestedPetCount > 0)
        {
            query = query.Where(f => f.PetCapacity >= requestedPetCount);
            if (departureDate.HasValue)
            {
                var petDepartureDate = departureDate.Value.Date;
                query = query.Where(f => f.PetCapacity -
                    (_context.Bookings.Where(booking => booking.FlightId == f.Id && booking.Status != "Cancelled" &&
                            (booking.TravelDate == petDepartureDate || booking.ReturnTravelDate == petDepartureDate))
                        .Sum(booking => (int?)booking.PetCount) ?? 0) >= requestedPetCount);
            }
            if (returnDate.HasValue)
            {
                var petReturnDate = returnDate.Value.Date;
                query = query.Where(f => f.PetCapacity -
                    (_context.Bookings.Where(booking => booking.FlightId == f.Id && booking.Status != "Cancelled" &&
                            (booking.TravelDate == petReturnDate || booking.ReturnTravelDate == petReturnDate))
                        .Sum(booking => (int?)booking.PetCount) ?? 0) >= requestedPetCount);
            }
        }

        if (returnDate.HasValue)
        {
            var returnSeatDate = returnDate.Value.Date;
            query = query.Where(f => f.SeatCapacity <= 0 || f.SeatCapacity -
                (_context.Bookings.Where(booking => booking.FlightId == f.Id && booking.Status != "Cancelled" &&
                        (booking.TravelDate == returnSeatDate || booking.ReturnTravelDate == returnSeatDate))
                    .Sum(booking => (int?)booking.PassengerCount) ?? 0) >= requestedPassengerCount);
        }

        var availableTripTypeRows = await query
            .Where(f => !string.IsNullOrEmpty(f.TripType))
            .GroupBy(f => f.TripType!)
            .Select(group => new { TripType = group.Key, FlightCount = group.Count() })
            .ToListAsync();
        ViewData["AvailableFlightTripTypes"] = availableTripTypeRows
            .ToDictionary(item => item.TripType, item => item.FlightCount);

        if (selectedTripTypes.Length > 0)
        {
            query = query.Where(f => selectedTripTypes.Contains(f.TripType));
        }

        var allResults = await query.ToListAsync();
        ViewData["RecommendedFlights"] = allResults
            .OrderByDescending(f => f.Rating)
            .ThenBy(f => f.Price)
            .Take(12)
            .ToList();
        ViewData["EconomicalFlights"] = allResults
            .OrderBy(f => f.Price)
            .ThenByDescending(f => f.Rating)
            .Take(12)
            .ToList();
        ViewData["RoundTripFlights"] = allResults
            .Where(f => f.TripType == "Round trip")
            .OrderByDescending(f => f.Rating)
            .ThenBy(f => f.Price)
            .Take(12)
            .ToList();

        if (allResults.Any())
        {
            ViewData["CheapestPrice"] = allResults.Min(f => f.Price);
            ViewData["BestPrice"] = allResults.Max(f => f.Rating);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        ViewData["RecentFlightBookings"] = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Flight)
            .Where(b => b.UserId == userId && b.Flight != null)
            .OrderByDescending(b => b.BookingDate)
            .Take(2)
            .ToListAsync();

        query = sortOrder switch
        {
            "cheapest" => query.OrderBy(f => f.Price),
            "best" => query.OrderByDescending(f => f.Rating),
            _ => query.OrderBy(f => f.Price),
        };

        int pageSize = 12;
        var paginated = await PaginatedList<Flight>.CreateAsync(query, pageNumber ?? 1, pageSize);
        return View("Listing", paginated);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, int adults = 1, int children = 0, int infants = 0, int pets = 0, DateTime? departureDate = null, DateTime? returnDate = null)
    {
        var flight = await _context.Flights.FindAsync(id);
        if (flight == null) return NotFound();
        SetFlightSearchContext(adults, children, infants, pets, departureDate, returnDate);
        ViewData["SearchRoute"] = $"{flight.From} → {flight.To}";
        ViewData["SelectedTripTypes"] = new[] { flight.TripType ?? string.Empty };
        ViewData["SelectedFlexibleDays"] = 0;
        ViewData["AvailableFlightRoutes"] = await _context.Flights
            .AsNoTracking()
            .Where(item => !string.IsNullOrEmpty(item.From) && !string.IsNullOrEmpty(item.To))
            .GroupBy(item => new { item.From, item.To })
            .Select(group => new ProjetoHotelAviao.Models.ViewModels.FlightRouteSuggestionViewModel
            {
                Origin = group.Key.From,
                Destination = group.Key.To,
                FlightCount = group.Count()
            })
            .OrderByDescending(item => item.FlightCount)
            .ThenBy(item => item.Origin)
            .ThenBy(item => item.Destination)
            .ToListAsync();
        ViewData["AvailableFlightTripTypes"] = await _context.Flights
            .AsNoTracking()
            .Where(item => !string.IsNullOrEmpty(item.TripType))
            .GroupBy(item => item.TripType!)
            .Select(group => new { TripType = group.Key, FlightCount = group.Count() })
            .ToDictionaryAsync(item => item.TripType, item => item.FlightCount);
        return View(flight);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Booking(int id, string? flightClass, int adults = 1, int children = 0, int infants = 0, int pets = 0, DateTime? departureDate = null, DateTime? returnDate = null)
    {
        if (!departureDate.HasValue)
        {
            TempData["Error"] = "Escolha a data de ida na busca antes de continuar com a reserva.";
            return RedirectToAction(nameof(Listing), new { adults, children, infants, pets });
        }
        if (!FlightDatesAreValid(departureDate, returnDate, out var dateError))
        {
            TempData["Error"] = dateError;
            return RedirectToAction(nameof(Listing), new { adults, children, infants, pets });
        }
        var flight = await _context.Flights.FindAsync(id);
        if (flight == null) return NotFound();
        ViewBag.FlightClass = flightClass;
        ViewBag.FlightFare = GetFlightFare(flight, flightClass);
        SetFlightSearchContext(adults, children, infants, pets, departureDate, returnDate);
        return View("flight-booking", flight);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Payment(int? id, bool volta = false, string? flightClass = null, int adults = 1, int children = 0, int infants = 0, int pets = 0, DateTime? departureDate = null, DateTime? returnDate = null)
    {
        string? formId = HttpContext.Request.HasFormContentType ? HttpContext.Request.Form["id"].ToString() : null;
        int flightId = id ?? (int.TryParse(formId, out int parsedId) ? parsedId : 0);
        if (flightId == 0) return NotFound();

        var flight = await _context.Flights.FindAsync(flightId);
        if (flight == null) return NotFound();
        if (!departureDate.HasValue)
        {
            TempData["Error"] = "Selecione a data de ida antes de concluir a reserva.";
            return RedirectToAction(nameof(Listing), new { adults, children, infants, pets });
        }
        if (!FlightDatesAreValid(departureDate, returnDate, out var dateError))
        {
            TempData["Error"] = dateError;
            return RedirectToAction(nameof(Listing), new { adults, children, infants, pets });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        ViewBag.UserCards = await _context.UserCards.Where(c => c.UserId == userId).ToListAsync();

        ViewBag.Volta = volta;
        ViewBag.FlightClass = flightClass;
        ViewBag.FlightFare = GetFlightFare(flight, flightClass);
        SetFlightSearchContext(adults, children, infants, pets, departureDate, returnDate);
        return View("flight-payment", flight);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompletePayment(int flightId, string paymentType, bool volta = false, string? flightClass = null, int adults = 1, int children = 0, int infants = 0, int pets = 0, DateTime? departureDate = null, DateTime? returnDate = null)
    {
        var flight = await _context.Flights.FindAsync(flightId);
        if (flight == null) return NotFound();
        if (!departureDate.HasValue)
        {
            TempData["Error"] = "Selecione a data de ida antes de concluir a reserva.";
            return RedirectToAction(nameof(Listing), new { adults, children, infants, pets });
        }
        var departureDay = departureDate.Value.Date;
        if (!FlightDatesAreValid(departureDate, returnDate, out var dateError))
        {
            TempData["Error"] = dateError;
            return RedirectToAction(nameof(Listing), new { adults, children, infants, pets });
        }

        adults = Math.Clamp(adults, 1, 9);
        children = Math.Clamp(children, 0, 9);
        infants = Math.Clamp(infants, 0, 9);
        pets = Math.Clamp(pets, 0, 9);
        var passengerCount = adults + children + infants;
        var scheduleIsValid = FlightOperatesOn(flight, departureDay);
        var returnIsValid = !returnDate.HasValue ||
            (volta && returnDate.Value.Date >= departureDay && flight.TripType == "Round trip" &&
             FlightOperatesOn(flight, returnDate.Value.Date));
        if (!scheduleIsValid || !returnIsValid)
        {
            TempData["Error"] = "A disponibilidade deste voo mudou. Escolha outro voo ou ajuste a quantidade de viajantes.";
            return RedirectToAction(nameof(Listing));
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!await _context.UserCards.AnyAsync(c => c.UserId == userId))
        {
            TempData["Error"] = "You must add a credit card to complete the purchase.";
            return RedirectToAction("Payment", new { id = flightId, volta, flightClass, adults, children, infants, pets, departureDate, returnDate });
        }

        var multiplier = volta ? 2 : 1;
        var selectedFare = GetFlightFare(flight, flightClass);
        var total = ((selectedFare * multiplier) + (selectedFare * 0.1m * multiplier) + (25m * multiplier)) * passengerCount;

        var booking = new Booking
        {
            UserId = userId ?? "anonymous",
            UserEmail = User.FindFirstValue(ClaimTypes.Email) ?? "anonymous@email.com",
            UserName = User.Identity?.Name,
            FlightId = flightId,
            BookingDate = DateTime.Now,
            PaymentType = paymentType ?? "full",
            TotalPrice = total,
            Status = "Confirmed",
            FlightClass = flightClass,
            PassengerCount = passengerCount,
            PetCount = pets,
            TravelDate = departureDate?.Date,
            ReturnTravelDate = returnDate?.Date,
            TicketNumber = $"TKT{DateTime.Now:yyyyMMdd}{flightId:D4}{new Random().Next(1000, 9999)}",
            Gate = $"A{(flightId % 20) + 1}",
            Seat = $"{(flightId % 30) + 1}A",
            IsRoundTrip = volta
        };

        // Livro de capacidade por (voo, data): cada data consumida é reservada por UPDATE condicional atômico
        // dentro da mesma transação da reserva. Se qualquer data falhar, o rollback desfaz as anteriores.
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        var consumedDates = new List<DateTime> { departureDay };
        if (returnDate.HasValue)
        {
            consumedDates.Add(returnDate.Value.Date);
        }

        foreach (var consumedDate in consumedDates)
        {
            var reserved = await TryReserveFlightDateCapacityAsync(
                _context, flightId, consumedDate, passengerCount, pets, flight.SeatCapacity, flight.PetCapacity);
            if (!reserved)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "A disponibilidade deste voo mudou. Escolha outro voo ou ajuste a quantidade de viajantes.";
                return RedirectToAction(nameof(Listing));
            }
        }

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["TicketId"] = booking.Id;
        return RedirectToAction("Ticket");
    }

    private static async Task<bool> TryReserveFlightDateCapacityAsync(
        ApplicationDbContext context,
        int flightId,
        DateTime travelDate,
        int passengers,
        int pets,
        int seatCapacity,
        int petCapacity)
    {
        var date = travelDate.Date;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var affected = await context.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE FlightDateCapacities
                SET ReservedPassengers = ReservedPassengers + {passengers},
                    ReservedPets = ReservedPets + {pets}
                WHERE FlightId = {flightId} AND TravelDate = {date}
                  AND ({seatCapacity} <= 0 OR ReservedPassengers + {passengers} <= {seatCapacity})
                  AND ReservedPets + {pets} <= {petCapacity}");

            if (affected > 0) return true;

            var rowExists = await context.FlightDateCapacities
                .AsNoTracking()
                .AnyAsync(c => c.FlightId == flightId && c.TravelDate == date);
            if (rowExists) return false;

            // A linha ainda não existe: a primeira reserva só pode ser criada se couber integralmente.
            if ((seatCapacity > 0 && passengers > seatCapacity) || pets > petCapacity)
            {
                return false;
            }

            context.FlightDateCapacities.Add(new FlightDateCapacity
            {
                FlightId = flightId,
                TravelDate = date,
                ReservedPassengers = passengers,
                ReservedPets = pets
            });

            try
            {
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                // Outra requisição criou a linha entre o UPDATE e o INSERT: desfaz o INSERT local e repete o UPDATE.
                var added = context.ChangeTracker.Entries<FlightDateCapacity>()
                    .LastOrDefault(e => e.State == EntityState.Added);
                if (added != null) added.State = EntityState.Detached;
            }
        }

        return false;
    }

    private static bool FlightDatesAreValid(DateTime? departureDate, DateTime? returnDate, out string? error)
    {
        error = null;
        if (!departureDate.HasValue) return true;
        if (departureDate.Value.Date < DateTime.Today)
        {
            error = "A data de ida não pode ser anterior a hoje.";
            return false;
        }
        if (returnDate.HasValue && returnDate.Value.Date < departureDate.Value.Date)
        {
            error = "A data de volta não pode ser anterior à data de ida.";
            return false;
        }
        return true;
    }

    private void SetFlightSearchContext(int adults, int children, int infants, int pets, DateTime? departureDate, DateTime? returnDate)
    {
        ViewData["PassengerAdults"] = Math.Clamp(adults, 1, 9);
        ViewData["PassengerChildren"] = Math.Clamp(children, 0, 9);
        ViewData["PassengerInfants"] = Math.Clamp(infants, 0, 9);
        ViewData["PassengerPets"] = Math.Clamp(pets, 0, 9);
        ViewData["SelectedDepartureDate"] = departureDate;
        ViewData["SelectedReturnDate"] = returnDate;
    }

    private static decimal GetFlightFare(Flight flight, string? flightClass)
    {
        return flightClass switch
        {
            "Economica" when flight.EconomyPrice.HasValue => flight.EconomyPrice.Value,
            "Executiva" when flight.BusinessPrice.HasValue => flight.BusinessPrice.Value,
            "Primeira Classe" when flight.FirstClassPrice.HasValue => flight.FirstClassPrice.Value,
            _ => flight.Price
        };
    }

    private static bool FlightOperatesOn(Flight flight, DateTime date)
    {
        if (!flight.ScheduleStartDate.HasValue) return true;
        if (date.Date < flight.ScheduleStartDate.Value.Date) return false;
        return flight.Frequency switch
        {
            "daily" => true,
            "weekly" => flight.OperatingDayOfWeek == (int)date.DayOfWeek,
            "custom" => date.Date == flight.ScheduleStartDate.Value.Date,
            _ => date.Date == flight.ScheduleStartDate.Value.Date
        };
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Ticket(int? id)
    {
        int ticketId = id ?? (TempData["TicketId"] as int? ?? 0);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userEmail = User.FindFirstValue(ClaimTypes.Email);

        if (ticketId > 0)
        {
            var booking = await _context.Bookings
                .Include(b => b.Flight)
                .FirstOrDefaultAsync(b => b.Id == ticketId &&
                    ((userId != null && b.UserId == userId) ||
                     (userEmail != null && b.UserEmail == userEmail)));

            if (booking != null)
                return View("flight-ticket-booking", booking);
        }

        TempData["ErrorMessage"] = "Reserva não encontrada ou sem permissão de acesso.";
        return RedirectToAction("Index", "Account", new { tab = "bookings" });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Airline,Logo,From,To,Departure,Arrival,Duration,Stops,Price,Rating,Reviews,MainImage,Policies,Amenities")] Flight flight)
    {
        if (ModelState.IsValid)
        {
            _context.Add(flight);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Listing));
        }
        return View(flight);
    }
}
