using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidades;

namespace CapaAccesoADatos
{
  public class DALEquipos
    {
        public ConexionDB conexion = new ConexionDB();
        public SqlDataReader leer;
        public SqlCommand comando = new SqlCommand();
        public void InsertarEquipos(EEquipos equipos)
        {
            try
            {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "CrearEquipos";
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@Nombre", equipos.Nombre);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

        public List<EEquipos> MostrarEquipos()
        {
            List<EEquipos> ListaEquipos = new List<EEquipos>();
            try
            {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "LeerTodosLosEquipos";
                comando.CommandType = CommandType.StoredProcedure;
                leer = comando.ExecuteReader();
                while (leer.Read())
                {
                    int id = Convert.ToInt32(leer["ID"]);
                    string nombre = leer["Nombre"].ToString();
                    EEquipos equipos = new EEquipos(id, nombre);
                    ListaEquipos.Add(equipos);

                }
                

            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
            }
            return ListaEquipos;

        }

        public void ActualizarEquipos(EEquipos equipos)
        {
            try
            {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "ActualizarEquipos";
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@ID", equipos.ID);
                comando.Parameters.AddWithValue("@Nombre", equipos.Nombre);
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }
    }
}
