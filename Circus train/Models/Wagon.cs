using Circus_train.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Circus_train.Models
{
    public abstract class Wagon
    {
        // stores animal in wagon met de get property zodat je Animals. kan doen
        public List<Animal> Animals { get; } = new List<Animal>();
        
        public abstract bool IsAnimalDietAllowed(Animal animal);

        public abstract bool CanFitAnimal(Animal animal);

        public bool TryAddAnimal(Animal animal)
        {
            // niet Solid Single. kan wel maar miss een probleem
            if (IsAnimalDietAllowed(animal) && CanFitAnimal(animal))
            {
                Animals.Add(animal);
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            string result = GetType().Name + "\n";

            foreach (Animal animal in Animals)
            {
                result += animal.ToString() + "\n";
            }

            return result;
        }
    }
}
