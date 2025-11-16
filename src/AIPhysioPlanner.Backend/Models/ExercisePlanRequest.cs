namespace AIPhysioPlanner.Backend.Models;

public class ExercisePlanRequest
{
    public string Pathology { get; set; } = string.Empty;
    public string PainLevel { get; set; } = string.Empty; // e.g., "mild", "moderate", "severe"
    public string MobilityLevel { get; set; } = string.Empty; // e.g., "good", "limited", "poor"
    public string AvailableEquipment { get; set; } = string.Empty; // e.g., "none", "resistance band", "yoga mat"
    public string? AdditionalNotes { get; set; }
}
