
using Circus_train.Models;

namespace CircusTrain.Tests;

[TestClass]
public class ExperimentalWagonTests
{
    [TestMethod]
    [DataRow(Size.Small)]
    [DataRow(Size.Medium)]
    public void CanFitAnimal_AnimalSmallerThanBig_ReturnsTrue(Size Size)
    {
        // Arrange
        ExperimentalWagon wagon = new ExperimentalWagon();
        Animal animal = new Animal(Diet.Herbivore, Size);

        // Act
        bool result = wagon.CanFitAnimal(animal);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    [DataRow(Size.Big)]
    public void CanFitAnimal_AnimalIsBig_ReturnsFalse(Size Size)
    {
        // Arrange
        ExperimentalWagon wagon = new ExperimentalWagon();
        Animal animal = new Animal(Diet.Herbivore, Size);

        // Act
        bool result = wagon.CanFitAnimal(animal);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow(Diet.Herbivore)]
    [DataRow(Diet.Carnivore)]
    public void IsAnimalDietAllowed_ValidDiet_ReturnsTrue(Diet diet)
    {
        // Arrange
        ExperimentalWagon wagon = new ExperimentalWagon();
        Animal animal = new Animal(diet, Size.Small);

        // Act
        bool result = wagon.IsAnimalDietAllowed(animal);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsAnimalDietAllowed_InvalidDiet_ReturnsFalse()
    {
        // Arrange
        ExperimentalWagon wagon = new ExperimentalWagon();
        Animal animal = new Animal((Diet)3, Size.Small);

        // Act
        bool result = wagon.IsAnimalDietAllowed(animal);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow(0, true)]
    [DataRow(1, true)]
    [DataRow(2, false)]
    public void CanFitAnimal_AnimalCountWithinCapacity_ReturnsExpectedResult(int existingAnimalCount, bool expectedResult)
    {
        // Arrange
        ExperimentalWagon wagon = new ExperimentalWagon();

        for (int i = 0; i < existingAnimalCount; i++)
        {
            wagon.Animals.Add(new Animal(Diet.Herbivore, Size.Small));
        }

        Animal animal = new Animal(Diet.Herbivore, Size.Small);

        // Act
        bool result = wagon.CanFitAnimal(animal);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }
}
