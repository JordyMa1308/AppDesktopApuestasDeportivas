using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;
using CapaEntidades;
using CapaAccesoADatos;

namespace CapaPresentacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        CNEquipos cNEquipos = new CNEquipos();

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            mostrarEquipo1();
            mostrarEquipo2();
        }
        public void mostrarEquipo1()
        {
            List<EEquipos> ListaEquipos = new List<EEquipos>();
            ListaEquipos = cNEquipos.MostrarEquipo();
            cmbEquipo1.DataSource = null;
            cmbEquipo1.DataSource = ListaEquipos;

            
        }
        public void mostrarEquipo2()
        {
            List<EEquipos> ListaEquipos = new List<EEquipos>();
            ListaEquipos = cNEquipos.MostrarEquipo();
            cmbEquipo2.DataSource = null;
            cmbEquipo2.DataSource = ListaEquipos;
        }
    }
}
