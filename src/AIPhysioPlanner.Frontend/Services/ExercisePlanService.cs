using AIPhysioPlanner.Frontend.Models;
using System.Net.Http.Json;

namespace AIPhysioPlanner.Frontend.Services;

public class ExercisePlanService : IExercisePlanService
{
    private readonly HttpClient _httpClient;

    public ExercisePlanService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PlanGenerationResponse> GeneratePlanAsync(ExercisePlanRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/plans/generate", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<PlanGenerationResponse>();
                return result ?? new PlanGenerationResponse { Success = false, Message = "Failed to parse response" };
            }

            return new PlanGenerationResponse
            {
                Success = false,
                Message = $"Error: {response.StatusCode}"
            };
        }
        catch (Exception ex)
        {
            return new PlanGenerationResponse
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    public async Task<ExercisePlan?> GetPlanAsync(string id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ExercisePlan>($"/api/plans/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<ExercisePlan>> GetAllPlansAsync()
    {
        try
        {
            var plans = await _httpClient.GetFromJsonAsync<List<ExercisePlan>>("/api/plans");
            return plans ?? new List<ExercisePlan>();
        }
        catch
        {
            return new List<ExercisePlan>();
        }
    }

    public async Task<bool> DeletePlanAsync(string id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/plans/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
