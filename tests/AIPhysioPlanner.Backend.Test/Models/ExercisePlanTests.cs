using AIPhysioPlanner.Backend.Models;
using FluentAssertions;
using Xunit;

namespace AIPhysioPlanner.Backend.Test.Models;

public class ExercisePlanTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithDefaults()
    {
        // Act
        var plan = new ExercisePlan();

        // Assert
        plan.Id.Should().NotBeNullOrEmpty();
        plan.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        plan.Exercises.Should().NotBeNull().And.BeEmpty();
        plan.Pathology.Should().BeEmpty();
        plan.PainLevel.Should().BeEmpty();
        plan.MobilityLevel.Should().BeEmpty();
        plan.GeneralNotes.Should().BeEmpty();
        plan.SafetyDisclaimer.Should().BeEmpty();
        plan.PdfUrl.Should().BeNull();
    }

    [Fact]
    public void Id_ShouldBeUniqueForEachInstance()
    {
        // Act
        var plan1 = new ExercisePlan();
        var plan2 = new ExercisePlan();

        // Assert
        plan1.Id.Should().NotBe(plan2.Id);
    }

    [Fact]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var plan = new ExercisePlan();
        var testPathology = "Lower back pain";
        var testPainLevel = "Moderate";
        var testMobilityLevel = "Limited";
        var testNotes = "General notes here";
        var testDisclaimer = "Safety disclaimer here";
        var testPdfUrl = "https://example.com/plan.pdf";
        var exercises = new List<Exercise>
        {
            new Exercise { Name = "Test Exercise" }
        };

        // Act
        plan.Pathology = testPathology;
        plan.PainLevel = testPainLevel;
        plan.MobilityLevel = testMobilityLevel;
        plan.GeneralNotes = testNotes;
        plan.SafetyDisclaimer = testDisclaimer;
        plan.PdfUrl = testPdfUrl;
        plan.Exercises = exercises;

        // Assert
        plan.Pathology.Should().Be(testPathology);
        plan.PainLevel.Should().Be(testPainLevel);
        plan.MobilityLevel.Should().Be(testMobilityLevel);
        plan.GeneralNotes.Should().Be(testNotes);
        plan.SafetyDisclaimer.Should().Be(testDisclaimer);
        plan.PdfUrl.Should().Be(testPdfUrl);
        plan.Exercises.Should().BeEquivalentTo(exercises);
    }

    [Fact]
    public void ExercisePlan_WithExercises_ShouldMaintainList()
    {
        // Arrange
        var plan = new ExercisePlan
        {
            Pathology = "Shoulder injury"
        };

        // Act
        plan.Exercises.Add(new Exercise { Name = "Exercise 1" });
        plan.Exercises.Add(new Exercise { Name = "Exercise 2" });
        plan.Exercises.Add(new Exercise { Name = "Exercise 3" });

        // Assert
        plan.Exercises.Should().HaveCount(3);
        plan.Exercises[0].Name.Should().Be("Exercise 1");
        plan.Exercises[1].Name.Should().Be("Exercise 2");
        plan.Exercises[2].Name.Should().Be("Exercise 3");
    }
}
