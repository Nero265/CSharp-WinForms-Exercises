using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Filmovi
{
    public enum Zanr
    {
        Drama,
        Ratni,
        Horor,
        Bajka
    }
     public class Film
    {
        #region Atributes

        private string _naslov;
        private string _reditelj;
        private double _ocena;
        private DateTime _datum;
        private Zanr _zanr;
        private int _min;

        #endregion

        #region Properties

        public string Naslov
        {
            get { return _naslov; }
            set { _naslov = value; }
        }

        public string Reditelj
        {
            get { return _reditelj; }
            set { _reditelj = value; }
        }

        public double Ocena
        {
            get { return _ocena; }
            set { _ocena = value; }
        }

        public DateTime Datum
        {
            get { return _datum; }
            set { _datum = value; }
        }

        public Zanr Zanr
        {
            get { return _zanr; }
            set { _zanr = value; }
        }

        public int MinimalniUzrast
        {
            get { return _min; }
            set { _min = value; }
        }

        #endregion

        #region Constructor

        public Film() {  }

        #endregion

        public override string ToString()
        {
            string opis = _naslov + " by " + _reditelj + ", " + _ocena + ", " + _zanr.ToString();
            opis += (_zanr == Zanr.Bajka ? ", " : "(prikladan za starije od " + _min + "), ");
            opis += _datum.ToString("MM/dd/yyyy");
            return opis;
        }
    }
}
