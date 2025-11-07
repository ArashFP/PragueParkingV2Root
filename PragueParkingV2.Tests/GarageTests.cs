using PragueParkingV2.Models;

namespace PragueParkingV2.Tests
{
  [TestClass]
  public class GarageTests
  {
    [TestMethod]
    public void ParkVehicle_ShouldOccupyCorrectNumberOfSpots()
    {
      // Arrange
      var garage = new ParkingGarage(10);
      var car = new Car { RegNumber = "TEST123", ParkedAt = DateTime.Now };

      // Act
      bool result = garage.ParkVehicle(car);

      // Assert
      Assert.IsTrue(result, "Vehicle should be successfully parked.");

      // Car size = 4, so 4 consecutive spots should now contain this vehicle
      int occupied = garage.Spots.Count(s => s.Vehicles.Contains(car));
      Assert.AreEqual(car.Size, occupied, $"Car should occupy {car.Size} spots but occupied {occupied}.");
    }

    [TestMethod]
    public void CheckoutVehicle_ShouldRemoveVehicleFromAllSpots()
    {
      // Arrange
      var garage = new ParkingGarage(10);
      var car = new Car { RegNumber = "OUT123", ParkedAt = DateTime.Now.AddHours(-2) };
      garage.ParkVehicle(car);

      // Act
      garage.CheckoutVehicle("OUT123", freeMinutes: 10);

      // Assert
      int stillParked = garage.Spots.Count(s => s.Vehicles.Any(v => v.RegNumber == "OUT123"));
      Assert.AreEqual(0, stillParked, "Vehicle should be removed from all occupied spots after checkout.");
    }
  }
}
