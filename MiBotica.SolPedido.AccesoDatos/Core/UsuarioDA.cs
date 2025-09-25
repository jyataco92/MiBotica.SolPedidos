using MiBotica.SolPedido.Entidades.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiBotica.SolPedido.AccesoDatos.Core
{
    public class UsuarioDA
    {
        public List<Usuario> ListaUsuarios()
        {
            List<Usuario> listaEntidad = new List<Usuario>();
            Usuario entidad = null;
            using (SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings[ConfigurationManager.AppSettings["cnnSql"]].ConnectionString))
            {
                using (SqlCommand comando = new SqlCommand("paUsuarioLista", conexion))

                {
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        entidad = LlenarEntidad(reader);
                        listaEntidad.Add(entidad);
                    }
                }
                conexion.Close();
            }
            return listaEntidad;
        }

        public Usuario LlenarEntidad(IDataReader reader)
        {
            Usuario usuario = new Usuario();
            reader.GetSchemaTable().DefaultView.RowFilter = "ColumnName='IdUsuario'";
            if (reader.GetSchemaTable().DefaultView.Count.Equals(1))
            {
                if (!Convert.IsDBNull(reader["IdUsuario"]))
                    usuario.IdUsuario = Convert.ToInt32(reader["IdUsuario"]);
            }
            reader.GetSchemaTable().DefaultView.RowFilter = "ColumnName = 'Clave'";
            if (reader.GetSchemaTable().DefaultView.Count.Equals(1))
            {
                if (!Convert.IsDBNull(reader["Clave"])) ;
            }
            reader.GetSchemaTable().DefaultView.RowFilter = "ColumnName = 'CodUsuario'";
            if (reader.GetSchemaTable().DefaultView.Count.Equals(1))
            {
                if (!Convert.IsDBNull(reader["CodUsuario"]))
                    usuario.CodUsuario = Convert.ToString(reader["CodUsuario"]);
            }
            reader.GetSchemaTable().DefaultView.RowFilter = "ColumnName = 'Nombres'";
            if (reader.GetSchemaTable().DefaultView.Count.Equals(1))
            {
                if (!Convert.IsDBNull(reader["Nombres"]))
                    usuario.Nombres = Convert.ToString(reader["Nombres"]);
            }
            return usuario;
        }

        public Usuario ObtenerUsuario(int id)
        {
            Usuario usuario = new Usuario();
            Debug.WriteLine("Hola");
            /*string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnSql"].ConnectionString;*/

            using (SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings[ConfigurationManager.AppSettings["cnnSql"]].ConnectionString))
            {
                conexion.Open();
                using (SqlCommand comando = new SqlCommand("paObtenerUsuario", conexion))
                {
                    Debug.WriteLine("Hola2");
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@id", id);

                    SqlDataReader reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        usuario.IdUsuario = Convert.ToInt32(reader["IdUsuario"]);
                        Debug.WriteLine("Hola3");
                        usuario.Clave = (Byte[])reader["Clave"];
                        //Clave texto no puede usarse pues solo se guarda la clave encriptada
                        usuario.CodUsuario = Convert.ToString(reader["CodUsuario"]);
                        usuario.Nombres = Convert.ToString(reader["Nombres"]);
                    }
                    conexion.Close();
                }
            }
            return usuario;
        }

        public void InsertarUsuario(Usuario usuario)
        {
            /*string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnSql"].ConnectionString;*/
            Debug.WriteLine(usuario.IdUsuario);
            using (SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings[ConfigurationManager.AppSettings["cnnSql"]].ConnectionString))
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand("paInsertarUsuario", conexion))
                {
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                    comando.Parameters.AddWithValue("@CodUsuario", usuario.CodUsuario);
                    comando.Parameters.AddWithValue("@Clave", usuario.Clave);
                    comando.Parameters.AddWithValue("@Nombres", usuario.Nombres);

                    try
                    {
                        comando.ExecuteNonQuery();
                        Debug.WriteLine(usuario.Nombres + " ha sido añadido a la base de datos");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message);
                    }

                }
            }
        }

        public void ModificarUsuario(Usuario usuario)
        {
            /*string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnSql"].ConnectionString;*/
            Debug.WriteLine(usuario.IdUsuario);
            using (SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings[ConfigurationManager.AppSettings["cnnSql"]].ConnectionString))
            {
                conexion.Open(); ;

                using (SqlCommand comando = new SqlCommand("paModificarUsuario", conexion))
                {
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                    comando.Parameters.AddWithValue("@CodUsuario", usuario.CodUsuario);
                    comando.Parameters.AddWithValue("@Clave", usuario.Clave);
                    comando.Parameters.AddWithValue("@Nombres", usuario.Nombres);

                    try
                    {
                        comando.ExecuteNonQuery();
                        Debug.WriteLine("El usuario " + usuario.Nombres + " ha sido actualizado");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message);
                    }

                }
            }
        }

        public void EliminarUsuario(int id)
        {
            /*string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnSql"].ConnectionString;*/

            using (SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings[ConfigurationManager.AppSettings["cnnSql"]].ConnectionString))
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand("paEliminarUsuario", conexion))
                {
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@idUsuario", id);
                    comando.ExecuteNonQuery();
                    conexion.Close();
                }
            }

        }

        public Usuario BuscarUsuario(Usuario usuario)
        {
            Usuario SegSSOMUsuario = null;
            using (SqlConnection conexion = new
            SqlConnection(ConfigurationManager.ConnectionStrings[ConfigurationManager.AppSettings["cnnSql"]].ConnectionString))
            {

                using (SqlCommand comando = new SqlCommand("paUsuario_BuscaCodUserClave", conexion))
                {
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@Clave", usuario.Clave);
                    comando.Parameters.AddWithValue("@CodUsuario",usuario.CodUsuario);
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        SegSSOMUsuario = LlenarEntidad(reader);

                    }

                    conexion.Close();
                }
            }
            return SegSSOMUsuario;
        }

    }
}
