namespace PragueParkingV2.Data
{
  public static class PriceManager
  {
    private static readonly string FilePath = "../../../prices.txt";

    // Dictionary to store vehicle type → price
    public static Dictionary<string, int> Prices { get; private set; } = new();

    public static void LoadPrices()
    {
      Prices.Clear();

      if (!File.Exists(FilePath))
      {
        Console.WriteLine($"Couldn't find price file in ->{FilePath}");
        return;
      }

      foreach (var line in File.ReadAllLines(FilePath))
      {
        var trimmed = line.Trim();

        // Ignore comments and empty lines
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
          continue;

        // Filter prices.txt content with lines containing ':' "
        if (!trimmed.Contains(":"))
          continue;

        var parts = trimmed.Split(':', 2, StringSplitOptions.TrimEntries);
        if (parts.Length == 2 && int.TryParse(parts[1], out int price))
        {
          Prices[parts[0]] = price;
        }
      }
    }

    public static int GetPrice(string vehicleType)
    {
      if (Prices.TryGetValue(vehicleType, out int price))
        return price;

      return 0;
    }
  }
}
