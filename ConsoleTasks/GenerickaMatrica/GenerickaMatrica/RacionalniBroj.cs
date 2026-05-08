using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerickaMatrica
{
    struct RacionalniBroj :IBroj
    {
        private int brojilac, imenilac;

        public RacionalniBroj(int brojilac, int imenilac)
        {
            this.brojilac = brojilac;
            this.imenilac = imenilac;
        }

        public IBroj Inkrement()
        {
            brojilac += imenilac;
            return this;
        }

        public IBroj Saberi(IBroj broj)
        {
            if (broj is RacionalniBroj)
            {
                RacionalniBroj drugiOp = (RacionalniBroj)broj;
                return new RacionalniBroj(this.brojilac * drugiOp.imenilac + this.imenilac * drugiOp.brojilac, this.imenilac * drugiOp.imenilac);
            }
            else
            {
                throw new Exception("Racionalan broj se moze sabrati samo sa racionalnim brojem");
            }
        }

        public IBroj Pomnozi(IBroj broj)
        {
            if (broj is RacionalniBroj)
            {
                RacionalniBroj drugiOp = (RacionalniBroj)broj;
                return new RacionalniBroj(this.brojilac * drugiOp.brojilac, this.imenilac * drugiOp.imenilac);
            }
            else
            {
                throw new Exception("Racionalan broj se moze pomnnoziti samo sa racionmalnim brojem");
            }
        }

        public IBroj Nula
        {
            get { return new RacionalniBroj(0, 1); }
        }

        public override string ToString()
        {
            return brojilac + "/" + imenilac;
        }
    }
}
