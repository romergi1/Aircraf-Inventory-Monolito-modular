using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;

namespace SharedKernel
{
    public class clsCONEXION
    {
        public string conexionBD(string bd)
      {
            string cadenaConexion = String.Empty;

            if (bd.Equals("bdPlain"))
            {
                cadenaConexion = ConfigurationManager.AppSettings["bdPlain"];

            }
            return cadenaConexion;
        }
    }
}
