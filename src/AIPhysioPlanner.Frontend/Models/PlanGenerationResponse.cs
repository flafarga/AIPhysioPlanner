namespace AIPhysioPlanner.Frontend.Models;

public class PlanGenerationResponse
{
    public ExercisePlan Plan { get; set; } = new();
    public string Message { get; set; } = string.Empty;
    public bool Success { get; set; }
}
