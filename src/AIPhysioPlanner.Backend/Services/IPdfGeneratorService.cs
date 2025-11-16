using AIPhysioPlanner.Backend.Models;

namespace AIPhysioPlanner.Backend.Services;

public interface IPdfGeneratorService
{
    Task<byte[]> GeneratePdfAsync(ExercisePlan plan);
}
