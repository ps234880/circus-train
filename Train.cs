using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train
{
    internal class Train
    {
        private const int MaxExperimentalWagons = 4;
        private List<Wagon> _wagons = new List<Wagon>();

        public List<Wagon> Wagons
        {
            get { return _wagons; }
        }

        public bool AddWagon(Wagon wagon)
        {
            if (wagon is ExperimentalWagon)
            {
                int count = 0;

                foreach (Wagon existingWagon in _wagons)
                {
                    if (existingWagon is ExperimentalWagon)
                    {
                        count++;
                    }
                }

                if (count >= MaxExperimentalWagons)
                {
                    return false;
                }
            }

            _wagons.Add(wagon);
            return true;
        }

        public void AddAnimal(Animal animal)
        {
            foreach (Wagon wagon in Wagons)
            {
                if (wagon.AddAnimal(animal))
                {
                    return;
                }
            }

            if (CanAddExperimentalWagon())
            {
                Wagon experimentalWagon = new ExperimentalWagon();

                if (experimentalWagon.AddAnimal(animal))
                {
                    AddWagon(experimentalWagon);
                    return;
                }
            }

            Wagon standardWagon = new StandardWagon();

            if (standardWagon.AddAnimal(animal))
            {
                AddWagon(standardWagon);
            }
        }

        private bool CanAddExperimentalWagon()
        {
            int experimentalCount = 0;

            foreach (Wagon wagon in Wagons)
            {
                if (wagon is ExperimentalWagon)
                {
                    experimentalCount++;
                }
            }

            return experimentalCount < 4;
        }

        public override string ToString()
        {
            string result = "";

            for (int i = 0; i < Wagons.Count; i++)
            {
                result += $"Wagon {i + 1}\n";
                result += Wagons[i].ToString();
                result += "\n";
            }

            return result;
        }
    }
}
