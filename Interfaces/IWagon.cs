using Circus_train.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Circus_train.Interfaces
{
    public interface IWagon
    {
        bool CanAddAnimal(Animal animal);
        bool CanFitAnimal(Animal animal);
        bool TryAddAnimal(Animal animal);
    }
}
