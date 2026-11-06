using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Interfaces
{
    public interface IWagonFactory
    {
        IWagon CreateStandardWagon();
        IWagon CreateExperimentalWagon();
    }
}
