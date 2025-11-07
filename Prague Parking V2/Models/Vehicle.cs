namespace PragueParkingV2.Models
{
  public abstract class Vehicle
  {
    public enum VehicleType
    {
      Car,
      MC,
      Bus,//Not implemented
      Bicycle//Not implemented
    }
    public required string RegNumber { get; init; } = null!;
    public DateTime ParkedAt { get; set; }

    public abstract int Size { get; }
    
    public TimeSpan GetParkedTime() => DateTime.Now - ParkedAt;
    public override string ToString() => $"{GetType().Name} [{RegNumber}]";
  }
}