
using Circus_train.Factories;
using Circus_train.Models;

namespace CircusTrain.Tests;

[TestClass]
public class WagonFactoryTests
{
    [TestMethod]
    public void CreateStandardWagon_CreatesStandardWagon_ReturnsStandardWagon()
    {
        // Arrange
        WagonFactory factory = new WagonFactory();

        // Act
        Wagon wagon = factory.CreateStandardWagon();

        // Assert
        Assert.IsInstanceOfType<StandardWagon>(wagon);
    }

    [TestMethod]
    public void CreateExperimentalWagon_CreatesExperimentalWagon_ReturnsExperimentalWagon()
    {
        // Arrange
        WagonFactory factory = new WagonFactory();

        // Act
        Wagon wagon = factory.CreateExperimentalWagon();

        // Assert
        Assert.IsInstanceOfType<ExperimentalWagon>(wagon);
    }
}
