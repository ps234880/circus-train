
using Circus_train.Models;

namespace CircusTrain.Tests;

[TestClass]
public class StandardWagonTests
{
    [TestMethod]
    [DataRow(Diet.Herbivore, Size.Small, Diet.Herbivore, Size.Big)]
    [DataRow(Diet.Herbivore, Size.Medium, Diet.Carnivore, Size.Small)]
    public void IsAnimalDietAllowed_CompatibleAnimals_ReturnsTrue(Diet existingDiet, Size existingSize, Diet newDiet, Size newSize)
    {
        // Arrange
        StandardWagon wagon = new StandardWagon();
        wagon.Animals.Add(new Animal(existingDiet, existingSize));
        Animal animal = new Animal(newDiet, newSize);

        // Act
        bool result = wagon.IsAnimalDietAllowed(animal);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    [DataRow(Diet.Carnivore, Size.Big, Diet.Herbivore, Size.Small)]
    [DataRow(Diet.Herbivore, Size.Small, Diet.Carnivore, Size.Big)]
    public void IsAnimalDietAllowed_IncompatibleAnimals_ReturnsFalse(Diet existingDiet, Size existingSize, Diet newDiet, Size newSize)
    {
        // Arrange
        StandardWagon wagon = new StandardWagon();
        wagon.Animals.Add(new Animal(existingDiet, existingSize));
        Animal animal = new Animal(newDiet, newSize);

        // Act
        bool result = wagon.IsAnimalDietAllowed(animal);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow(Size.Small, Size.Small, true)]
    [DataRow(Size.Big, Size.Big, false)]
    [DataRow(Size.Big, Size.Medium, false)]
    [DataRow(Size.Big, Size.Small, false)]
    [DataRow(Size.Medium, Size.Small, true)]
    public void CanFitAnimal_WithinOrOverCapacity_ReturnsExpectedResult(Size existingSize, Size newSize, bool expectedResult)
    {
        // Arrange
        StandardWagon wagon = new StandardWagon();

        wagon.Animals.Add(new Animal(Diet.Herbivore, existingSize));
        wagon.Animals.Add(new Animal(Diet.Herbivore, existingSize));

        Animal newAnimal = new Animal(Diet.Herbivore, newSize);

        // Act
        bool result = wagon.CanFitAnimal(newAnimal);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }
}
