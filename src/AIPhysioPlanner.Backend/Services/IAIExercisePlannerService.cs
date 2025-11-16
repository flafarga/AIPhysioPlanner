using AIPhysioPlanner.Backend.Models;

namespace AIPhysioPlanner.Backend.Services;

public interface IAIExercisePlannerService
{
    Task<ExercisePlan> GenerateExercisePlanAsync(ExercisePlanRequest request);
}
