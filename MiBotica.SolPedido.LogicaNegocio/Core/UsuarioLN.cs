using MiBotica.SolPedido.AccesoDatos.Core;
using MiBotica.SolPedido.Entidades.Base;
using MiBotica.SolPedido.Entidades.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiBotica.SolPedido.LogicaNegocio.Core
{
    public class UsuarioLN : BaseLN
    {
        public List<Usuario> ListaUsuarios()
        {
            try
            {
                UsuarioDA usuarioDA = new UsuarioDA();
                return usuarioDA.ListaUsuarios();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void InsertarUsuario(Usuario usuario)
        {
            
            Debug.WriteLine("Hola");
            if (usuario.ClaveTexto.Length < 8) throw new ArgumentException();
            Debug.WriteLine("Hola2");

            try
            {
                UsuarioDA usuarioDA = new UsuarioDA();
                usuarioDA.InsertarUsuario(usuario);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Usuario ObtenerUsuario(int id)
        {
            try
            {
                UsuarioDA usuarioDA = new UsuarioDA();
                return usuarioDA.ObtenerUsuario(id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void ModificarUsuario(Usuario usuario)
        {
            try
            {
                UsuarioDA usuarioDA = new UsuarioDA();
                usuarioDA.ModificarUsuario(usuario);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void EliminarUsuario(int id)
        {
            UsuarioDA usuarioDA = new UsuarioDA();
            try
            {
                usuarioDA.EliminarUsuario(id);
            }
            catch (Exception)
            {
                throw;
            }

        }
        public Usuario BuscarUsuario(Usuario Usuario)
        {
            try
            {
                return new UsuarioDA().BuscarUsuario(Usuario);
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                throw;
            }
        }

    }
}
