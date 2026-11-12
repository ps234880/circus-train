using Circus_train;
using Circus_train.Factories;
using Circus_train.Interfaces;
using Circus_train.Models;

AnimalFactory animalFactory = new AnimalFactory();
IWagonFactory wagonFactory = new WagonFactory();

List<Animal> animals = new List<Animal>();

// Create 5 big carnivores
animals.AddRange(animalFactory.CreateAnimals(5, Diet.Carnivore, Size.Big));

// Create 5 medium carnivores
animals.AddRange(animalFactory.CreateAnimals(5, Diet.Carnivore, Size.Medium));

// Create 5 small carnivores
animals.AddRange(animalFactory.CreateAnimals(5, Diet.Carnivore, Size.Small));

// Create 5 big herbivores
animals.AddRange(animalFactory.CreateAnimals(5, Diet.Herbivore, Size.Big));

// Create 5 medium herbivores
animals.AddRange(animalFactory.CreateAnimals(5, Diet.Herbivore, Size.Medium));

// Create 5 small herbivores
animals.AddRange(animalFactory.CreateAnimals(5, Diet.Herbivore, Size.Small));

Train train = new Train(wagonFactory);

// Create train and add animals
train.LoadAnimals(animals);

Console.WriteLine(train);