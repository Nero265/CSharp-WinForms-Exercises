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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.DataSource = Enum.GetValues(typeof(Zanr));
        }

        private List<Film> filmovi = new List<Film>();

        private void IzKontroleUObjekat(Film film)
        {
            film.Naslov = textBox1.Text;
            film.Reditelj = textBox2.Text;
            film.Ocena = (double)ocenaUpDown.Value;
            film.Datum = dateTimePicker1.Value;
            film.Zanr = (Zanr)comboBox1.SelectedItem;
            film.MinimalniUzrast = (int)uzrastUpDown.Value;

            filmovi.Add(film);

            listBox1.DataSource = null;
            listBox1.DataSource = filmovi.ToList();
        }

        private void IzObjektaUKontrole(Film film)
        {
            textBox1.Text = film.Naslov;
            textBox2.Text = film.Reditelj;
            ocenaUpDown.Value = (decimal)film.Ocena;
            dateTimePicker1.Value = film.Datum;
            comboBox1.SelectedItem = film.Zanr;

            if (film.Zanr == Zanr.Bajka)
            {
                uzrastUpDown.Enabled = false;
                uzrastUpDown.Value = 0;
            }
            else
            {
                uzrastUpDown.Enabled = true;
                uzrastUpDown.Value = film.MinimalniUzrast;
            }
        }

        private void dodajBtn_Click(object sender, EventArgs e)
        {
            IzKontroleUObjekat(new Film());
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((Zanr)comboBox1.SelectedItem == Zanr.Bajka)
            {
                uzrastUpDown.Enabled = false;
                uzrastUpDown.Value = 0;
            }
            else uzrastUpDown.Enabled = true;
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            Film film = listBox1.SelectedItem as Film;

            if (film != null)
            {
                Podaci_o_Filmu f1 = new Podaci_o_Filmu(film);
                f1.ShowDialog();
            }
        }
    }
}
