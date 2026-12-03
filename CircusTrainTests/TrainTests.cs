using Circus_train.Factories;
using Circus_train.Models;

namespace CircusTrain.Tests;

[TestClass]
public class TrainTests
{
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void TryAddWagon_WagonType_ReturnsExpectedResult(bool isExperimental)
    {
        // Arrange
        Train train = new Train(new WagonFactory());

        Wagon wagon;

        if (isExperimental)
        {
            wagon = new ExperimentalWagon();
        }
        else
        {
            wagon = new StandardWagon();
        }

        // Act
        bool result = train.TryAddWagon(wagon);

        // Assert
        Assert.IsTrue(result);
        Assert.HasCount(1, train.Wagons);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public void TryAddWagon_FourExperimentalWagons_ReturnsTrue(int amount)
    {
        // Arrange
        Train train = new Train(new WagonFactory());

        // Act
        for (int i = 0; i < amount; i++)
        {
            bool result = train.TryAddWagon(new ExperimentalWagon());
            Assert.IsTrue(result);
        }

        // Assert
        Assert.HasCount(amount, train.Wagons);
    }

    [TestMethod]
    public void TryAddWagon_FifthExperimentalWagon_ReturnsFalse()
    {
        // Arrange
        Train train = new Train(new WagonFactory());

        for (int i = 0; i < 4; i++)
        {
            train.TryAddWagon(new ExperimentalWagon());
        }

        // Act
        bool result = train.TryAddWagon(new ExperimentalWagon());

        // Assert
        Assert.IsFalse(result);
        Assert.HasCount(4, train.Wagons);
    }

    [TestMethod]
    [DataRow(Size.Small, true)]
    [DataRow(Size.Medium, true)]
    [DataRow(Size.Big, false)]
    public void AddAnimal_SizeDeterminesWagonType_ReturnsExpectedResult(Size Size, bool expectedExperimentalWagon)
    {
        // Arrange
        Train train = new Train(new WagonFactory());
        Animal animal = new Animal(Diet.Herbivore, Size);

        // Act
        train.AddAnimal(animal);

        // Assert
        Assert.HasCount(1, train.Wagons);
        Assert.AreEqual(expectedExperimentalWagon, train.Wagons[0] is ExperimentalWagon);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    public void LoadAnimals_AddsAnimalsToTrain(int amount)
    {
        // Arrange
        Train train = new Train(new WagonFactory());

        List<Animal> animals = new List<Animal>();

        for (int i = 0; i < amount; i++)
        {
            animals.Add(new Animal(Diet.Herbivore, Size.Small));
        }

        // Act
        train.LoadAnimals(animals);

        // Assert
        int totalAnimals = 0;

        foreach (Wagon wagon in train.Wagons)
        {
            totalAnimals += wagon.Animals.Count;
        }

        Assert.AreEqual(amount, totalAnimals);
    }

    [TestMethod]
    [DataRow(false, "StandardWagon")]
    [DataRow(true, "ExperimentalWagon")]
    public void ToString_ReturnsWagonInformation(bool isExperimental, string expected)
    {
        // Arrange
        Train train = new Train(new WagonFactory());

        Wagon wagon;

        if (isExperimental)
        {
            wagon = new ExperimentalWagon();
        }
        else
        {
            wagon = new StandardWagon();
        }

        train.TryAddWagon(wagon);

        // Act
        string result = train.ToString();

        // Assert
        Assert.Contains("Wagon 1", result);
        Assert.Contains(expected, result);
    }
}
