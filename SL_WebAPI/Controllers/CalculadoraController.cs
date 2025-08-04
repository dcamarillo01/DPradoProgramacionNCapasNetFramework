using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Web.Http;
using System.Web.UI.WebControls;

namespace SL_WebAPI.Controllers
{
    [RoutePrefix("api")]
    public class CalculadoraController : ApiController
    {

        [HttpGet]
        [Route("Suma/{numero1}/{numero2}")]
        public  IHttpActionResult Suma(int numero1, int numero2) {

            return Content(HttpStatusCode.OK, numero1 + numero2);
        }

        [HttpGet]
        [Route("Resta/{numero1}/{numero2}")]
        public IHttpActionResult Resta(int numero1, int numero2)
        {
            return Content(HttpStatusCode.OK, numero1 - numero2);
        }

        [HttpGet]
        [Route("Multiplicacion/{numero1}/{numero2}")]
        public IHttpActionResult Multiplicacion(int numero1, int numero2) {
            return Content(HttpStatusCode.OK, numero1 * numero2);
        }

        [HttpGet]
        [Route("Division/{numero1}/{numero2}")]
        public IHttpActionResult Division(float numero1, float numero2) {
            return Content(HttpStatusCode.OK, numero1/numero2);
        }


        //[HttpPost]
        //public IHttpActionResult SumaPost(int numero1, int nunero2)
        //{

        //    int resultado = numero1 + nunero2;

        //}

        [HttpPost]
        [Route("SumaPost")]
        public void SumaPost([FromBody] string body)
        {


            //int resultado = numero1 + nunero2;
            
        }

    }
}
