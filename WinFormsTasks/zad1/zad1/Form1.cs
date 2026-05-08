using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zad1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private List<Automobil> lista = new List<Automobil>();
       // private Automobil Automobil { get; set; }

        private void IzKontrolaUObjekat(Automobil automobil)
        {
            automobil.Proizvodjac = textBox1.Text;
            automobil.Model = textBox2.Text;
            automobil.Zapremina = (double)numericUpDown1.Value;
            automobil.DatumProizvodnje = dateTimePicker1.Value;

            if (radioButton1.Checked) automobil.Gorivo = Gorivo.Benzin;
            if (radioButton2.Checked) automobil.Gorivo = Gorivo.Dizel;
            if (rbtnGas.Checked)
            {
                automobil.Gorivo = Gorivo.Gas;
                if (checkBox1.Checked == true && checkBox1.Enabled == true)
                {
                    automobil.Atest = true;
                }
            }
            

            lista.Add(automobil);

            listBox1.DataSource = null;
            listBox1.DataSource = lista.ToList();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Automobil automobil = new Automobil();
            IzKontrolaUObjekat(automobil);
        }

        private void rbtnGas_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Enabled = true;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Enabled = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Enabled = false;
        }

        private void snimiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Tekstualni fajl (.*txt)|*.txt";
            sfd.Title = "Snimi automobil";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    Automobil.snimi(sw, lista);
                }
            }

            MessageBox.Show("Uspenso snimljeno svew");
        }
    }
}
