using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vozila
{
    internal class Automobil : IVozilo
    {
        private int brojMesta;
        private float brzina;
        private string naziv;
        private int serijski;

        public string Naziv
        {
            get
            {
                return naziv;
            }
        }

        public int SerijskiBroj
        {
            get
            {
                return serijski;
            }
        }

        public float MaksimalnaBrzina
        {
            get
            {
                return brzina;
            }
        }

        public Automobil()
        {

        }

        public Automobil(string naziv, int serijski, float maxbrzina, int brojMesta)
        {
            this.naziv = naziv;
            this.serijski = serijski;
            this.brzina = maxbrzina;
            this.brojMesta = brojMesta;

            if (maxbrzina > 250 || maxbrzina < 90) throw new Exception("Nije u opsegu max brzina");
        }

        public void Sacuvaj(StreamWriter sw)
        {
            sw.WriteLine(this.naziv);
            sw.WriteLine(this.serijski);
            sw.WriteLine(this.brzina);
            sw.WriteLine(this.brojMesta);
        }

        public void Ucitaj(StreamReader sr)
        {
            this.naziv = sr.ReadLine();
            this.serijski = int.Parse(sr.ReadLine());
            this.brzina = float.Parse(sr.ReadLine());
            this.brojMesta = int.Parse(sr.ReadLine());

            if (brzina > 250 || brzina < 90) throw new Exception("Nije u opsegu max brzina");
        }
    }
}
