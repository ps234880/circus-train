using Circus_train.Interfaces;
using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Circus_train
{
    public class Train
    {
        private const int MaxExperimentalWagons = 4;
        // met de get kan je het oproepen door  .
        public List<IWagon> Wagons { get; } = new List<IWagon>();

        // voegt wagon in trein
        public bool AddWagon(Wagon wagon)
        {
            if (wagon is not ExperimentalWagon || CanAddExperimentalWagon())
            {
                Wagons.Add(wagon);
                return true;
            }

            return false;
        }

        //voegt animal in passende wagon
        public void AddAnimalInWagon(Animal animal)
        {
            // Try existing wagons first
            foreach (Wagon wagon in Wagons)
            {
                if (wagon.AddAnimal(animal))
                    return;
            }

            if (CanAddExperimentalWagon())
            {
                // create experimental wagon instance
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
            int count = 0;

            foreach (Wagon wagon in Wagons)
            {
                if (wagon is ExperimentalWagon)
                    count++;
            }
            // true als count lager is dan de max
            return count < MaxExperimentalWagons;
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
