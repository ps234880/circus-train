
using Circus_train.Factories;
using Circus_train.Models;

namespace CircusTrain.Tests;

[TestClass]
public class AnimalFactoryTests
{
    [TestMethod]
    [DataRow(1)]
    [DataRow(3)]
    [DataRow(5)]
    public void CreateAnimals_ValidAmount_ReturnsCorrectNumberOfAnimals(int amount)
    {
        // Arrange
        AnimalFactory factory = new AnimalFactory();

        // Act
        List<Animal> animals = factory.CreateAnimals(amount, Diet.Herbivore, Size.Small);

        // Assert
        Assert.HasCount(amount, animals);
    }

    [TestMethod]
    [DataRow(Diet.Herbivore, Size.Small)]
    [DataRow(Diet.Carnivore, Size.Medium)]
    [DataRow(Diet.Carnivore, Size.Big)]
    public void CreateAnimals_ValidDietAndSize_ReturnsCorrectAnimals(Diet diet, Size size)
    {
        // Arrange
        AnimalFactory factory = new AnimalFactory();

        // Act
        List<Animal> animals = factory.CreateAnimals(3, diet, size);

        // Assert
        foreach (Animal animal in animals)
        {
            Assert.AreEqual(diet, animal.Diet);
            Assert.AreEqual(size, animal.Size);
        }
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(-5)]
    public void CreateAnimals_ZeroOrNegativeAmount_ReturnsEmptyList(int amount)
    {
        // Arrange
        AnimalFactory factory = new AnimalFactory();

        // Act
        List<Animal> animals = factory.CreateAnimals(amount, Diet.Herbivore, Size.Small);

        // Assert
        Assert.IsEmpty(animals);
    }
}
