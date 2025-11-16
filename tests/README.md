# AI Physio Planner - Test Suite

This directory contains comprehensive unit and integration tests for the AI Physio Planner application.

## Test Projects

### AIPhysioPlanner.Backend.Test
Unit and integration tests for the backend API.

**Test Categories:**
- **Models Tests**: Validation and property tests for data models
- **Services Tests**: Unit tests for service layer with mocked dependencies
- **Integration Tests**: End-to-end API endpoint tests

**Key Test Files:**
- `Models/ExercisePlanTests.cs` - Tests for ExercisePlan model
- `Models/ExerciseTests.cs` - Tests for Exercise model
- `Services/PdfGeneratorServiceTests.cs` - PDF generation service tests
- `Integration/ApiEndpointsTests.cs` - API endpoint integration tests

### AIPhysioPlanner.Frontend.Test
Unit tests for the Blazor WebAssembly frontend.

**Test Categories:**
- **Pages Tests**: Component rendering and behavior tests
- **Models Tests**: Frontend model validation tests

**Key Test Files:**
- `Pages/HomePageTests.cs` - Home page component tests
- `Models/ExercisePlanTests.cs` - Frontend model tests

## Running the Tests

### Run All Tests
```bash
cd tests
dotnet test
```

### Run Backend Tests Only
```bash
dotnet test AIPhysioPlanner.Backend.Test/AIPhysioPlanner.Backend.Test.csproj
```

### Run Frontend Tests Only
```bash
dotnet test AIPhysioPlanner.Frontend.Test/AIPhysioPlanner.Frontend.Test.csproj
```

### Run with Detailed Output
```bash
dotnet test --verbosity detailed
```

### Run with Code Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Run Specific Test
```bash
dotnet test --filter "FullyQualifiedName~ExercisePlanTests"
```

## Test Frameworks and Libraries

- **xUnit**: Test framework
- **FluentAssertions**: Fluent assertion library for more readable tests
- **Moq**: Mocking framework for unit tests
- **bUnit**: Testing library for Blazor components
- **Microsoft.AspNetCore.Mvc.Testing**: Integration testing for ASP.NET Core

## Test Structure

### Unit Tests
Unit tests focus on testing individual components in isolation:
- Models: Property validation, initialization
- Services: Business logic with mocked dependencies

### Integration Tests
Integration tests verify the entire request/response pipeline:
- API endpoints
- Request validation
- Response formatting
- Error handling

### Component Tests
Blazor component tests verify UI rendering and user interactions:
- Component markup
- User interactions
- State management

## Writing New Tests

### Model Test Example
```csharp
[Fact]
public void Model_Property_ShouldBehaveAsExpected()
{
    // Arrange
    var model = new MyModel();

    // Act
    model.Property = "value";

    // Assert
    model.Property.Should().Be("value");
}
```

### Service Test Example
```csharp
[Fact]
public async Task Service_Method_ShouldReturnExpectedResult()
{
    // Arrange
    var mockDependency = new Mock<IDependency>();
    var service = new MyService(mockDependency.Object);

    // Act
    var result = await service.MethodAsync();

    // Assert
    result.Should().NotBeNull();
}
```

### Integration Test Example
```csharp
[Fact]
public async Task ApiEndpoint_WithValidRequest_ShouldReturn200()
{
    // Arrange
    var request = new MyRequest { Data = "test" };

    // Act
    var response = await _client.PostAsJsonAsync("/api/endpoint", request);

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.OK);
}
```

### Component Test Example
```csharp
[Fact]
public void Component_ShouldRenderCorrectly()
{
    // Act
    var cut = RenderComponent<MyComponent>();

    // Assert
    cut.Markup.Should().Contain("Expected Text");
}
```

## Test Coverage

Current test coverage includes:
- ✅ Data models (Exercise, ExercisePlan)
- ✅ PDF generation service
- ✅ API health check endpoint
- ✅ API CRUD endpoints (GET, POST, DELETE)
- ✅ Frontend page components
- ✅ Frontend models

## Continuous Integration

These tests are designed to run in CI/CD pipelines. They can be executed in:
- GitHub Actions
- Azure Pipelines
- GitLab CI
- Any CI system that supports .NET

## Notes

- **Integration tests** may require Azure service mocking for full coverage
- **PDF generation tests** verify PDF structure and content
- **API tests** use `WebApplicationFactory` for in-memory testing
- **Frontend tests** use bUnit for Blazor component testing

## Troubleshooting

### Tests Fail with "Program class not accessible"
Ensure `public partial class Program { }` is added at the end of `Program.cs`

### Frontend Tests Fail
Ensure all NuGet packages are restored:
```bash
dotnet restore
```

### Integration Tests Timeout
Increase timeout in test configuration or check for blocking operations

## Contributing

When adding new features:
1. Write tests first (TDD approach recommended)
2. Ensure all existing tests pass
3. Aim for >80% code coverage
4. Add integration tests for new endpoints
5. Update this README if adding new test categories

## Resources

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions Documentation](https://fluentassertions.com/)
- [bUnit Documentation](https://bunit.dev/)
- [ASP.NET Core Testing](https://learn.microsoft.com/en-us/aspnet/core/test/)
