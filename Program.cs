using Circus_train.Models;
using static Circus_train.Models.Animal;

List<Animal> animals = new List<Animal>();
List<Wagon> wagons = new List<Wagon>();

//Animal animal1 = new Animal(Diet.Carnivore, Size.Big);
//Animal animal2 = new Animal(Diet.Carnivore, Size.Medium);
//Animal animal3 = new Animal(Diet.Carnivore, Size.Small);

//animals.Add(animal1);
//animals.Add(animal2);
//animals.Add(animal3);

animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Carnivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Big));
animals.Add(new Animal(Diet.Herbivore, Size.Medium));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Carnivore, Size.Small));
animals.Add(new Animal(Diet.Herbivore, Size.Small));


//wagon.Animals.Add(animal1);
//wagon.Animals.Add(animal2);
//wagon.Animals.Add(animal3);

//foreach (Animal animal in wagon.Animals)
//{
//    Console.WriteLine($"Wagon 1\nDiet: {animal.diet}, Size: {animal.size}, Point: {(int)animal.size}");
//}

Wagon sharedWagon = new Wagon();
foreach (Animal animal in animals)
{
    if (animal.BigCarnivore())
    {
        Wagon wagon = new Wagon();
        wagon.Animals.Add(animal);
        wagons.Add(wagon);
    }
    else
    {
        sharedWagon.Animals.Add(animal);
    }
}
wagons.Add(sharedWagon);


for (int i = 0; i < wagons.Count; i++)
{
    Console.WriteLine($"Wagon {i + 1}");
    foreach (Animal animal in wagons[i].Animals)
    {
        Console.WriteLine($"{animal.diet} {animal.size} {(int)animal.size}");
    }
}