using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Models
{
    internal class ExperimentalWagon : Wagon
    {
        private const int AnimalCapacity = 2;

        public override bool CanAddAnimal(Animal animal)
        {
            if (Animals.Count >= AnimalCapacity)
            {
                return false;
            }
            // Only small and medium animals are allowed
            if (animal.size == Size.Big)
            {
                return false;
            }

            // Maximum of 2 animals per experimental wagon
            if (Animals.Count >= 2)
            {
                return false;
            }

            // An empty wagon can accept a small or medium animal
            if (Animals.Count == 0)
            {
                return true;
            }

            // Check the animal already inside
            Animal existingAnimal = Animals[0];

            // Two herbivores cannot share this wagon
            if (animal.diet == Diet.Herbivore &&
                existingAnimal.diet == Diet.Herbivore)
            {
                return false;
            }

            return true;
        }
    }
}
