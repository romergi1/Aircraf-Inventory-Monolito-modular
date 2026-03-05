using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Usuarios.Application
{
    public class clsUsuarios
    {
        Usuarios.Infraestructure.Sql.clsUser objUsuarios = new Infraestructure.Sql.clsUser();

        public DataSet Fn_ValidateUser(List<string> objLstParamUser)
        {
            DataSet dtsUser;
            dtsUser = objUsuarios.FnUserValidate(objLstParamUser);
            return dtsUser;
        }
    }
}
