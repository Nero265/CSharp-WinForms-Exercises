using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vozila
{
    public enum TipVozila
    {
        Automobil, 
        Kamion
    }

    internal class Put
    {
        private int brojVozila;
        private IVozilo[] niz;
        private float ogranicenjeBrzine;
        private float duzina;

        private int trenutniBroj;

        public event UpozorenejNosivost DogadjajUpozorenje;

        public Put()
        {
            ogranicenjeBrzine = duzina = brojVozila = 0;
        }

        public Put(int maxBrojVozila, float ogranicenje, float duzina)
        {
            brojVozila = maxBrojVozila;
            trenutniBroj = 0;
            ogranicenjeBrzine = ogranicenje;
            this.duzina = duzina;

            niz = new IVozilo[brojVozila];
        }

        public void Dodaj(IVozilo v)
        {
            if (trenutniBroj == brojVozila)
            {
                throw new Exception("Nema vise mesta");
            }

            this.niz[trenutniBroj++] = v;

            if (v is Kamion)
                this.DogadjajUpozorenje += ((Kamion)v).UpozorenjeNosivost;
        }

        public void Ucitaj(string fajl)
        {
            using (StreamReader sr = new StreamReader(fajl))
            {
                this.niz = new IVozilo[int.Parse(sr.ReadLine())];
                this.trenutniBroj = int.Parse(sr.ReadLine());
                this.ogranicenjeBrzine = float.Parse(sr.ReadLine());
                this.duzina = float.Parse(sr.ReadLine());

                for (int i = 0; i < trenutniBroj; i++)
                {
                    TipVozila tip = (TipVozila)int.Parse(sr.ReadLine());

                    if (tip == TipVozila.Automobil) niz[i] = new Automobil();
                    else niz[i] = new Kamion();

                    niz[i].Ucitaj(sr);

                    if (tip == TipVozila.Kamion)
                        this.DogadjajUpozorenje += ((Kamion)niz[i]).UpozorenjeNosivost;
                }
            }
        }

        public void Sacuvaj(string fajl)
        {
            using (StreamWriter sw = new StreamWriter(fajl))
            {
                sw.WriteLine(this.niz.Length);
                sw.WriteLine(this.trenutniBroj);
                sw.WriteLine(this.ogranicenjeBrzine);
                sw.WriteLine(this.duzina);

                for (int i = 0; i < trenutniBroj; i++)
                {
                    TipVozila tip;
                    if (niz[i].GetType() == typeof(Automobil))
                        tip = TipVozila.Automobil;
                    else
                        tip = TipVozila.Kamion;

                    sw.WriteLine((int)tip);
                    niz[i].Sacuvaj(sw);
                }
            }
        }

        public void UpozoriVozila(float limit)
        {
            if (DogadjajUpozorenje != null)
                DogadjajUpozorenje(limit);
        }

        public void IzbaciVozilo(int pozicija)
        {
            if (pozicija >= 0 && pozicija < trenutniBroj)
            {
                if (niz[pozicija] is Kamion)
                {
                    this.DogadjajUpozorenje -= ((Kamion)niz[pozicija]).UpozorenjeNosivost;
                }

                for (int i = pozicija; i < trenutniBroj - 1; i++)
                    niz[i] = niz[i + 1];

                trenutniBroj--;
            }
        }

        public void IzbaciVoziloUPrekrsaju(float dozvoljeno)
        {
            Random rand = new Random();
            int i = 0;

            while (i  <= trenutniBroj)
            {
                float prosecnaBrzina = (float)(niz[i].MaksimalnaBrzina * rand.NextDouble());
                float potrebno = duzina / prosecnaBrzina;
                if (potrebno > dozvoljeno || prosecnaBrzina > ogranicenjeBrzine)
                {
                    Console.WriteLine("Izbacuje se vozilo " + niz[i].Naziv + " sa pozicije " + i + " prosecne brzine " + prosecnaBrzina
                        + "     potrebno vreme " + potrebno);
                    IzbaciVozilo(i);
                }
                else
                {
                    i++;
                }
            }
        }
    }
}
