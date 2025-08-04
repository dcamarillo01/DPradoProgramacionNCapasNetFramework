using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL_WCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Usuario" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Usuario.svc or Usuario.svc.cs at the Solution Explorer and start debugging.
    public class Usuario : IUsuario
    {
        

        public Result Add(ML.Usuario Usuario)
        {
            ML.Result resultAdd = BL.Usuario.AddEFSP(Usuario);
            return new SL_WCF.Result() { 
                Correct = resultAdd.Correct,
                ErrorMessage = resultAdd.ErrorMessage,
                Ex = resultAdd.Ex,
                Object = resultAdd.Object,
                Objects = resultAdd.Objects,
            };
        }
        public Result Update(int UsuariId, ML.Usuario Usuario)
        {
            ML.Result resultUpdate = BL.Usuario.UpdateEFSP(UsuariId, Usuario);
            return new SL_WCF.Result()
            {
                Correct = resultUpdate.Correct,
                ErrorMessage = resultUpdate.ErrorMessage,
                Ex = resultUpdate.Ex,
                Object = resultUpdate.Object,
                Objects = resultUpdate.Objects,
            };
        }
        public Result Delete(int UsuarioId)
        {
            ML.Result resultDelete = BL.Usuario.DeleteEFSP(UsuarioId);
            return new SL_WCF.Result()
            {
                Correct = resultDelete.Correct,
                ErrorMessage = resultDelete.ErrorMessage,
                Ex = resultDelete.Ex,
                Object = resultDelete.Object,
                Objects = resultDelete.Objects,
            };

        }
        public Result GetById(int UsuarioId) 
        {
            ML.Result resultGetById = BL.Usuario.GetByIdEFSP(UsuarioId);
            return new SL_WCF.Result() { 
                Correct = resultGetById.Correct,
                ErrorMessage = resultGetById.ErrorMessage,
                Ex = resultGetById.Ex,
                Object = resultGetById.Object,
                Objects= resultGetById.Objects,
            };
        }
        public Result GetAll(ML.Usuario Usuario)
        {
            ML.Result resultGetAll = BL.Usuario.GetAllEFSP(Usuario);
            return new SL_WCF.Result()
            {
                Correct = resultGetAll.Correct,
                ErrorMessage = resultGetAll.ErrorMessage,
                Ex = resultGetAll.Ex,
                Object = resultGetAll.Object,
                Objects = resultGetAll.Objects,
            };
        }

    }
}
