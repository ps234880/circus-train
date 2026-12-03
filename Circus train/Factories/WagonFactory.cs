using Circus_train.Interfaces;
using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Factories
{
    public class WagonFactory : IWagonFactory
    {
        public Wagon CreateExperimentalWagon()
        {
            return new ExperimentalWagon();
        }

        public Wagon CreateStandardWagon()
        {
            return new StandardWagon();
        }
    }
}
