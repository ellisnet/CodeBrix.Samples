using CodeBrix.TestMocks.Mocking;
using SilverAssertions;
using Xunit;

namespace PolyHavenBrowser.Rendering.Tests;

/// <summary>
/// Tests demonstrating how app code that consumes <see cref="IModelLoader"/> can be tested
/// offline with CodeBrix.TestMocks. The same for the OpenGL renderer's <c>IModelSceneRenderer</c>
/// is in <c>Gl/MockedModelSceneRendererTests.cs</c>, which is disabled for now with that renderer.
/// </summary>
public class MockedRenderingTests
{
    [Fact]
    public void mocked_loader_returns_a_canned_model()
    {
        //Arrange
        var model = TestAssets.BuildTriangleModel();
        var mock = new Mock<IModelLoader>();
        mock.Setup(l => l.LoadFile("/downloads/potted_plant_01.glb")).Returns(model);

        //Act
        var loaded = mock.Object.LoadFile("/downloads/potted_plant_01.glb");

        //Assert
        loaded.Should().BeSameAs(model);
        mock.Verify(l => l.LoadFile(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void mocked_loader_can_simulate_a_corrupt_file()
    {
        //Arrange
        var mock = new Mock<IModelLoader>();
        mock.Setup(l => l.Load(It.IsAny<Stream>()))
            .Throws(new InvalidDataException("corrupt"));

        //Act
        var act = () => mock.Object.Load(new MemoryStream([1, 2, 3]));

        //Assert
        act.Should().Throw<InvalidDataException>();
    }
}
