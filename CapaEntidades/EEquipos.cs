using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    public class EEquipos
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public EEquipos(int id,string nombre)
        {
            ID = id;
            Nombre=nombre;
        }
        public override string ToString()
        {
            return Nombre;
        }
        

    }
}
