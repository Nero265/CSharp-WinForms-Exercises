using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Komponenta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            komponente = new List<Komponenta>();
            comboBox1.DataSource = Enum.GetValues(typeof(Vrsta));
        }

        private List<Komponenta> komponente;

        private void IzKontrolaUObjekat(Komponenta komponenta)
        {
            komponenta.Proizvodjac = textBox1.Text;
            komponenta.Naziv = textBox2.Text;
            komponenta.Datum = dateTimePicker1.Value;
            komponenta.Cena = (double)cenaUpDown.Value;
            //comboBox1.Items.Cast<Vrsta>();
            komponenta.Vrsta = (Vrsta)comboBox1.SelectedItem;
            

            if ((Vrsta)comboBox1.SelectedItem == Vrsta.Procesor && taktUpDown.Enabled)
            {
                komponenta.Takt = (double)taktUpDown.Value;
            }

            if ((Vrsta)comboBox1.SelectedItem == Vrsta.Memorija && kapacitetUpDown.Enabled)
            {
                komponenta.Kapacitet = (double)kapacitetUpDown.Value;
            }

            komponente.Add(komponenta);

            listBox1.DataSource = null;
            listBox1.DataSource = komponente.ToList();
        }

        private void IzObjektaUKontrole(Komponenta k)
        {
            textBox1.Text = k.Proizvodjac;
            textBox2.Text = k.Naziv;
            dateTimePicker1.Value = k.Datum;
            cenaUpDown.Value = (decimal)k.Cena;
            comboBox1.Text = k.Vrsta.ToString();

            if (k.Vrsta == Vrsta.Procesor)
            {
                taktUpDown.Enabled = true;
                label6.Enabled = true;
                taktUpDown.Value = (decimal)k.Takt;

                kapacitetUpDown.Enabled = false;
                label7.Enabled = false;
            }
            else
            {
                taktUpDown.Enabled = false;
                label6.Enabled = false;

                kapacitetUpDown.Enabled = true;
                label7.Enabled = true;
                kapacitetUpDown.Value = (decimal)k.Kapacitet;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Komponenta k = new Komponenta();
            IzKontrolaUObjekat(k);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((Vrsta)comboBox1.SelectedItem == Vrsta.Procesor)
            {
                taktUpDown.Enabled = true;
                label6.Enabled = true;

                kapacitetUpDown.Enabled = false;
                label7.Enabled = false;
            }

            if ((Vrsta)comboBox1.SelectedItem == Vrsta.Memorija)
            {
                taktUpDown.Enabled = false;
                label6.Enabled = false;

                kapacitetUpDown.Enabled = true;
                label7.Enabled = true;
            }
        }

        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            Komponenta k = listBox1.SelectedItem as Komponenta;
            if  (k!= null)
            {
                IzObjektaUKontrole(k);
            }
        }
    }
}
