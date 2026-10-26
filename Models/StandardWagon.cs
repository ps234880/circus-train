using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Models
{
    internal class StandardWagon: Wagon
    {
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
