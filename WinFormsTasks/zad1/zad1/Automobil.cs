using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zad1
{
    public enum Gorivo
    {
        Benzin,
        Dizel,
        Gas
    }
    internal class Automobil
    {
        #region Atributes

        private String _proizvodjac;
        private String _model;
        private double _zapremina;
        private DateTime _proizvodnja;
        private Gorivo _gorivo;
        private bool _imaAtest;

        #endregion

        #region Properties

        public String Proizvodjac
        {
            get { return _proizvodjac; }
            set { _proizvodjac = value; }
        }

        public String Model
        {
            get { return _model; }
            set { _model = value; }
        }

        public double Zapremina
        {
            get { return _zapremina; }
            set { _zapremina = value; }
        }

        public DateTime DatumProizvodnje
        {
            get { return _proizvodnja; }
            set { _proizvodnja = value; }
        }

        public Gorivo Gorivo
        {
            get { return _gorivo; }
            set { _gorivo = value; }
        }

        public bool Atest
        {
            get { return _imaAtest; }
            set { _imaAtest = value; }
        }

        #endregion

        #region Methods

        public Automobil(String proizvodjac, String model, double zapremina, DateTime proizvodnja, Gorivo gorivo, bool imaAtest)
        {
            _proizvodjac = proizvodjac;
            _model = model;
            _zapremina = zapremina;
            _proizvodnja = proizvodnja;
            _gorivo = gorivo;
            _imaAtest = imaAtest;
        }

        public Automobil()
        {

        }

        public static void snimi(StreamWriter sw, List<Automobil> lista)
        {
            foreach(Automobil auto in lista)
            {
                sw.WriteLine(auto.Proizvodjac);
                sw.WriteLine(auto.Model);
                sw.WriteLine(auto.Zapremina);
                sw.WriteLine(auto.DatumProizvodnje.ToString());
                sw.WriteLine(auto.Gorivo);
                sw.WriteLine(auto.Atest);
            }
        }

        public override string ToString()
        {
            string opis = this._proizvodjac + " " + _model + " " + this.Zapremina + " " + _gorivo;
            if (_gorivo == Gorivo.Gas && _imaAtest)
                opis += "(ima atest)";
            opis += " " + _proizvodnja.ToString("MM/dd/yyyy");
            return opis;
        }

        #endregion
    }
}
