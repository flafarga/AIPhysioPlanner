using AIPhysioPlanner.Backend.Models;
using Azure;
using Azure.AI.OpenAI;
using System.Text.Json;

namespace AIPhysioPlanner.Backend.Services;

public class AIExercisePlannerService : IAIExercisePlannerService
{
    private readonly OpenAIClient _openAIClient;
    private readonly string _deploymentName;
    private readonly ILogger<AIExercisePlannerService> _logger;

    public AIExercisePlannerService(
        OpenAIClient openAIClient,
        IConfiguration configuration,
        ILogger<AIExercisePlannerService> logger)
    {
        _openAIClient = openAIClient;
        _deploymentName = configuration["AzureOpenAI:DeploymentName"]
            ?? throw new InvalidOperationException("AzureOpenAI:DeploymentName not configured");
        _logger = logger;
    }

    public async Task<ExercisePlan> GenerateExercisePlanAsync(ExercisePlanRequest request)
    {
        try
        {
            var systemPrompt = @"You are an expert physiotherapist creating evidence-based mobility and stretching exercise plans.
Your responses must be safe, structured, and include clear medical disclaimers.

IMPORTANT SAFETY GUARDRAILS:
- Only suggest gentle mobility and stretching exercises
- Never recommend exercises for acute injuries or severe pain without medical clearance
- Always include appropriate cautions and contraindications
- Emphasize the importance of listening to their body and stopping if pain worsens
- Include a clear medical disclaimer

Generate a JSON response with the following structure:
{
  ""exercises"": [
    {
      ""name"": ""Exercise name"",
      ""description"": ""Clear step-by-step instructions"",
      ""dosage"": ""Sets, reps, or hold duration"",
      ""targetArea"": ""Body area targeted"",
      ""progression"": ""How to progress this exercise safely"",
      ""cautions"": ""Specific warnings or contraindications"",
      ""equipmentNeeded"": ""Equipment required or 'None'""
    }
  ],
  ""generalNotes"": ""Overall guidance for the routine, frequency, and when to seek professional help"",
  ""safetyDisclaimer"": ""Clear medical disclaimer""
}

Generate 4-6 exercises appropriate for the condition.";

            var userPrompt = $@"Create a personalized exercise plan for:
Pathology: {request.Pathology}
Pain Level: {request.PainLevel}
Mobility Level: {request.MobilityLevel}
Available Equipment: {request.AvailableEquipment}
{(string.IsNullOrEmpty(request.AdditionalNotes) ? "" : $"Additional Notes: {request.AdditionalNotes}")}

Ensure all exercises are safe and appropriate for this patient profile.";

            var chatCompletionsOptions = new ChatCompletionsOptions
            {
                DeploymentName = _deploymentName,
                Messages =
                {
                    new ChatRequestSystemMessage(systemPrompt),
                    new ChatRequestUserMessage(userPrompt)
                },
                Temperature = 0.7f,
                MaxTokens = 2000,
                ResponseFormat = ChatCompletionsResponseFormat.JsonObject
            };

            var response = await _openAIClient.GetChatCompletionsAsync(chatCompletionsOptions);
            var content = response.Value.Choices[0].Message.Content;

            _logger.LogInformation("AI Response received: {Content}", content);

            // Parse the JSON response
            var aiResponse = JsonSerializer.Deserialize<AIExerciseResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (aiResponse == null || aiResponse.Exercises == null || !aiResponse.Exercises.Any())
            {
                throw new InvalidOperationException("AI did not return valid exercise data");
            }

            // Create the exercise plan
            var plan = new ExercisePlan
            {
                Pathology = request.Pathology,
                PainLevel = request.PainLevel,
                MobilityLevel = request.MobilityLevel,
                Exercises = aiResponse.Exercises,
                GeneralNotes = aiResponse.GeneralNotes ?? "Perform these exercises daily or as tolerated. Stop if pain increases.",
                SafetyDisclaimer = aiResponse.SafetyDisclaimer ??
                    "MEDICAL DISCLAIMER: This exercise plan is for informational purposes only and does not constitute medical advice. " +
                    "Always consult with a qualified healthcare professional before starting any new exercise program, especially if you have existing medical conditions, injuries, or concerns. " +
                    "Stop immediately if you experience increased pain, dizziness, or discomfort."
            };

            return plan;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating exercise plan");
            throw;
        }
    }

    private class AIExerciseResponse
    {
        public List<Exercise> Exercises { get; set; } = new();
        public string GeneralNotes { get; set; } = string.Empty;
        public string SafetyDisclaimer { get; set; } = string.Empty;
    }
}
