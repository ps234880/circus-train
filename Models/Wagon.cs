using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Circus_train.Models
{
    internal abstract class Wagon
    {
        private const int Capacity = 10;

        private List<Animal> _animals = new List<Animal>();

        public List<Animal> Animals
        {
            get { return _animals; }
        }

        public abstract bool CanAddAnimal(Animal animal);

        public bool CanFitAnimal(Animal animal)
        {
            int totalPoints = 0;

            foreach (Animal existingAnimal in Animals)
            {
                totalPoints += (int)existingAnimal.size;
            }

            return totalPoints + (int)animal.size <= Capacity
                && CanAddAnimal(animal);
        }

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
