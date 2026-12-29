using Squadronista.Solver;

namespace Squadronista.Tests;

public class BonusAttributesTests
{
    [Theory]
    [InlineData(40, 0, 0, 200)]
    [InlineData(0, 40, 0, 280)]
    [InlineData(0, 0, 40, 400)]
    [InlineData(20, 20, 0, 200)]
    [InlineData(20, 0, 20, 280)]
    [InlineData(0, 20, 20, 400)]
    [InlineData(0, 0, 0, 200)]
    public void ApplyTraining_BelowCap_AppliesGainsWithoutChangingOriginal(
        int physicalGain, int mentalGain, int tacticalGain, int cap)
    {
        var attributes = CreateAttributes(40, 40, 40, cap);
        var training = CreateTraining(physicalGain, mentalGain, tacticalGain);

        var result = attributes.ApplyTraining(training);

        Assert.NotNull(result);
        AssertValidAttributes(result);
        Assert.Equal(40 + physicalGain, result.PhysicalAbility);
        Assert.Equal(40 + mentalGain, result.MentalAbility);
        Assert.Equal(40 + tacticalGain, result.TacticalAbility);
        Assert.Equal(CreateAttributes(40, 40, 40, cap), attributes);
    }

    [Theory]
    [InlineData(40, 0, 0, 200, 100, 100)]
    [InlineData(0, 40, 0, 140, 160, 100)]
    [InlineData(0, 0, 40, 140, 100, 160)]
    [InlineData(20, 20, 0, 180, 140, 80)]
    [InlineData(20, 0, 20, 180, 80, 140)]
    [InlineData(0, 20, 20, 120, 140, 140)]
    [InlineData(0, 0, 0, 160, 120, 120)]
    public void ApplyTraining_AtCap_TransfersStatsWithoutResettingPositiveValues(
        int physicalGain, int mentalGain, int tacticalGain,
        int expectedPhysical, int expectedMental, int expectedTactical)
    {
        var attributes = CreateAttributes(160, 120, 120, 400);

        var result = attributes.ApplyTraining(CreateTraining(physicalGain, mentalGain, tacticalGain));

        Assert.Equal(CreateAttributes(expectedPhysical, expectedMental, expectedTactical, 400), result);
    }

    [Theory]
    [InlineData(200, 200, 0, 40, 0, 0, 240, 160, 0)]
    [InlineData(0, 400, 0, 40, 0, 0, 40, 360, 0)]
    [InlineData(200, 200, 0, 0, 20, 20, 160, 220, 20)]
    public void ApplyTraining_AtCap_RedistributesWhenStatIsZero(
        int physical, int mental, int tactical,
        int physicalGain, int mentalGain, int tacticalGain,
        int expectedPhysical, int expectedMental, int expectedTactical)
    {
        var attributes = CreateAttributes(physical, mental, tactical, 400);

        var result = attributes.ApplyTraining(CreateTraining(physicalGain, mentalGain, tacticalGain));

        Assert.Equal(CreateAttributes(expectedPhysical, expectedMental, expectedTactical, 400), result);
    }

    [Theory]
    [InlineData(0, 200, 200, 0, 40, 0)]
    [InlineData(200, 0, 200, 40, 0, 0)]
    [InlineData(200, 200, 0, 40, 0, 0)]
    public void ApplyTraining_AtCap_WhenStatWouldBecomeNegative_ClampsAndPreservesTotal(
        int physical, int mental, int tactical, int physicalGain, int mentalGain, int tacticalGain)
    {
        var attributes = CreateAttributes(physical, mental, tactical, 400);

        var result = attributes.ApplyTraining(CreateTraining(physicalGain, mentalGain, tacticalGain));

        Assert.NotNull(result);
        AssertValidAttributes(result);
        Assert.Equal(400, result.PhysicalAbility + result.MentalAbility + result.TacticalAbility);
        Assert.Equal(400, result.Cap);
    }

    [Theory]
    [InlineData(0, 160, 240, 0, 20, 20)]
    [InlineData(160, 0, 240, 20, 0, 20)]
    [InlineData(160, 240, 0, 20, 20, 0)]
    [InlineData(20, 180, 200, 0, 20, 20)]
    [InlineData(180, 20, 200, 20, 0, 20)]
    [InlineData(180, 200, 20, 20, 20, 0)]
    [InlineData(380, 20, 0, 40, 0, 0)]
    public void ApplyTraining_AtCap_WhenRequiredTransferIsUnavailable_ReturnsNull(
        int physical, int mental, int tactical, int physicalGain, int mentalGain, int tacticalGain)
    {
        var attributes = CreateAttributes(physical, mental, tactical, 400);

        var result = attributes.ApplyTraining(CreateTraining(physicalGain, mentalGain, tacticalGain));

        Assert.Null(result);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(280)]
    [InlineData(400)]
    public void ApplyTraining_ValidStates_PreserveAttributeConstraints(int cap)
    {
        var trainings = new[]
        {
            CreateTraining(40, 0, 0), CreateTraining(0, 40, 0), CreateTraining(0, 0, 40),
            CreateTraining(20, 20, 0), CreateTraining(20, 0, 20), CreateTraining(0, 20, 20),
            CreateTraining(0, 0, 0)
        };

        for (var total = 0; total <= cap; total += 40)
        {
            for (var physical = 0; physical <= total; physical += 20)
            {
                for (var mental = 0; mental <= total - physical; mental += 20)
                {
                    var attributes = CreateAttributes(physical, mental, total - physical - mental, cap);
                    foreach (var training in trainings)
                    {
                        var result = attributes.ApplyTraining(training);
                        if (result == null)
                        {
                            Assert.Equal(cap, total);
                            continue;
                        }

                        AssertValidAttributes(result);
                        Assert.Equal(cap, result.Cap);
                        Assert.Equal(
                            Math.Min(cap, total + training.PhysicalGained + training.MentalGained + training.TacticalGained),
                            result.PhysicalAbility + result.MentalAbility + result.TacticalAbility);
                    }
                }
            }
        }
    }

    private static BonusAttributes CreateAttributes(int physical, int mental, int tactical, int cap)
    {
        var attributes = new BonusAttributes
        {
            PhysicalAbility = physical,
            MentalAbility = mental,
            TacticalAbility = tactical,
            Cap = cap
        };
        AssertValidAttributes(attributes);
        return attributes;
    }

    private static void AssertValidAttributes(BonusAttributes attributes)
    {
        Assert.Contains(attributes.Cap, new[] { 200, 280, 400 });
        foreach (var value in new[] { attributes.PhysicalAbility, attributes.MentalAbility, attributes.TacticalAbility })
        {
            Assert.InRange(value, 0, attributes.Cap);
            Assert.Equal(0, value % 20);
        }

        var total = attributes.PhysicalAbility + attributes.MentalAbility + attributes.TacticalAbility;
        Assert.InRange(total, 0, attributes.Cap);
        Assert.Equal(0, total % 40);
    }

    private static Training CreateTraining(int physical, int mental, int tactical)
    {
        Assert.Contains((physical, mental, tactical), new[]
        {
            (40, 0, 0), (0, 40, 0), (0, 0, 40),
            (20, 20, 0), (20, 0, 20), (0, 20, 20), (0, 0, 0)
        });
        return new Training
        {
            RowId = 1,
            Name = "Test training",
            PhysicalGained = physical,
            MentalGained = mental,
            TacticalGained = tactical
        };
    }
}
