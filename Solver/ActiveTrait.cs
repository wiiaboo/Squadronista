using System;
using System.Text.Json;

namespace Squadronista.Solver;

public enum ActiveTrait
{
	None,
	Physical,
	Mental,
	Tactical,
	PhysicalToAll,
	MentalToAll,
	TacticalToAll,
	Experience,
	ExperienceToAll,
	ChemPercentage,
	ContDef,
	ContMag,
	ContOff,
	Gil,
	Seals,
	Mgp,
	TankMateria,
	DdMateria,
	DomMateria,
	DolMateria,
	DohMateria,
	Clusters,
	GatScrips,
	CraScrips
}

public static class ActiveTraitExtensions
{
	public static string ToJSONString(this ActiveTrait trait) => trait switch
    {
        ActiveTrait.None => "",
        ActiveTrait.Physical => "phy",
        ActiveTrait.Mental => "men",
        ActiveTrait.Tactical => "tac",
        ActiveTrait.PhysicalToAll => "phy", // to all
        ActiveTrait.MentalToAll => "men", // to all
        ActiveTrait.TacticalToAll => "tac", // to all
        ActiveTrait.Experience => "exp",
        ActiveTrait.ExperienceToAll => "exp", // to all
        ActiveTrait.ChemPercentage => "chem_percentage",
        ActiveTrait.ContDef => "cont_def",
        ActiveTrait.ContMag => "cont_mag",
        ActiveTrait.ContOff => "cont_off",
        ActiveTrait.Gil => "gil",
        ActiveTrait.Seals => "seals",
        ActiveTrait.Mgp => "mgp",
        ActiveTrait.TankMateria => "tank_materia",
        ActiveTrait.DdMateria => "dd_materia",
        ActiveTrait.DomMateria => "dom_materia",
        ActiveTrait.DolMateria => "dol_materia",
        ActiveTrait.DohMateria => "doh_materia",
        ActiveTrait.Clusters => "clusters",
        ActiveTrait.GatScrips => "gat_scrips",
        ActiveTrait.CraScrips => "cra_scrips",
        _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, null)
    };
}
