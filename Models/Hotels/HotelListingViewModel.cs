using System.Globalization;

namespace ProjetoHotelAviao.Models;

public class HotelListingViewModel
{
    public static readonly IReadOnlyList<KeyValuePair<string, string>> AmenityOptions = new[]
    {
        new KeyValuePair<string, string>("wifi", "Wi-Fi"),
        new KeyValuePair<string, string>("estacionamento", "Estacionamento"),
        new KeyValuePair<string, string>("ar-condicionado", "Ar-condicionado"),
        new KeyValuePair<string, string>("piscina", "Piscina"),
        new KeyValuePair<string, string>("academia", "Academia"),
        new KeyValuePair<string, string>("cafe-da-manha", "Café da manhã")
    };

    private static readonly HashSet<string> KnownAmenities = AmenityOptions
        .Select(option => option.Key)
        .ToHashSet(StringComparer.Ordinal);

    public string? SortOrder { get; private init; }
    public string? Location { get; private init; }
    public string? PropertyType { get; private init; }
    public string? CheckIn { get; private init; }
    public string? CheckOut { get; private init; }
    public int Guests { get; private init; } = 1;
    public bool HasGuestsParameter { get; private init; }
    public decimal? MinPrice { get; private init; }
    public decimal? MaxPrice { get; private init; }
    public int RequestedPageNumber { get; private init; } = 1;
    public IReadOnlyList<int> Stars { get; private init; } = Array.Empty<int>();
    public IReadOnlyList<string> Amenities { get; private init; } = Array.Empty<string>();

    public bool HasActiveFilters =>
        Location != null ||
        PropertyType != null ||
        MinPrice.HasValue ||
        MaxPrice.HasValue ||
        Stars.Count > 0 ||
        Amenities.Count > 0;

    public decimal MinPriceValue => MinPrice ?? 50m;
    public decimal MaxPriceValue => MaxPrice ?? 1200m;
    public decimal SliderMin => Math.Min(50m, Math.Min(MinPrice ?? 50m, MaxPrice ?? 50m));
    public decimal SliderMax => Math.Max(1200m, Math.Max(MinPrice ?? 1200m, MaxPrice ?? 1200m));
    public string MinPriceValueText => MinPriceValue.ToString("0.##", CultureInfo.InvariantCulture);
    public string MaxPriceValueText => MaxPriceValue.ToString("0.##", CultureInfo.InvariantCulture);
    public string SliderMinText => SliderMin.ToString("0.##", CultureInfo.InvariantCulture);
    public string SliderMaxText => SliderMax.ToString("0.##", CultureInfo.InvariantCulture);

    public string ClearFiltersUrl
    {
        get
        {
            var parts = new List<string>();
            AddParameter(parts, "sortOrder", SortOrder);
            return BuildUrl(parts);
        }
    }

    public static HotelListingViewModel FromQuery(
        string? sortOrder = null,
        string? pageNumber = null,
        string? minPrice = null,
        string? maxPrice = null,
        string[]? stars = null,
        string[]? amenities = null,
        string? location = null,
        string? propertyType = null,
        string? checkIn = null,
        string? checkOut = null,
        string? guests = null)
    {
        var parsedStars = new List<int>();
        if (stars != null)
        {
            foreach (var rawStar in stars)
            {
                if (int.TryParse(rawStar?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var star) &&
                    star is >= 1 and <= 5 &&
                    !parsedStars.Contains(star))
                {
                    parsedStars.Add(star);
                }
            }
        }
        parsedStars.Sort();

        var requestedAmenities = new HashSet<string>(StringComparer.Ordinal);
        if (amenities != null)
        {
            foreach (var rawAmenity in amenities)
            {
                var key = rawAmenity?.Trim().ToLowerInvariant();
                if (!string.IsNullOrEmpty(key) && KnownAmenities.Contains(key))
                {
                    requestedAmenities.Add(key);
                }
            }
        }

        var parsedAmenities = AmenityOptions
            .Select(option => option.Key)
            .Where(requestedAmenities.Contains)
            .ToArray();

        decimal? parsedMinPrice = TryParseDecimal(minPrice);
        decimal? parsedMaxPrice = TryParseDecimal(maxPrice);
        if (parsedMinPrice.HasValue && parsedMaxPrice.HasValue && parsedMinPrice.Value > parsedMaxPrice.Value)
        {
            (parsedMinPrice, parsedMaxPrice) = (parsedMaxPrice, parsedMinPrice);
        }

        var parsedGuests = 1;
        var hasValidGuests = !string.IsNullOrWhiteSpace(guests) &&
            int.TryParse(guests.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedGuests);
        if (hasValidGuests)
        {
            parsedGuests = Math.Max(1, parsedGuests);
        }
        else
        {
            parsedGuests = 1;
        }

        var requestedPage = 1;
        if (!string.IsNullOrWhiteSpace(pageNumber) &&
            int.TryParse(pageNumber.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var page) &&
            page > 0)
        {
            requestedPage = page;
        }

        return new HotelListingViewModel
        {
            SortOrder = Clean(sortOrder),
            Location = Clean(location),
            PropertyType = Clean(propertyType),
            CheckIn = Clean(checkIn),
            CheckOut = Clean(checkOut),
            Guests = parsedGuests,
            HasGuestsParameter = hasValidGuests,
            MinPrice = parsedMinPrice,
            MaxPrice = parsedMaxPrice,
            RequestedPageNumber = requestedPage,
            Stars = parsedStars,
            Amenities = parsedAmenities
        };
    }

    public string BuildPageUrl(int pageNumber) => BuildUrl(PropertyType, pageNumber);

    public string BuildCategoryUrl(string category)
    {
        var nextType = string.Equals(PropertyType, category, StringComparison.Ordinal) ? null : category;
        return BuildUrl(nextType, null);
    }

    private static decimal? TryParseDecimal(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return null;
        }

        return decimal.TryParse(
            rawValue.Trim(),
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out var value)
            ? value
            : null;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private string BuildUrl(string? propertyType, int? pageNumber)
    {
        var parts = new List<string>();
        AddParameter(parts, "location", Location);
        AddParameter(parts, "propertyType", propertyType);
        AddParameter(parts, "checkIn", CheckIn);
        AddParameter(parts, "checkOut", CheckOut);
        if (HasGuestsParameter)
        {
            AddParameter(parts, "guests", Guests.ToString(CultureInfo.InvariantCulture));
        }
        if (MinPrice.HasValue)
        {
            AddParameter(parts, "minPrice", MinPrice.Value.ToString("0.##", CultureInfo.InvariantCulture));
        }
        if (MaxPrice.HasValue)
        {
            AddParameter(parts, "maxPrice", MaxPrice.Value.ToString("0.##", CultureInfo.InvariantCulture));
        }
        foreach (var star in Stars)
        {
            AddParameter(parts, "stars", star.ToString(CultureInfo.InvariantCulture));
        }
        foreach (var amenity in Amenities)
        {
            AddParameter(parts, "amenities", amenity);
        }
        AddParameter(parts, "sortOrder", SortOrder);
        if (pageNumber.HasValue)
        {
            AddParameter(parts, "pageNumber", pageNumber.Value.ToString(CultureInfo.InvariantCulture));
        }

        return BuildUrl(parts);
    }

    private static void AddParameter(List<string> parts, string name, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        parts.Add($"{Uri.EscapeDataString(name)}={Uri.EscapeDataString(value)}");
    }

    private static string BuildUrl(List<string> parts) =>
        parts.Count == 0 ? "/Hotels/Listing" : $"/Hotels/Listing?{string.Join("&", parts)}";
}
