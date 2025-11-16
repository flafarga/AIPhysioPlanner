using AIPhysioPlanner.Frontend.Pages;
using Bunit;
using FluentAssertions;
using Xunit;

namespace AIPhysioPlanner.Frontend.Test.Pages;

public class HomePageTests : TestContext
{
    [Fact]
    public void HomePage_ShouldRender()
    {
        // Act
        var cut = RenderComponent<Home>();

        // Assert
        cut.Should().NotBeNull();
        cut.Markup.Should().NotBeEmpty();
    }

    [Fact]
    public void HomePage_ShouldContainWelcomeMessage()
    {
        // Act
        var cut = RenderComponent<Home>();

        // Assert
        cut.Markup.Should().Contain("AI Physio Planner");
    }

    [Fact]
    public void HomePage_ShouldDisplayKeyFeatures()
    {
        // Act
        var cut = RenderComponent<Home>();

        // Assert
        cut.Markup.Should().Contain("Features");
    }

    [Fact]
    public void HomePage_ShouldHaveDisclaimer()
    {
        // Act
        var cut = RenderComponent<Home>();

        // Assert
        cut.Markup.Should().Contain("disclaimer");
    }
}
