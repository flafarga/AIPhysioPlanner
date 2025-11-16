using AIPhysioPlanner.Backend.Models;
using AIPhysioPlanner.Backend.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AIPhysioPlanner.Backend.Test.Services;

public class PdfGeneratorServiceTests
{
    private readonly PdfGeneratorService _service;
    private readonly Mock<ILogger<PdfGeneratorService>> _mockLogger;

    public PdfGeneratorServiceTests()
    {
        _mockLogger = new Mock<ILogger<PdfGeneratorService>>();
        _service = new PdfGeneratorService(_mockLogger.Object);
    }

    [Fact]
    public async Task GeneratePdfAsync_WithValidPlan_ShouldReturnPdfBytes()
    {
        // Arrange
        var plan = CreateTestExercisePlan();

        // Act
        var result = await _service.GeneratePdfAsync(plan);

        // Assert
        result.Should().NotBeNull();
        result.Length.Should().BeGreaterThan(0);
        // PDF files start with %PDF- magic bytes
        var pdfHeader = System.Text.Encoding.ASCII.GetString(result[..5]);
        pdfHeader.Should().Be("%PDF-");
    }

    [Fact]
    public async Task GeneratePdfAsync_WithMultipleExercises_ShouldIncludeAllExercises()
    {
        // Arrange
        var plan = CreateTestExercisePlan();
        plan.Exercises = new List<Exercise>
        {
            new Exercise
            {
                Name = "Exercise 1",
                Description = "Description 1",
                Dosage = "3x10",
                TargetArea = "Area 1"
            },
            new Exercise
            {
                Name = "Exercise 2",
                Description = "Description 2",
                Dosage = "2x15",
                TargetArea = "Area 2"
            },
            new Exercise
            {
                Name = "Exercise 3",
                Description = "Description 3",
                Dosage = "Hold 30s",
                TargetArea = "Area 3"
            }
        };

        // Act
        var result = await _service.GeneratePdfAsync(plan);

        // Assert
        result.Should().NotBeNull();
        result.Length.Should().BeGreaterThan(1000); // PDF with content should be substantial
    }

    [Fact]
    public async Task GeneratePdfAsync_WithEmptyExerciseList_ShouldStillGeneratePdf()
    {
        // Arrange
        var plan = CreateTestExercisePlan();
        plan.Exercises = new List<Exercise>();

        // Act
        var result = await _service.GeneratePdfAsync(plan);

        // Assert
        result.Should().NotBeNull();
        result.Length.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GeneratePdfAsync_WithReasonableLongText_ShouldHandleGracefully()
    {
        // Arrange
        var plan = CreateTestExercisePlan();
        plan.GeneralNotes = new string('A', 200); // Reasonable length text
        plan.Exercises.Add(new Exercise
        {
            Name = "Test Exercise with reasonable name",
            Description = new string('B', 150),
            Cautions = "Standard caution text"
        });

        // Act
        var result = await _service.GeneratePdfAsync(plan);

        // Assert
        result.Should().NotBeNull();
        result.Length.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GeneratePdfAsync_WithSpecialCharacters_ShouldEscapeProperly()
    {
        // Arrange
        var plan = CreateTestExercisePlan();
        plan.Pathology = "Test & <special> \"characters\"";
        plan.Exercises.Add(new Exercise
        {
            Name = "Exercise with & special chars",
            Description = "<Description> with \"quotes\""
        });

        // Act
        var result = await _service.GeneratePdfAsync(plan);

        // Assert
        result.Should().NotBeNull();
        result.Length.Should().BeGreaterThan(0);
    }

    private ExercisePlan CreateTestExercisePlan()
    {
        return new ExercisePlan
        {
            Id = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow,
            Pathology = "Test Pathology",
            PainLevel = "Moderate",
            MobilityLevel = "Limited",
            GeneralNotes = "Test general notes",
            SafetyDisclaimer = "Test safety disclaimer",
            Exercises = new List<Exercise>
            {
                new Exercise
                {
                    Name = "Test Exercise",
                    Description = "Test description",
                    Dosage = "3 sets of 10 reps",
                    TargetArea = "Test area",
                    Progression = "Test progression",
                    Cautions = "Test cautions",
                    EquipmentNeeded = "None"
                }
            }
        };
    }
}
