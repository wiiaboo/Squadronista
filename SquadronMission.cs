using Squadronista.Solver;
using System.Collections.Generic;

#nullable enable
namespace Squadronista;

public sealed class SquadronMission
{
  public required int Id { get; init; }

  public required string Name { get; init; }

  public required byte Level { get; init; }

  public required bool IsFlaggedMission { get; init; }

  public required IReadOnlyList<Attributes> PossibleAttributes { get; init; }
  public int PercentBase { get; internal set; }
  public int PerStatMet { get; internal set; }
  public int AllStatsMet { get; internal set; }
}
