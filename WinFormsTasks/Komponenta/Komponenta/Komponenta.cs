using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Komponenta
{
    public enum Vrsta
    {
        Procesor,
        Memorija
    }
    internal class Komponenta
    {
        #region Atributes

        private String _proizvodjac;
        private String _naziv;
        private DateTime _datum;
        private double _cena;
        private Vrsta _vrsta;
        private double _takt;
        private double _kapacitet;

        #endregion

        #region Properties

        public String Proizvodjac
        {
            get { return _proizvodjac; }
            set { _proizvodjac = value; }
        }

        public String Naziv
        {
            get { return _naziv; }
            set { _naziv = value; }
        }

        public DateTime Datum
        {
            get { return _datum; }
            set { _datum = value; }
        }

        public double Cena
        {
            get { return _cena; }
            set { _cena = value; }
        }

        public Vrsta Vrsta
        {
            get { return _vrsta; }
            set { _vrsta = value; }
        }

        public double Takt
        {
            get { return _takt; }
            set { _takt = value; }
        }

        public double Kapacitet
        {
            get { return _kapacitet; }
            set { _kapacitet = value; }
        }

        #endregion

        #region Constructors

        public Komponenta()
        {
            //deffault ne treba nam drugo
        }

        #endregion

        #region

        public override string ToString()
        {
            string opis;
            opis = _vrsta.ToString() + ", " + _proizvodjac + ", " + _naziv + ", " +
               (_vrsta == Vrsta.Procesor ? _takt+"GHz, " : _kapacitet+"GB, ") + _datum.ToString("MM/dd/yyyy") + ", Cena:" + _cena;

            return opis;
        }

        #endregion
    }
}
