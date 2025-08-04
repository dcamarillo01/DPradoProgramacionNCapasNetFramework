using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Colonia
    {


        

        public static ML.Result GetColoniaByIdMunicipio(int IdMunicipio) { 
        
            ML.Result result = new ML.Result();

            try {

                using (DL_EF.DPradoProgramacionNCapasEntities context = new DL_EF.DPradoProgramacionNCapasEntities()) 
                {

                    var query = context.ColoniaGetByIdMunicipio(IdMunicipio).ToList();
                    result.Objects = new List<object>();

                    if (query != null)
                    {
                        foreach (var item in query)
                        {
                            ML.Colonia colonia = new ML.Colonia();
                            colonia.IdColonia = item.IdColonia;
                            colonia.Nombre = item.Nombre;

                            result.Objects.Add(colonia);
                        }

                        result.Correct = true;

                    }
                    else { 
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al obtener colonias";
                    }

                    

                }

            }
            catch(Exception ex) {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

    }
}
