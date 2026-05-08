using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fakultet
{
    interface Uredjivac
    {
        void Uredi(Smer uredjenje);
    }

    public enum Smer
    {
        Neuredjeno,
        Rastuci,
        Opadajuci
    }
}
