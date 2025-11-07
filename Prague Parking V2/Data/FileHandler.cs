using System.Text.Json;
using PragueParkingV2.Models;

namespace PragueParkingV2
{
  public static class FileHandler
  {
    private static readonly string FilePath = "../../../vehicles.json";

    public static void SaveVehicles(List<ParkingSpot> spots)
    {
      var dtoList = spots.Select(s => new ParkingSpotDto
      {
        SpotNumber = s.SpotNumber,
        Vehicles = s.Vehicles.Select(v => new VehicleDto
        {
          RegNumber = v.RegNumber,
          ParkedAt = v.ParkedAt,
          Type = v switch
          {
            Car => "Car",
            Motorcycle => "MC",
            _ => "Unknown"
          }
        }).ToList()
      }).ToList();

      var options = new JsonSerializerOptions { WriteIndented = true };
      string json = JsonSerializer.Serialize(dtoList, options);
      File.WriteAllText(FilePath, json);
    }

    public static List<ParkingSpot> LoadVehicles()
    {
      if (!File.Exists(FilePath))
        return new List<ParkingSpot>();

      string json = File.ReadAllText(FilePath);
      if (string.IsNullOrWhiteSpace(json))
        return new List<ParkingSpot>();

      var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
      var dtoList = JsonSerializer.Deserialize<List<ParkingSpotDto>>(json, options) ?? new();

      var spots = new List<ParkingSpot>();
      foreach (var dto in dtoList)
      {
        var spot = new ParkingSpot(dto.SpotNumber);
        foreach (var v in dto.Vehicles ?? new())
        {
          Vehicle? vehicle = v.Type?.ToLower() switch
          {
            "car" => new Car { RegNumber = v.RegNumber!, ParkedAt = v.ParkedAt },
            "mc" => new Motorcycle { RegNumber = v.RegNumber!, ParkedAt = v.ParkedAt },
            _ => null
          };

          if (vehicle != null)
            spot.Vehicles.Add(vehicle);
        }
        spots.Add(spot);
      }

      return spots;
    }
  }

  internal class ParkingSpotDto
  {
    public int SpotNumber { get; set; }
    public List<VehicleDto>? Vehicles { get; set; }
  }

  internal class VehicleDto
  {
    public string? RegNumber { get; set; }
    public DateTime ParkedAt { get; set; }
    public string? Type { get; set; }
  }
}
