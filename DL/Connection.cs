using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DL
{
    public class Connection
    {

        public static string GetConnection()
        {   

            string conecction = ConfigurationManager.ConnectionStrings["DPradoProgramacionNCapas"].ToString();

            return conecction;
        }
    }
}
