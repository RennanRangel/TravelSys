using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoHotelAviao.Models;

public class FlightDateCapacity
{
    public int FlightId { get; set; }

    [ForeignKey("FlightId")]
    public Flight? Flight { get; set; }

    public DateTime TravelDate { get; set; }

    public int ReservedPassengers { get; set; }

    public int ReservedPets { get; set; }
}
