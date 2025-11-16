namespace AIPhysioPlanner.Backend.Models;

public class Exercise
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty; // e.g., "3 sets of 10 reps" or "Hold for 30 seconds"
    public string TargetArea { get; set; } = string.Empty;
    public string Progression { get; set; } = string.Empty;
    public string Cautions { get; set; } = string.Empty;
    public string? EquipmentNeeded { get; set; }
}
