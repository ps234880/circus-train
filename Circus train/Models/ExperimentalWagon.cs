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
                && animal.Size < Size.Big;
        }

        public override bool IsAnimalDietAllowed(Animal animal)
        {
            return animal.Diet == Diet.Herbivore || animal.Diet == Diet.Carnivore;
        }
    }
}
