using Circus_train;
using Circus_train.Models;

Train train = new Train();
List<Animal> animals = new List<Animal>();

animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Medium));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Herbivore, Size.Small));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Big));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Medium));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Herbivore, Size.Small));
animals.Add(new Animal(Diet.Herbivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Medium));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Herbivore, Size.Small));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Big));

foreach (Animal animal in animals)
{
    train.AddAnimal(animal);
}

Console.WriteLine(train);