using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proizvodi
{
    class ProizvodNaMerenje : Proizvod
    {
        private float cenaKg;
        private float masa;

        public ProizvodNaMerenje()
        {

        }

        public ProizvodNaMerenje(string naziv, int sifra, Status status, float cenaKg, float masa)
            : base(naziv, sifra, status)
        {
            this.cenaKg = cenaKg;
            this.masa = masa;
        }

        public override float Cena
        {
            get
            {
                return this.masa * this.cenaKg;
            }
        }

        public override void Upis(StreamWriter sw)
        {
            base.Upis(sw);
            sw.WriteLine(this.masa);
            sw.WriteLine(this.cenaKg);
        }

        public override void Citanje(StreamReader sr)
        {
            base.Citanje(sr);
            this.masa = float.Parse(sr.ReadLine());
            this.cenaKg = float.Parse(sr.ReadLine());
        }
    }
}
