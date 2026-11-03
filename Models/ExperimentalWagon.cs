using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Models
{
    public class ExperimentalWagon : Wagon
    {
        private const int MaxAnimals = 2;

        public override bool CanFitAnimal(Animal animal)
        {
            // max 2 animals en checkt de huidige animals
            return Animals.Count < MaxAnimals
                && animal.Size != Size.Big;
        }

        public override bool CanAddAnimal(Animal animal)
        {
            if (Animals.Count == 0)
            {
                return true;
            }

            // checkt the animal already inside
            Animal existingAnimal = Animals[0];

            // checkt de nieuwe en huidige animal die in de wagon zit
            if (animal.Diet == Diet.Herbivore && existingAnimal.Diet == Diet.Herbivore)
            {
                return false;
            }

            return true;
        }
    }
}
