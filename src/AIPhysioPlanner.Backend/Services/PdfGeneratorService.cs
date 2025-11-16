using AIPhysioPlanner.Backend.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AIPhysioPlanner.Backend.Services;

public class PdfGeneratorService : IPdfGeneratorService
{
    private readonly ILogger<PdfGeneratorService> _logger;

    public PdfGeneratorService(ILogger<PdfGeneratorService> logger)
    {
        _logger = logger;

        // Set QuestPDF license (Community license for non-commercial use)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public Task<byte[]> GeneratePdfAsync(ExercisePlan plan)
    {
        try
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(content => ComposeContent(content, plan));
                    page.Footer().Element(ComposeFooter);
                });
            });

            var pdfBytes = document.GeneratePdf();
            _logger.LogInformation("PDF generated successfully for plan {PlanId}", plan.Id);

            return Task.FromResult(pdfBytes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating PDF for plan {PlanId}", plan.Id);
            throw;
        }
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("AI Physio Planner")
                    .FontSize(20)
                    .Bold()
                    .FontColor(Colors.Blue.Darken2);

                column.Item().Text("Personalized Exercise Plan")
                    .FontSize(12)
                    .FontColor(Colors.Grey.Darken1);
            });

            row.ConstantItem(80).AlignRight().Text($"Plan ID: {DateTime.UtcNow:yyyyMMdd}")
                .FontSize(9)
                .FontColor(Colors.Grey.Medium);
        });
    }

    private void ComposeContent(IContainer container, ExercisePlan plan)
    {
        container.PaddingVertical(20).Column(column =>
        {
            column.Spacing(15);

            // Patient Profile Section
            column.Item().Element(c => ComposePatientProfile(c, plan));

            // General Notes Section
            if (!string.IsNullOrEmpty(plan.GeneralNotes))
            {
                column.Item().Element(c => ComposeSection(c, "General Guidelines", plan.GeneralNotes));
            }

            // Exercises Section
            column.Item().Text("Exercise Program").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);

            foreach (var (exercise, index) in plan.Exercises.Select((e, i) => (e, i + 1)))
            {
                column.Item().Element(c => ComposeExercise(c, exercise, index));
            }

            // Safety Disclaimer
            column.Item().PaddingTop(20).Element(c => ComposeDisclaimer(c, plan.SafetyDisclaimer));
        });
    }

    private void ComposePatientProfile(IContainer container, ExercisePlan plan)
    {
        container.Background(Colors.Grey.Lighten3)
            .Padding(10)
            .Column(column =>
            {
                column.Spacing(5);
                column.Item().Text("Patient Profile").FontSize(14).Bold();
                column.Item().Row(row =>
                {
                    row.AutoItem().Text("Condition: ").Bold();
                    row.AutoItem().Text(plan.Pathology);
                });
                column.Item().Row(row =>
                {
                    row.AutoItem().Text("Pain Level: ").Bold();
                    row.AutoItem().Text(plan.PainLevel);
                });
                column.Item().Row(row =>
                {
                    row.AutoItem().Text("Mobility Level: ").Bold();
                    row.AutoItem().Text(plan.MobilityLevel);
                });
                column.Item().Row(row =>
                {
                    row.AutoItem().Text("Generated: ").Bold();
                    row.AutoItem().Text(plan.CreatedAt.ToString("MMMM dd, yyyy"));
                });
            });
    }

    private void ComposeSection(IContainer container, string title, string content)
    {
        container.Column(column =>
        {
            column.Item().Text(title).FontSize(14).Bold().FontColor(Colors.Blue.Darken2);
            column.Item().PaddingTop(5).Text(content).FontSize(10).LineHeight(1.3f);
        });
    }

    private void ComposeExercise(IContainer container, Exercise exercise, int number)
    {
        container.Border(1).BorderColor(Colors.Grey.Lighten2)
            .Padding(10)
            .Column(column =>
            {
                column.Spacing(8);

                // Exercise Title
                column.Item().Text($"{number}. {exercise.Name}")
                    .FontSize(13)
                    .Bold()
                    .FontColor(Colors.Blue.Darken1);

                // Target Area
                if (!string.IsNullOrEmpty(exercise.TargetArea))
                {
                    column.Item().Row(row =>
                    {
                        row.AutoItem().Text("Target: ").FontSize(10).Bold();
                        row.AutoItem().Text(exercise.TargetArea).FontSize(10).Italic();
                    });
                }

                // Description
                column.Item().Text(exercise.Description)
                    .FontSize(10)
                    .LineHeight(1.3f);

                // Dosage
                column.Item().Background(Colors.Blue.Lighten4)
                    .Padding(5)
                    .Row(row =>
                    {
                        row.AutoItem().Text("Dosage: ").FontSize(10).Bold();
                        row.AutoItem().Text(exercise.Dosage).FontSize(10);
                    });

                // Equipment
                if (!string.IsNullOrEmpty(exercise.EquipmentNeeded) && exercise.EquipmentNeeded != "None")
                {
                    column.Item().Row(row =>
                    {
                        row.AutoItem().Text("Equipment: ").FontSize(9).Bold();
                        row.AutoItem().Text(exercise.EquipmentNeeded).FontSize(9);
                    });
                }

                // Progression
                if (!string.IsNullOrEmpty(exercise.Progression))
                {
                    column.Item().Row(row =>
                    {
                        row.AutoItem().Text("Progression: ").FontSize(9).Bold().FontColor(Colors.Green.Darken1);
                        row.AutoItem().Text(exercise.Progression).FontSize(9).FontColor(Colors.Green.Darken1);
                    });
                }

                // Cautions
                if (!string.IsNullOrEmpty(exercise.Cautions))
                {
                    column.Item().Background(Colors.Red.Lighten4)
                        .Padding(5)
                        .Row(row =>
                        {
                            row.AutoItem().Text("⚠ Cautions: ").FontSize(9).Bold().FontColor(Colors.Red.Darken1);
                            row.AutoItem().Text(exercise.Cautions).FontSize(9).FontColor(Colors.Red.Darken1);
                        });
                }
            });
    }

    private void ComposeDisclaimer(IContainer container, string disclaimer)
    {
        container.Border(2)
            .BorderColor(Colors.Red.Medium)
            .Background(Colors.Red.Lighten4)
            .Padding(10)
            .Column(column =>
            {
                column.Item().Text("IMPORTANT MEDICAL DISCLAIMER")
                    .FontSize(12)
                    .Bold()
                    .FontColor(Colors.Red.Darken2);

                column.Item().PaddingTop(5).Text(disclaimer)
                    .FontSize(9)
                    .LineHeight(1.3f)
                    .FontColor(Colors.Red.Darken2);
            });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text(text =>
        {
            text.Span("Generated by AI Physio Planner • ")
                .FontSize(8)
                .FontColor(Colors.Grey.Medium);
            text.Span($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC")
                .FontSize(8)
                .FontColor(Colors.Grey.Medium);
        });
    }
}
