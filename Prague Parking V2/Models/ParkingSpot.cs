using System.Text.Json.Serialization;

namespace PragueParkingV2.Models
{
  public class ParkingSpot
  {
    public int SpotNumber { get; set; }
    public List<Vehicle> Vehicles { get; } = new();

    [JsonIgnore]
    public bool IsEmpty => Vehicles.Count == 0;

    public ParkingSpot() { } // Brackets Needed for JSON deserialization

    public ParkingSpot(int spotNumber)
    {
      SpotNumber = spotNumber;
    }
    public override string ToString() => $"Spot {SpotNumber}: {string.Join(", ", Vehicles.Select(v => $"{v.GetType().Name} ({v.RegNumber})"))}";
  }
}