using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Interfaces
{
    public interface IWagonFactory
    {
        Wagon CreateStandardWagon();
        Wagon CreateExperimentalWagon();
    }
}
