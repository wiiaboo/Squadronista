using System;

namespace Squadronista.Solver;

public enum ActiveTraitCond
{
    None = 0,
    InSquadron = 1,
    MissionLevel = 2,
    AboveLevel50 = 3,
    Hyur = 4,
    Elezen = 5,
    Miqote = 6,
    Lalafell = 7,
    Roegadyn = 8,
    AuRa = 9,
    Gladiator = 10,
    Marauder = 11,
    Archer = 12,
    Lancer = 13,
    Rogue = 14,
    Pugilist = 15,
    Conjurer = 16,
    Thaumaturge = 17,
    Arcanist = 18,
    SameRace = 19,
    NoSameRace = 20,
    SameClass = 21,
    NoSameClass = 22,
    AllDiffRace = 23,
    AllDiffClass = 24,
    ThreePlusRace = 25,
    ThreePlusClass = 26
}

public static class ActiveTraitCondExtensions
{
    public static string ToJSONString(this ActiveTraitCond condition) => condition switch
    {
        ActiveTraitCond.None => "",
        ActiveTraitCond.InSquadron => "in_squadron",
        ActiveTraitCond.MissionLevel => "m_level",
        ActiveTraitCond.AboveLevel50 => "above_50",
        ActiveTraitCond.Hyur => "hyur",
        ActiveTraitCond.Elezen => "elezen",
        ActiveTraitCond.Miqote => "miqo'te",
        ActiveTraitCond.Lalafell => "lalafell",
        ActiveTraitCond.Roegadyn => "roegadyn",
        ActiveTraitCond.AuRa => "au ra",
        ActiveTraitCond.Gladiator => "gladiator",
        ActiveTraitCond.Marauder => "marauder",
        ActiveTraitCond.Archer => "archer",
        ActiveTraitCond.Lancer => "lancer",
        ActiveTraitCond.Rogue => "rogue",
        ActiveTraitCond.Pugilist => "pugilist",
        ActiveTraitCond.Conjurer => "conjurer",
        ActiveTraitCond.Thaumaturge => "thaumaturge",
        ActiveTraitCond.Arcanist => "arcanist",
        ActiveTraitCond.SameRace => "same_race",
        ActiveTraitCond.NoSameRace => "no_same_race",
        ActiveTraitCond.SameClass => "same_class",
        ActiveTraitCond.NoSameClass => "no_same_class",
        ActiveTraitCond.AllDiffRace => "all_diff_race",
        ActiveTraitCond.AllDiffClass => "all_diff_class",
        ActiveTraitCond.ThreePlusRace => "3+_race",
        ActiveTraitCond.ThreePlusClass => "3+_class",
        _ => throw new ArgumentOutOfRangeException(nameof(condition), condition, null)
    };
}
