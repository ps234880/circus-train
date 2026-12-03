using Circus_train.Models;

namespace CircusTrain.Tests;

[TestClass]
public class AnimalTests
{
    [TestMethod]
    [DataRow(Diet.Carnivore, Size.Big, Size.Small)]
    [DataRow(Diet.Carnivore, Size.Medium, Size.Medium)]
    public void Eats_ValidCarnivoreAndPrey_ReturnsTrue(Diet diet, Size Size, Size preySize)
    {
        // Arrange
        Animal animal = new Animal(diet, Size);
        Animal prey = new Animal(Diet.Herbivore, preySize);

        // Act
        bool result = animal.Eats(prey);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    [DataRow(Diet.Herbivore, Size.Big, Size.Small)]
    [DataRow(Diet.Carnivore, Size.Small, Size.Big)]
    public void Eats_InvalidDietOrSize_ReturnsFalse(Diet diet, Size Size, Size preySize)
    {
        // Arrange
        Animal animal = new Animal(diet, Size);
        Animal prey = new Animal(Diet.Herbivore, preySize);

        // Act
        bool result = animal.Eats(prey);

        // Assert
        Assert.IsFalse(result);
    }
}
