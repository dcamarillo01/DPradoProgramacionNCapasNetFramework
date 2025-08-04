using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SL_WebAPI.Controllers
{

    [RoutePrefix("api/Usuario")]
    public class UsuarioController : ApiController
    {
        [HttpPost]
        [Route("Add")]
        public IHttpActionResult Add([FromBody] ML.Usuario usuario) {

            //usuario.Rol = new ML.Rol();
            //usuario.Direccion = new ML.Direccion();
            //usuario.Direccion.Colonia = new ML.Colonia();

            usuario.Imagen = Convert.FromBase64String(usuario.ImagenBase64);
            if (usuario.Imagen.SequenceEqual(new byte[0])){
                usuario.Imagen = null;
            }
            usuario.ImagenBase64 = null;

            if (ModelState.IsValid)
            {
                ML.Result result = BL.Usuario.AddEFSP(usuario);
                if (result.Correct)
                {
                    return Content(HttpStatusCode.OK, result);
                }
                else { 
                    return Content(HttpStatusCode.BadRequest, result);
                }
            }
            else { 
                return BadRequest();
            }

        
        }

        [HttpPut]
        [Route("Update/{IdUsuario}")]
        public IHttpActionResult Update(int IdUsuario, [FromBody] ML.Usuario usuario) {

            //usuario.Rol = new ML.Rol();
            //usuario.Direccion = new ML.Direccion();
            //usuario.Direccion.Colonia = new ML.Colonia();
            usuario.IdUsuario = IdUsuario;

            usuario.Imagen = Convert.FromBase64String(usuario.ImagenBase64);
            usuario.ImagenBase64 = null;

            if (ModelState.IsValid) {
                ML.Result result = BL.Usuario.UpdateEFSP(usuario.IdUsuario, usuario);

                if (result.Correct)
                {
                    return Content(HttpStatusCode.OK, result);
                }
                else {
                    return Content(HttpStatusCode.BadRequest, result);
                }
            }

            return BadRequest();

        }

        [HttpDelete]
        [Route("Delete/{IdUsuario}")]
        public IHttpActionResult Delete(int IdUsuario) {

            ML.Result result = BL.Usuario.DeleteEFSP(IdUsuario);
            if (result.Correct)
            {
                return Content(HttpStatusCode.OK, result);
            }
            else {
                return Content(HttpStatusCode.BadRequest, result);
            }

        }

        [HttpPost]
        [Route("GetAll")]
        public IHttpActionResult GetAll(ML.Usuario usuario) {

            ML.Result result = BL.Usuario.GetAllEFSP(usuario);

            if (result.Correct)
            {
                return Content(HttpStatusCode.OK, result);
            }
            else {
                return BadRequest();
            }

        }

        [HttpGet]
        [Route("GetById/{IdUsuario}")]
        public IHttpActionResult GetById(int IdUsuario) {

            ML.Result result = BL.Usuario.GetByIdEFSP(IdUsuario);

            if (result.Correct)
            {

                return Content(HttpStatusCode.OK, result);
            }
            else {
                return BadRequest();
            }
        
        }
    }
}
