using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vozila
{
    public interface IVozilo
    {
        void Ucitaj(StreamReader sr);

        void Sacuvaj(StreamWriter sw);

        string Naziv
        {
            get;
        }

        int SerijskiBroj { get; }

        float MaksimalnaBrzina { get; }
    }
}
