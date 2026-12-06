namespace ProjetoHotelAviao.Models.ViewModels;

public class FlightRouteSuggestionViewModel
{
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public int FlightCount { get; set; }

    public string Route => $"{Origin} → {Destination}";
}
