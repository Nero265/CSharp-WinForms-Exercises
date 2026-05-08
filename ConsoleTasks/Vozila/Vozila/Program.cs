using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vozila
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Put put = new Put();
                put.Ucitaj("put.txt");
                put.IzbaciVoziloUPrekrsaju(2);
                put.UpozoriVozila(25);
                put.Sacuvaj("PutIzlaz.txt");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
