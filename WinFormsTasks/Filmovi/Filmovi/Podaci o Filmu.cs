using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Filmovi
{
    public partial class Podaci_o_Filmu : Form
    {
        public Film Film { get; set; }
        public Podaci_o_Filmu()
        {
            InitializeComponent();
        }

        public Podaci_o_Filmu(Film film) : this()
        {
            this.Film = film;
            IzObjektaUKontrole(film);

        }

        private void IzObjektaUKontrole(Film film)
        {
            label2.Text = film.Naslov;
            label4.Text = film.Reditelj;
            label6.Text = film.Ocena.ToString();
            label8.Text = film.Datum.ToString("MM/dd/yyyy");
            label10.Text = film.Zanr.ToString();
            label12.Text = film.MinimalniUzrast.ToString();
        }
    }
}
