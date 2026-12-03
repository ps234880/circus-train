using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Circus_train.Models
{
    public class Animal
    {
        public Diet Diet { get; }
        public Size Size { get; }

        public Animal(Diet diet, Size size)
        {
            this.Diet = diet;
            this.Size = size;
        }

        public bool Eats(Animal animal)
        {
            return Diet == Diet.Carnivore && animal.Size <= Size;
        }

        public override string ToString()
        {
            return $"{Size} {Diet} {(int)Size}";
        }
    }
}