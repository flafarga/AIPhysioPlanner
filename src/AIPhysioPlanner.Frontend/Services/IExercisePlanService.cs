using AIPhysioPlanner.Frontend.Models;

namespace AIPhysioPlanner.Frontend.Services;

public interface IExercisePlanService
{
    Task<PlanGenerationResponse> GeneratePlanAsync(ExercisePlanRequest request);
    Task<ExercisePlan?> GetPlanAsync(string id);
    Task<List<ExercisePlan>> GetAllPlansAsync();
    Task<bool> DeletePlanAsync(string id);
}
