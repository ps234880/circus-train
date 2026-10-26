using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Circus_train.Models
{
    internal abstract class Wagon
    {
        private List<Animal> _animals = new List<Animal>();

        public List<Animal> Animals
        {
            get { return _animals; }
        }

        public abstract bool CanAddAnimal(Animal animal);

        public abstract bool CanFitAnimal(Animal animal);

        public bool AddAnimal(Animal animal)
        {
            if (CanFitAnimal(animal))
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
