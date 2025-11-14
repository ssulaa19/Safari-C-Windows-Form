using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safari
{
    // Arbusto: tipo de planta concreta.
    // Hereda de Planta y solo define su nombre.
    internal class Arbusto : Planta
    {
        // Llama al constructor de Planta con el nombre.
        public Arbusto(string nombre) : base(nombre)
        {
        }

        // Texto que representa al arbusto en la matriz, se usará más tarde para pintarle
        public override string ToString()
        {
            return "Arbusto";
        }
    }
}
