using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerickaMatrica
{
    class Matrica<T> where T : struct, IBroj
    {
        private int vrsta, kolona;
        private T[,] podaci;

        public Matrica(int vrsta, int kolona)
        {
            this.vrsta = vrsta;
            this.kolona = kolona;

            this.podaci = new T[vrsta, kolona];
        }

        public Matrica(Matrica<T> matrica)
        {
            this.vrsta = matrica.vrsta;
            this.kolona = matrica.kolona;
            this.podaci = new T[vrsta, kolona];

            for (int  i =0; i < vrsta; i++)
            {
                for (int j = 0; j < kolona; j++)
                {
                    podaci[i, j] = matrica.podaci[i, j];
                }
            }
        }

        public T this[int i, int j]
        {
            get { return podaci[i, j]; }
            set { this.podaci[i, j] = value; }
        }

        public void Stampa()
        {
            for (int i = 0; i < vrsta; i++)
            {
                for (int j = 0; j < kolona; j++)
                {
                    Console.WriteLine(podaci[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        public static Matrica<T> operator++ (Matrica<T> matrica)
        {
            Matrica<T> rezultat = new Matrica<T>(matrica);
            for (int i = 0; i < rezultat.vrsta; i++)
            {
                for (int j = 0; j < rezultat.kolona; j++)
                {
                    rezultat.podaci[i, j].Inkrement();
                }
            }
            return rezultat;
        }

        public static Matrica<T> operator +(Matrica<T> matrica1, Matrica<T> matrica2)
        {
            if (matrica1.vrsta != matrica2.vrsta || matrica1.kolona != matrica2.kolona)
            {
                Console.WriteLine("Ne moze da se saberu ove dve matrice");
                return null;
            }
            else
            {
                Matrica<T> rezultat = new Matrica<T>(matrica1.vrsta, matrica1.kolona);
                for (int  i = 0; i< rezultat.vrsta; i++)
                {
                    for (int j = 0; j < rezultat.kolona; j++)
                    {
                        rezultat.podaci[i, j] = (T)matrica1.podaci[i, j].Saberi(matrica2.podaci[i, j]);
                    }
                }
                return rezultat;
            }
        }

        public static Matrica<T> operator *(Matrica<T> matrica1, Matrica<T> matrica2)
        {
            if (matrica1.vrsta != matrica2.kolona)
            {
                Console.WriteLine("Ne moze da se pomnoze ove dve matrice");
                return null;
            }
            else
            {
                Matrica<T> rezultat = new Matrica<T>(matrica1.vrsta, matrica2.kolona);
                for (int i = 0; i < rezultat.vrsta; i++)
                {
                    for (int j = 0; j < rezultat.kolona; j++)
                    {
                        rezultat.podaci[i, j] = (T)rezultat.podaci[i, j].Nula;
                        for (int k = 0; k< matrica1.kolona; k++)
                        {
                            rezultat.podaci[i, j] = (T)rezultat.podaci[i, j].Saberi(matrica1.podaci[i, k].Pomnozi(matrica2.podaci[k, j]));
                        }
                    }
                }
                return rezultat;
            }
        }
    }
}
