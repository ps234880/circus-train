using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Circus_train.Models
{
    internal class Animal
    {
        public Diet diet { get; }
        public Size size { get; }

        public Animal(Diet diet, Size size)
        {
            this.diet = diet;
            this.size = size;
        }

        public bool Eats(Animal animal)
        {
            return diet == Diet.Carnivore && animal.size <= size;
        }

        public override string ToString()
        {
            return $"{size} {diet} {(int)size}";
        }
    }
}