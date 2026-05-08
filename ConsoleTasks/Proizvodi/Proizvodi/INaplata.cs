using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proizvodi
{
    internal interface INaplata
    {
        string Valuta { get; }

        float Cena { get; }

        float Limit { get; }
    }
}
