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

        public enum Diet // enums are standard private
        {
            Carnivore,
            Herbivore
        }

        public enum Size
        {
            Small = 1,
            Medium = 3,
            Big = 5
        }

        public Animal(Diet diet, Size size)
        {
            this.diet = diet;
            this.size = size;
        }

        public bool BigCarnivore()
        {
            return diet == Diet.Carnivore && size == Size.Big;
        }
    }
}
