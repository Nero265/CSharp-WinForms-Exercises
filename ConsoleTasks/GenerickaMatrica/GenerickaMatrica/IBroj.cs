using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerickaMatrica
{
    internal interface IBroj
    {
        IBroj Inkrement();
        IBroj Saberi(IBroj broj);

        IBroj Pomnozi(IBroj broj);

        IBroj Nula { get; }
    }
}
