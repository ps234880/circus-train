using Circus_train.Interfaces;
using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Factories
{
    public class WagonFactory : IWagonFactory
    {
        public IWagon CreateExperimentalWagon()
        {
            return new ExperimentalWagon();
        }

        public IWagon CreateStandardWagon()
        {
            return new StandardWagon();
        }
    }
}
