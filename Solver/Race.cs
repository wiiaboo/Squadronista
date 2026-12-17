using System;

#nullable disable
namespace Squadronista.Solver;

public enum Race
{
  Hyur = 1,
  Elezen = 2,
  Lalafell = 3,
  Miqote = 4,
  Roegadyn = 5,
  AuRa = 6,
}

public static class RaceExtensions
{
  public static string ToJSONString(this Race race) => race switch
  {
    Race.Hyur => "hyur",
    Race.Elezen => "elezen",
    Race.Lalafell => "lalafell",
    Race.Miqote => "miqo'te",
    Race.Roegadyn => "roegadyn",
    Race.AuRa => "au ra",
    _ => throw new ArgumentOutOfRangeException(nameof(race), race, null)
  };
}
