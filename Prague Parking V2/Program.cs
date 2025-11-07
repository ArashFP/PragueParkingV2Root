using PragueParkingV2.Models;
using PragueParkingV2.Data;
using PragueParkingV2.UI;

namespace PragueParkingV2
{
  internal class Program
  {
    static void Main()
    {
      //Load configuration from Config.json to access GarageSize below
      var config = ConfigManager.LoadConfig();
      //Load pricing information from Prices.json
      PriceManager.LoadPrices();
      //Initialize parking garage with configured size taken from Config.json
      var garage = new ParkingGarage(config.GarageSize);

      //Load previously saved vehicles from JSON
      var loadedSpots = FileHandler.LoadVehicles();
      if (loadedSpots.Any())
      {
        garage.Spots.Clear();
        garage.Spots.AddRange(loadedSpots);
      }

      Menu.ShowMainMenu(garage);
    }
  }
}