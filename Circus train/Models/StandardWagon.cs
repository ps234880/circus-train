
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Models
{
    public class StandardWagon : Wagon
    {
        private const int MaxWagonCapacity = 10;

        public override bool CanFitAnimal(Animal animal)
        {
            int totalPoints = 0;

            foreach (Animal existingAnimal in Animals)
            {
                // telt punten op van de animals in de wagon
                totalPoints += (int)existingAnimal.Size;
            }

            return totalPoints + (int)animal.Size <= MaxWagonCapacity;
        }

        public override bool IsAnimalDietAllowed(Animal animal)
        {
            foreach (Animal existingAnimal in Animals)
            {
                // kijkt of de animals elkaar opeten
                if (animal.Eats(existingAnimal) || existingAnimal.Eats(animal))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
