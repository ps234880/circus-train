using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Models
{
    internal class ExperimentalWagon : Wagon
    {
        private const int MaxAnimals = 2;

        public override bool CanFitAnimal(Animal animal)
        {
            return Animals.Count < MaxAnimals
                && animal.size != Size.Big
                && CanAddAnimal(animal);
        }

        public override bool CanAddAnimal(Animal animal)
        {
            if (Animals.Count == 0)
            {
                return true;
            }

            // Check the animal already inside
            Animal existingAnimal = Animals[0];

            if (animal.diet == Diet.Herbivore &&
                existingAnimal.diet == Diet.Herbivore)
            {
                return false;
            }

            return true;
        }
    }
}
