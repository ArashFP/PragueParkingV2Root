using PragueParkingV2.Models;
using System.Text.Json;

namespace PragueParkingV2.Data
{
  public static class ConfigManager
  {
    private const string ConfigPath = "Config.json";
    public static Configuration CurrentConfig { get; private set; }

    static ConfigManager()
    {
      CurrentConfig = LoadConfig(); 
    }


    public static Configuration LoadConfig()
    {
      if (!File.Exists(ConfigPath))
      {
        var defaultConfig = new Configuration("Default Garage", 100);
        SaveConfig(defaultConfig);
        return defaultConfig;
      }

      string json = File.ReadAllText(ConfigPath);
      return JsonSerializer.Deserialize<Configuration>(json)!;
    }

    public static void SaveConfig(Configuration config)
    {
      var options = new JsonSerializerOptions { WriteIndented = true };
      string json = JsonSerializer.Serialize(config, options);
      File.WriteAllText(ConfigPath, json);
      CurrentConfig = config;
    }
  }

  public class Configuration
  {
    public string GarageName { get; set; }
    public int GarageSize { get; set; }
    public int FreeParkingDurationMinutes { get; set; } = 10;

    public Dictionary<Vehicle.VehicleType, int> PricePerHour { get; set; } = new();
    public Configuration(string garageName, int garageSize)
    {
      GarageName = garageName;
      GarageSize = garageSize;
      
    }
  }
}