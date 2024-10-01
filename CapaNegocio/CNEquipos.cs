using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaAccesoADatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class CNEquipos
    {
        DALEquipos dALEquipos = new DALEquipos(); 
        public void InsertarEquipos(EEquipos equipos)
        {
            dALEquipos.InsertarEquipos(equipos);
        }
        public List<EEquipos> MostrarEquipo()
        {
            List<EEquipos> ListaEquipos = new List<EEquipos>();
            ListaEquipos = dALEquipos.MostrarEquipos();
            return ListaEquipos;
        }

    }
}
