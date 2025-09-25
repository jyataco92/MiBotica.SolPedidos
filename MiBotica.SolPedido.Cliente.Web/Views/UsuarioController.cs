using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MiBotica.SolPedido.Entidades.Base;
using MiBotica.SolPedido.Entidades.Core;
using MiBotica.SolPedido.LogicaNegocio.Core;
using MiBotica.SolPedido.Utiles.Helpers;

namespace MiBotica.SolPedido.Cliente.Web.Views
{
    public class UsuarioController : BaseLN
    {
        // GET: Usuario
        public ActionResult Index()
        {
            List <Usuario> usuario = new List<Usuario>();
            usuario = new UsuarioLN().ListaUsuarios();
            return View(usuario);
        }

        // GET: Usuario/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Usuario/Create
        public ActionResult Create()
        {
            Usuario usuario = new Usuario();
            return View(usuario);
        }

        // POST: Usuario/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                Usuario usuario = new Usuario();

                // No pidas IdUsuario en Create (lo genera la BD)
                // usuario.IdUsuario = Convert.ToInt32(collection["IdUsuario"]);

                usuario.IdUsuario = Convert.ToInt32(collection["IdUsuario"]);
                usuario.ClaveTexto = collection["ClaveTexto"];
                usuario.Clave = EncriptacionHelper.EncriptarByte(usuario.ClaveTexto);
                usuario.CodUsuario = collection["CodUsuario"];
                usuario.Nombres = collection["Nombres"];

                new UsuarioLN().InsertarUsuario(usuario);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al registrar: " + ex.Message);
                return View();
            }
        }


        // GET: Usuario/Edit/5
        public ActionResult Edit(int id)
        {
            Usuario usuario = new Usuario();

            //Consulta por la información del usuario
            try
            {
                usuario = new UsuarioLN().ObtenerUsuario(id);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(400, ex.Message);
            }

            return View(usuario);
        }

        // POST: Usuario/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                Usuario usuario = new Usuario();

                usuario.IdUsuario = id;
                usuario.ClaveTexto = collection["ClaveTexto"];
                usuario.Clave = EncriptacionHelper.EncriptarByte(usuario.ClaveTexto);
                usuario.CodUsuario = collection["CodUsuario"];
                usuario.Nombres = collection["Nombres"];

                new UsuarioLN().ModificarUsuario(usuario);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Usuario/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Usuario/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            UsuarioLN usuarioLN = new UsuarioLN();

            try
            {

                usuarioLN.EliminarUsuario(id);
                /*string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnSql"].ConnectionString;

                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    conexion.Open();

                    using (SqlCommand comando = new SqlCommand("paEliminarUsuario", conexion))
                    {
                        comando.Parameters.AddWithValue("@idUsuario", id);
                        comando.ExecuteNonQuery();
                        conexion.Close();
                    }
                }*/
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
