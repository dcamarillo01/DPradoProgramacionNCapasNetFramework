using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Municipio
    {

        public static ML.Result GetMunicipioByIdEstado(int IdEstado) {
            
            ML.Result result = new ML.Result();
            result.Objects = new List<object>();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) {
                    
                    var query = context.MunicipioGetByIdEstado(IdEstado).ToList();


                    if (query != null)
                    {

                        foreach (var item in query)
                        {

                            ML.Municipio municipio = new ML.Municipio();
                            municipio.IdMunicipio = item.IdMunicipio;
                            municipio.Nombre = item.Nombre;

                            result.Objects.Add(municipio);

                        }

                        result.Correct = true;

                    }
                    else { 
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un problema al obtener municipios";
                    }

                }
                

            }
            catch(Exception ex) {

                result.Correct = true;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


    }
}
