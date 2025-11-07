namespace PragueParkingV2.Models
{
  public class Motorcycle : Vehicle
  {
    public override int Size => 2;
    public VehicleType Type => VehicleType.MC;

  }
}