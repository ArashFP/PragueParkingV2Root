using Spectre.Console;
using PragueParkingV2.Models;
using System.Collections.Generic;
using System.Linq;

namespace PragueParkingV2.UI
{
  public static class GarageDisplay
  {
    private const int SpotsPerRow = 10;
    private const int RegNumberCellWidth = 10;

    public static void ShowGarage(ParkingGarage garage)
    {
      AnsiConsole.Clear();
      AnsiConsole.MarkupLine("[bold underline cyan]Parkinglot - overview[/]\n");

      // Legend explaining color meaning
      AnsiConsole.MarkupLine("[green]■[/] = Empty spot [red]■[/] = Car   [blue]■[/] = MC\n");

      var rowPanels = new List<Panel>();

      foreach (var spot in garage.Spots)
      {
        string color;
        string label;

        if (spot.IsEmpty)
        {
          color = "green";
          label = "Empty";
        }
        else
        {
          var vehicle = spot.Vehicles.FirstOrDefault();
          switch (vehicle)
          {
            case Car:
              color = "red";
              label = vehicle.RegNumber;
              break;
            case Motorcycle:
              color = "blue";
              label = vehicle.RegNumber;
              break;
            default:
              color = "yellow";
              label = vehicle?.RegNumber ?? "Unknown";
              break;
          }
        }

        // Fixed width cell for consistent layout
        label = label.Length > RegNumberCellWidth
          ? label[..RegNumberCellWidth]
          : label.PadLeft((RegNumberCellWidth + label.Length) / 2)
                 .PadRight(RegNumberCellWidth);

        string content = $"[white]{spot.SpotNumber:00}[/]\n[{color}]{Markup.Escape(label)}[/]";

        var panel = new Panel(content)
        {
          Border = BoxBorder.Rounded,
          Padding = new Padding(0, 0, 0, 0),
          BorderStyle = Style.Parse(color)
        };

        rowPanels.Add(panel);

        if (rowPanels.Count == SpotsPerRow)
        {
          WriteRow(rowPanels);
          rowPanels.Clear();
        }
      }

      if (rowPanels.Count > 0)
        WriteRow(rowPanels);

      int occupied = garage.Spots.Count(s => !s.IsEmpty);
      int free = garage.Spots.Count - occupied;
      AnsiConsole.WriteLine();
      AnsiConsole.MarkupLine($"\n[bold yellow]Totalt:[/] {garage.Spots.Count} platser");
      AnsiConsole.MarkupLine($"[green]Free:[/] {free}   [red]Occupied:[/] {occupied}\n");
    }

    private static void WriteRow(List<Panel> panels)
    {
      var grid = new Grid();
      foreach (var _ in panels)
        grid.AddColumn();

      grid.AddRow(panels.ToArray());
      AnsiConsole.Write(grid);
      AnsiConsole.WriteLine();
    }
  }
}
