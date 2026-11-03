using Circus_train;
using Circus_train.Models;

Train train = new Train();
List<Animal> animals =
[
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Herbivore, Size.Big),
    new Animal(Diet.Herbivore, Size.Medium),
    new Animal(Diet.Carnivore, Size.Small),
    new Animal(Diet.Carnivore, Size.Small),
    new Animal(Diet.Herbivore, Size.Small),
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Herbivore, Size.Big),
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Herbivore, Size.Big),
    new Animal(Diet.Herbivore, Size.Medium),
    new Animal(Diet.Carnivore, Size.Small),
    new Animal(Diet.Carnivore, Size.Small),
    new Animal(Diet.Herbivore, Size.Small),
    new Animal(Diet.Herbivore, Size.Big),
    new Animal(Diet.Herbivore, Size.Medium),
    new Animal(Diet.Carnivore, Size.Small),
    new Animal(Diet.Carnivore, Size.Small),
    new Animal(Diet.Herbivore, Size.Small),
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Carnivore, Size.Big),
    new Animal(Diet.Herbivore, Size.Big),
];

foreach (Animal animal in animals)
{
    train.AddAnimalInWagon(animal);
}

Console.WriteLine(train);

//train.Wagons.Clear();
//train.Wagons =  new List<Wagon>();

// how to protect a collection from modifying