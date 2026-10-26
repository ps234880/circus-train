using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Models
{
    internal class StandardWagon : Wagon
    {
        private const int MaxWagonCapacity = 10;

        public override bool CanFitAnimal(Animal animal)
        {
            int totalPoints = 0;

            foreach (Animal existingAnimal in Animals)
            {
                totalPoints += (int)existingAnimal.size;
            }

            return totalPoints + (int)animal.size <= MaxWagonCapacity
                && CanAddAnimal(animal);
        }

        public override bool CanAddAnimal(Animal animal)
        {
            foreach (Animal existingAnimal in Animals)
            {
                if (animal.Eats(existingAnimal) ||
                    existingAnimal.Eats(animal))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
