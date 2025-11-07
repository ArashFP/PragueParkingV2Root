using PragueParkingV2.Data;
using Spectre.Console;

namespace PragueParkingV2.Models
{
  public class ParkingGarage
  {
    public List<ParkingSpot> Spots { get; set; }

    public ParkingGarage(int size)
    {
      Spots = Enumerable.Range(1, size).Select(i => new ParkingSpot(i)).ToList();
    }

    public bool ParkVehicle(Vehicle vehicle)
    {
      int neededSpots = vehicle.Size;
      int consecutiveFree = 0;
      int startIndex = -1;

      // Find a sequence of consecutive empty spots
      for (int i = 0; i < Spots.Count; i++)
      {
        if (Spots[i].IsEmpty)
        {
          consecutiveFree++;

          if (consecutiveFree == 1)
            startIndex = i;

          if (consecutiveFree == neededSpots)
          {
            // Found enough space
            for (int j = startIndex; j < startIndex + neededSpots; j++)
            {
              Spots[j].Vehicles.Add(vehicle);
            }
            // Save immediately after updating
            FileHandler.SaveVehicles(Spots);
            return true;
          }
        }
        else
        {
          consecutiveFree = 0; // reset counter if a filled spot is found
        }
      }

      // No suitable consecutive space found
      return false;
    }

    public void CheckoutVehicle(string regNumber, int freeMinutes)
    {
      // Find all parking spots that contain the vehicle (case-insensitive)
      var occupiedSpots = Spots
          .Where(spot => spot.Vehicles
              .Any(vehicle => vehicle.RegNumber.Equals(regNumber, StringComparison.OrdinalIgnoreCase)))
          .ToList();

      if (occupiedSpots.Count == 0)
      {
        AnsiConsole.MarkupLine($"[red]Vehicle with registration number {regNumber} was not found![/]");
        return;
      }

      // Since it’s the same vehicle instance across all spots, just take it from the first one
      var vehicle = occupiedSpots[0].Vehicles
          .First(v => v.RegNumber.Equals(regNumber, StringComparison.OrdinalIgnoreCase));

      // --- Calculate billing ---
      var vehicleType = vehicle.GetType().Name;
      var parkedTime = vehicle.GetParkedTime();
      var freePeriod = TimeSpan.FromMinutes(freeMinutes);

      double chargeableMinutes = Math.Max(0, (parkedTime - freePeriod).TotalMinutes);
      double hours = Math.Ceiling(chargeableMinutes / 60.0);

      int pricePerHour = PriceManager.GetPrice(vehicleType);
      double totalPrice = hours * pricePerHour;

      // --- Display receipt ---
      var receiptText = $@"
      [bold cyan]Receipt[/]
      Vehicle type: [yellow]{vehicleType}[/]
      Registration number: [yellow]{vehicle.RegNumber}[/]
      Duration parked: [green]{parkedTime.TotalMinutes:F0} min[/]
      Free parking duration: [green]{freeMinutes} min[/]
      Time debited: [yellow]{hours} h[/]
      Hourly parking rate: [yellow]{pricePerHour} CZK[/]
      Summary payment: [bold green]{totalPrice} CZK[/]";

      var receiptPanel = new Panel(receiptText)
      {
        Border = BoxBorder.Double,
        Padding = new Padding(1),
        BorderStyle = new Style(Color.Yellow)
      };

      AnsiConsole.Write(receiptPanel);

      // --- Unpark the vehicle from all spots ---
      foreach (var spot in occupiedSpots)
      {
        spot.Vehicles.Clear();
      }

      // --- Save state and confirm checkout ---
      FileHandler.SaveVehicles(Spots);
      AnsiConsole.MarkupLine($"\n[green]Vehicle {vehicle.RegNumber} has been checked out![/]");
    }

  }
}
