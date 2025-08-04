using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL_WCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ICalculadora" in both code and config file together.
    [ServiceContract]
    public interface ICalculadora
    {
        [OperationContract]
        void DoWork();

        [OperationContract]
        int Suma(int numero1, int numero2);
        [OperationContract]
        int Resta(int nuemro1, int numero2);
        [OperationContract]
        float Division(float numero1, float numero2);
        [OperationContract]
        int Multiplicaion (int numero1, int numero2);


    }
}
