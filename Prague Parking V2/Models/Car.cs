namespace PragueParkingV2.Models
{
  public class Car : Vehicle
  {
    public override int Size => 4;
    public VehicleType Type => VehicleType.Car;
  }
}
