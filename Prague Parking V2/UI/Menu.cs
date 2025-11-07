using Spectre.Console;
using PragueParkingV2.Models;
using PragueParkingV2.Data;

namespace PragueParkingV2.UI
{
  public static class Menu
  {
    public static void ShowMainMenu(ParkingGarage garage)
    {
      var config = ConfigManager.CurrentConfig;
      while (true)
      {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"Welcome to {config.GarageName}")
                .Title("[green]Choose an option:[/]")
                .AddChoices("Park vehicle", "Show parking lot","Reload prices","Checkout vehicle", "Exit application"));

        switch (choice)
        {
          case "Park vehicle":
            HandleParking(garage);
            break;
          case "Show parking lot":
            GarageDisplay.ShowGarage(garage);
            break;
          case "Reload prices":
            PriceManager.LoadPrices();
            AnsiConsole.MarkupLine("[green]Prices has been updated![/]");
            break;
          case "Checkout vehicle":
            var reg = AnsiConsole.Ask<string>("Submit registration number:");
            garage.CheckoutVehicle(reg, ConfigManager.CurrentConfig.FreeParkingDurationMinutes);
            break;


          case "Exit application":
            return;
        }
      }
    }

    //This method does NOT actually park, it only gathers user input and calls the ParkVehicle method on the ParkingGarage instance
    private static void HandleParking(ParkingGarage garage)
    {
      var reg = AnsiConsole.Ask<string>("Submit registration number:");
      var type = AnsiConsole.Prompt(
          new SelectionPrompt<string>()
              .Title("Choose vehicle type:")
              .AddChoices("Car", "MC"));

      Vehicle vehicle = type == "Car"
          ? new Car { RegNumber = reg, ParkedAt = DateTime.Now }
          : new Motorcycle { RegNumber = reg, ParkedAt = DateTime.Now };

      bool success = garage.ParkVehicle(vehicle);
      AnsiConsole.MarkupLine(success ? "[green]Vehicle parked![/]" : "[red]No spots available![/]");
    }
  }
}