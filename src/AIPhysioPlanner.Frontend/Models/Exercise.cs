namespace AIPhysioPlanner.Frontend.Models;

public class Exercise
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string TargetArea { get; set; } = string.Empty;
    public string Progression { get; set; } = string.Empty;
    public string Cautions { get; set; } = string.Empty;
    public string? EquipmentNeeded { get; set; }
}
