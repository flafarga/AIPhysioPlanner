using AIPhysioPlanner.Frontend.Models;
using FluentAssertions;
using Xunit;

namespace AIPhysioPlanner.Frontend.Test.Models;

public class ExercisePlanRequestTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithDefaults()
    {
        // Act
        var request = new ExercisePlanRequest();

        // Assert
        request.Pathology.Should().BeEmpty();
        request.PainLevel.Should().BeEmpty();
        request.MobilityLevel.Should().BeEmpty();
    }

    [Fact]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var request = new ExercisePlanRequest();
        var testPathology = "Lower back pain";
        var testPainLevel = "Moderate";
        var testMobilityLevel = "Limited";

        // Act
        request.Pathology = testPathology;
        request.PainLevel = testPainLevel;
        request.MobilityLevel = testMobilityLevel;

        // Assert
        request.Pathology.Should().Be(testPathology);
        request.PainLevel.Should().Be(testPainLevel);
        request.MobilityLevel.Should().Be(testMobilityLevel);
    }

    [Theory]
    [InlineData("Shoulder injury", "Mild", "Good")]
    [InlineData("Knee pain", "Moderate", "Limited")]
    [InlineData("Hip replacement recovery", "Severe", "Very limited")]
    public void ExercisePlanRequest_WithDifferentValues_ShouldStoreCorrectly(
        string pathology, string painLevel, string mobilityLevel)
    {
        // Arrange & Act
        var request = new ExercisePlanRequest
        {
            Pathology = pathology,
            PainLevel = painLevel,
            MobilityLevel = mobilityLevel
        };

        // Assert
        request.Pathology.Should().Be(pathology);
        request.PainLevel.Should().Be(painLevel);
        request.MobilityLevel.Should().Be(mobilityLevel);
    }
}

public class ExerciseTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithDefaults()
    {
        // Act
        var exercise = new Exercise();

        // Assert
        exercise.Name.Should().BeEmpty();
        exercise.Description.Should().BeEmpty();
        exercise.Dosage.Should().BeEmpty();
        exercise.TargetArea.Should().BeEmpty();
        exercise.Progression.Should().BeEmpty();
        exercise.Cautions.Should().BeEmpty();
        exercise.EquipmentNeeded.Should().BeNull();
    }

    [Fact]
    public void Exercise_WithAllProperties_ShouldBeValid()
    {
        // Arrange & Act
        var exercise = new Exercise
        {
            Name = "Quad Stretch",
            Description = "Stand and pull foot behind",
            Dosage = "Hold for 30 seconds each side",
            TargetArea = "Quadriceps",
            Progression = "Increase hold time",
            Cautions = "Don't overstretch",
            EquipmentNeeded = "Chair for balance"
        };

        // Assert
        exercise.Name.Should().NotBeEmpty();
        exercise.Description.Should().NotBeEmpty();
        exercise.Dosage.Should().NotBeEmpty();
        exercise.TargetArea.Should().NotBeEmpty();
        exercise.Progression.Should().NotBeEmpty();
        exercise.Cautions.Should().NotBeEmpty();
        exercise.EquipmentNeeded.Should().NotBeNullOrEmpty();
    }
}
