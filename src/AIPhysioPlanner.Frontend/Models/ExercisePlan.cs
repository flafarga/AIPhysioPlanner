namespace AIPhysioPlanner.Frontend.Models;

public class ExercisePlan
{
    public string Id { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Pathology { get; set; } = string.Empty;
    public string PainLevel { get; set; } = string.Empty;
    public string MobilityLevel { get; set; } = string.Empty;
    public List<Exercise> Exercises { get; set; } = new();
    public string GeneralNotes { get; set; } = string.Empty;
    public string SafetyDisclaimer { get; set; } = string.Empty;
    public string? PdfUrl { get; set; }
}
