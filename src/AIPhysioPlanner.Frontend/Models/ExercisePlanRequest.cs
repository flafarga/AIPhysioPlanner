namespace AIPhysioPlanner.Frontend.Models;

public class ExercisePlanRequest
{
    public string Pathology { get; set; } = string.Empty;
    public string PainLevel { get; set; } = string.Empty;
    public string MobilityLevel { get; set; } = string.Empty;
    public string AvailableEquipment { get; set; } = string.Empty;
    public string? AdditionalNotes { get; set; }
}
