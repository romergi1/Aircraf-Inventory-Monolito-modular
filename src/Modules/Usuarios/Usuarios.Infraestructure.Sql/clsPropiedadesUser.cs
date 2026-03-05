using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Usuarios.Infraestructure.Sql
{
    public class clsPropiedadesUser
    {
        private String userName;

        public String _userName
        {
            get { return userName; }
            set { userName = value; }
        }

        private String password;

        public String _password
        {
            get { return password; }
            set { password = value; }
        }

        private String CADENA_CONEXION_BD;

        public String _CADENA_CONEXION_BD
        {
            get { return CADENA_CONEXION_BD; }
            set { CADENA_CONEXION_BD = value; }
        }
    }
}
