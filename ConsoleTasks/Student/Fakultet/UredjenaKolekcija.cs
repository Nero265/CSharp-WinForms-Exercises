using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fakultet
{
    class UredjenaKolekcija : Kolekcija, Uredjivac
    {
        private Smer smer;

        public UredjenaKolekcija(int maxBroj) :base(maxBroj)
        {
            smer = Smer.Neuredjeno;
        }

        public void Uredi(Smer smer)
        {
            if (smer != Smer.Neuredjeno)
            {
                for (int i = 0; i < trenutniBroj - 1; i++)
                {
                    int ind = i;
                    for (int j = i + 1; j < trenutniBroj; j++)
                    {
                        if (smer == Smer.Rastuci && niz[ind] > niz[j] || smer == Smer.Opadajuci && niz[ind] < niz[j])
                            ind = j;
                    }
                    if (ind != i)
                    {
                        Student pom = niz[ind];
                        niz[ind] = niz[i];
                        niz[i] = pom;
                    }
                }
                this.smer = smer;
            }
        }
    }
}
