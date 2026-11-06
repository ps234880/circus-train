using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Factories
{
    public class AnimalFactory
    {
        public List<Animal> CreateAnimals(int amount, Diet diet, Size size)
        {
            List<Animal> animals = new List<Animal>();

            for (int i = 0; i < amount; i++)
            {
                animals.Add(new Animal(diet, size));
            }

            return animals;
        }
    }
}
