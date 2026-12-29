using System;

#nullable enable
namespace Squadronista.Solver;

public sealed class BonusAttributes : Attributes, IEquatable<BonusAttributes>
{
    public required int Cap { get; init; }

    /// <returns>The new attributes, or null if the training cannot be applied.</returns>
    public BonusAttributes? ApplyTraining(Training training)
    {
        if (PhysicalAbility + MentalAbility + TacticalAbility >= Cap &&
            (training.PhysicalGained != 0 || training.MentalGained != 0 || training.TacticalGained != 0))
        {
            int cappedPhysicalGained = training.CappedPhysicalGained;
            int cappedMentalGained = training.CappedMentalGained;
            int cappedTacticalGained = training.CappedTacticalGained;
            int physical = PhysicalAbility + cappedPhysicalGained;
            int mental = MentalAbility + cappedMentalGained;
            int tactical = TacticalAbility + cappedTacticalGained;
            if (!Fix(ref physical, ref mental, cappedMentalGained, ref tactical, cappedTacticalGained) ||
                !Fix(ref mental, ref physical, cappedPhysicalGained, ref tactical, cappedTacticalGained) ||
                !Fix(ref tactical, ref physical, cappedPhysicalGained, ref mental, cappedMentalGained))
                return null;

            return new BonusAttributes
            {
                PhysicalAbility = physical,
                MentalAbility = mental,
                TacticalAbility = tactical,
                Cap = Cap
            };
        }

        return new BonusAttributes
        {
            PhysicalAbility = PhysicalAbility + training.PhysicalGained,
            MentalAbility = MentalAbility + training.MentalGained,
            TacticalAbility = TacticalAbility + training.TacticalGained,
            Cap = Cap
        };
    }

    private static bool Fix(
        ref int mainStat,
        ref int otherStatA,
        int otherGainedA,
        ref int otherStatB,
        int otherGainedB)
    {
        if (mainStat >= 0)
            return true;

        int deficit = -mainStat;
        if (otherGainedA < 0 && otherStatA >= deficit)
            otherStatA -= deficit;
        else if (otherGainedB < 0 && otherStatB >= deficit)
            otherStatB -= deficit;
        else
            return false;

        mainStat = 0;
        return true;
    }

    public bool Equals(BonusAttributes? other)
    {
        if (other == null)
            return false;
        if (ReferenceEquals(this, other))
            return true;
        return base.Equals(other) && Cap == other.Cap;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not BonusAttributes other)
            return false;
        return Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Cap);
    }

    public static bool operator ==(BonusAttributes? left, BonusAttributes? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(BonusAttributes? left, BonusAttributes? right)
    {
        return !Equals(left, right);
    }
}