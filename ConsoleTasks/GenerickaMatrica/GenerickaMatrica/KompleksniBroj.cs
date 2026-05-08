using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerickaMatrica
{
    struct KompleksniBroj : IBroj
    {
        private double re, im;

        public KompleksniBroj(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public IBroj Inkrement()
        {
            re++;
            im++;
            return this;
        }

        public IBroj Saberi(IBroj broj)
        {
            if (broj is KompleksniBroj)
            {
                KompleksniBroj drugi = (KompleksniBroj)broj;
                return new KompleksniBroj(this.re + drugi.re, this.im + drugi.im);
            }
            else
            {
                throw new Exception("Kompleksni broj se moze sabrati samo sa kompleksnim brojem");
            }
        }

        public IBroj Pomnozi(IBroj broj)
        {
            if (broj is KompleksniBroj)
            {
                KompleksniBroj drugi = (KompleksniBroj)broj;
                return new KompleksniBroj(this.re * drugi.re - this.im * drugi.im, this.im * drugi.re + this.re * drugi.im);
            }
            else
            {
                throw new Exception("Kompleksni boj se moze mnoziti samo kompleksnim brojem");
            }
        }

        public IBroj Nula
        {
            get { return new KompleksniBroj(0, 0); }
        }

        public override string ToString()
        {
            return re + " + j" + im;
        }
    }
}
