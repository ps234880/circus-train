using Circus_train.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Models
{
    public class Train
    {
        private const int MaxExperimentalWagons = 4;
        // dit is niet instance maar een lege lijst van wagons
        private readonly List<Wagon> _wagons = new List<Wagon>();
        private readonly IWagonFactory _wagonFactory;

        // hierdoor kan ik niet meer Wagons.Clear of Wagons.Add doen
        public IReadOnlyList<Wagon> Wagons
        {
            get
            {
                return _wagons.AsReadOnly();
            }
        }
        
        // dependancy inversion
        public Train(IWagonFactory wagonFactory)
        {
            _wagonFactory = wagonFactory;
        }

        // without dependancy inversion
        //public Train()
        //{
        //    _wagonFactory = new WagonFactory();
        //}

        public void LoadAnimals(List<Animal> animals)
        {
            foreach (Animal animal in animals)
            {
                AddAnimal(animal);
            }
        }

        // probeert wagon toe te voegen in de trein
        public bool TryAddWagon(Wagon wagon)
        {
            if (wagon is ExperimentalWagon && !CanAddExperimentalWagon())
            {
                return false;
            }

            _wagons.Add(wagon);
            return true;
        }

        //voegt animal in passende wagon
        public void AddAnimal(Animal animal)
        {
            // probeert eerst de bestaande wagons om te kijken of er een passende wagon is
            foreach (Wagon wagon in Wagons)
            {
                // probeert het dier toe te voegen aan de huidige wagon
                if (wagon.TryAddAnimal(animal))
                {
                    return;
                }
            }

            if (CanAddExperimentalWagon())
            {
                Wagon experimentalWagon = _wagonFactory.CreateExperimentalWagon();

                // checkt of het dier in de nieuwe experimental wagon past en mag
                if (experimentalWagon.TryAddAnimal(animal))
                {
                    // voegt de experimental wagon toe aan de trein
                    TryAddWagon(experimentalWagon);
                    return;
                }
            }

            Wagon standardWagon = _wagonFactory.CreateStandardWagon();

            // checkt of het dier in de nieuwe standard wagon past en mag
            if (standardWagon.TryAddAnimal(animal))
            {
                // voegt de standard wagon toe aan de trein
                TryAddWagon(standardWagon);
            }
        }

        private bool CanAddExperimentalWagon()
        {
            int count = 0;

            foreach (Wagon wagon in Wagons)
            {
                if (wagon is ExperimentalWagon)
                {
                    count++;
                }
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
