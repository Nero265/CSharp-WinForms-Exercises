using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vozila
{
    internal class Kamion : IVozilo
    {
        private string naziv;
        private int serijski;
        private float maxBrzina;
        private float  nosivost;

        public string Naziv { get { return naziv; } }

        public int SerijskiBroj {  get { return serijski; } }

        public float MaksimalnaBrzina { get { return maxBrzina; } }

        public Kamion() { }

        public Kamion(string naziv, int serijski, float maxBrzina, float nosivost)
        {
            this.naziv = naziv;
            this.serijski = serijski;
            this.maxBrzina = maxBrzina;
            if (maxBrzina < 60 || maxBrzina > 130) throw new Exception("Brzina nije u opsegu za kamion");
            this.nosivost = nosivost;
        }

        public void Sacuvaj(StreamWriter sw)
        {
            sw.WriteLine(this.naziv);
            sw.WriteLine(this.serijski);
            sw.WriteLine(this.maxBrzina);
            sw.WriteLine(this.nosivost);
        }

        public void Ucitaj(StreamReader sr)
        {
            this.naziv = sr.ReadLine();
            this.serijski = int.Parse(sr.ReadLine());
            this.maxBrzina = float.Parse(sr.ReadLine());
            this.nosivost = float.Parse(sr.ReadLine());

            if (maxBrzina < 60 || maxBrzina > 130) throw new Exception("Brzina nije u opsegu za kamion");
        }

        public void UpozorenjeNosivost(float limit)
        {
            if (this.nosivost > limit)
            {
                Console.WriteLine("Kamion : " + this.naziv + " je prekoracio nosivost");
            }
        }
    }
}
