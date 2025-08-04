using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PL_MVC.Controllers
{
    public class UsuarioViewController : Controller
    {
        // GET: UsuarioView
        [HttpGet]
        public ActionResult UsuariViewGetAll()
        {

            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();
            usuario.Direccion = new ML.Direccion();

            ML.Result result = BL.Usuario.GetAllView();

            if (result.Correct) 
            {
                usuario.Usuarios = result.Objects;
            }


            return View(usuario);
        }
    }
}