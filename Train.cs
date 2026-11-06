using Circus_train.Interfaces;
using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train
{
    public class Train
    {
        private const int MaxExperimentalWagons = 4;
        // dit is niet instance maar een lege lijst van wagons
        private readonly List<IWagon> _wagons = new List<IWagon>();
        private readonly IWagonFactory _wagonFactory;
        
        public IReadOnlyList<IWagon> Wagons
        {
            get
            {
                return _wagons.AsReadOnly();
            }
        }

        public Train(IWagonFactory wagonFactory)
        {
            _wagonFactory = wagonFactory;
        }
 
        public void AddAnimals(List<Animal> animals)
        {
            foreach (Animal animal in animals)
            {
                AddAnimal(animal);
            }
        }

        // voegt wagon in trein
        public bool AddWagon(IWagon wagon)
        {
            if (wagon is ExperimentalWagon && !CanAddExperimentalWagon())
                return false;

            // voegt wagon toe aan de trein lijst van wagons
            _wagons.Add(wagon);
            return true;
        }

        //voegt animal in passende wagon
        public void AddAnimal(Animal animal)
        {
            // probeert eerst de bestaande wagons om te kijken of er een passende wagon is
            foreach (IWagon wagon in _wagons)
            {
                // probeert het dier toe te voegen aan de huidige wagon
                if (wagon.TryAddAnimal(animal))
                    return;
            }

            if (CanAddExperimentalWagon())
            {
                IWagon experimentalWagon = _wagonFactory.CreateExperimentalWagon();

                // checkt of het dier in de nieuwe experimental wagon past en mag
                if (experimentalWagon.TryAddAnimal(animal))
                {
                    // voegt de experimental wagon toe aan de trein
                    AddWagon(experimentalWagon);
                    return;
                }
            }

            IWagon standardWagon = _wagonFactory.CreateStandardWagon();

            // checkt of het dier in de nieuwe standard wagon past en mag
            if (standardWagon.TryAddAnimal(animal))
            {
                // voegt de standard wagon toe aan de trein
                AddWagon(standardWagon);
            }
        }

        private bool CanAddExperimentalWagon()
        {
            int count = 0;

            foreach (IWagon wagon in _wagons)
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

            for (int i = 0; i < _wagons.Count; i++)
            {
                result += $"Wagon {i + 1}\n";
                result += _wagons[i].ToString();
                result += "\n";
            }

            return result;
        }
    }
}
