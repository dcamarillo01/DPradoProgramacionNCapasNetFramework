using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL_WCF
{
    [ServiceContract]
    public interface IUsuario
    {
        
        [OperationContract]
        [ServiceKnownType(typeof(ML.Direccion))]
        [ServiceKnownType(typeof(ML.Colonia))]
        [ServiceKnownType(typeof(ML.Estado))]
        [ServiceKnownType(typeof(ML.Municipio))]
        [ServiceKnownType(typeof(ML.Rol))]
        [ServiceKnownType(typeof(ML.Usuario))]
        Result Add(ML.Usuario usuario);
        [OperationContract]
        [ServiceKnownType(typeof(ML.Direccion))]
        [ServiceKnownType(typeof(ML.Colonia))]
        [ServiceKnownType(typeof(ML.Estado))]
        [ServiceKnownType(typeof(ML.Municipio))]
        [ServiceKnownType(typeof(ML.Rol))]
        [ServiceKnownType(typeof(ML.Usuario))]
        Result Update(int idUsuario, ML.Usuario usuario);
        [OperationContract]
        Result Delete(int IdUsuario);
        [OperationContract]
        [ServiceKnownType(typeof(ML.Usuario))] 
        Result GetById(int IdUsuario);
        [OperationContract]
        [ServiceKnownType(typeof(ML.Usuario))]
        Result GetAll(ML.Usuario Usuario);
    }
}
