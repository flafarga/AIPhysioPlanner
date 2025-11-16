using AIPhysioPlanner.Backend.Models;
using FluentAssertions;
using Xunit;

namespace AIPhysioPlanner.Backend.Test.Models;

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
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var exercise = new Exercise();
        var testName = "Shoulder Press";
        var testDescription = "Press weights overhead";
        var testDosage = "3 sets of 10 reps";
        var testTargetArea = "Shoulders";
        var testProgression = "Increase weight gradually";
        var testCautions = "Stop if pain occurs";
        var testEquipment = "Dumbbells";

        // Act
        exercise.Name = testName;
        exercise.Description = testDescription;
        exercise.Dosage = testDosage;
        exercise.TargetArea = testTargetArea;
        exercise.Progression = testProgression;
        exercise.Cautions = testCautions;
        exercise.EquipmentNeeded = testEquipment;

        // Assert
        exercise.Name.Should().Be(testName);
        exercise.Description.Should().Be(testDescription);
        exercise.Dosage.Should().Be(testDosage);
        exercise.TargetArea.Should().Be(testTargetArea);
        exercise.Progression.Should().Be(testProgression);
        exercise.Cautions.Should().Be(testCautions);
        exercise.EquipmentNeeded.Should().Be(testEquipment);
    }

    [Fact]
    public void Exercise_WithAllProperties_ShouldBeValid()
    {
        // Arrange & Act
        var exercise = new Exercise
        {
            Name = "Plank",
            Description = "Hold body in straight line",
            Dosage = "Hold for 30 seconds, 3 sets",
            TargetArea = "Core",
            Progression = "Increase duration to 60 seconds",
            Cautions = "Keep back straight, don't sag hips",
            EquipmentNeeded = "Yoga mat"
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

    [Fact]
    public void EquipmentNeeded_CanBeNull()
    {
        // Arrange
        var exercise = new Exercise
        {
            Name = "Bodyweight Squat",
            EquipmentNeeded = null
        };

        // Assert
        exercise.EquipmentNeeded.Should().BeNull();
    }
}
