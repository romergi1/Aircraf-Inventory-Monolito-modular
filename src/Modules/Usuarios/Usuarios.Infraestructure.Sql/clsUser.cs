using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Usuarios.Infraestructure.Sql
{
    public class clsUser : clsPropiedadesUser
    {
        SharedKernel.clsCONEXION objetoConexionBD = new SharedKernel.clsCONEXION();

        public clsUser()
        {
            _CADENA_CONEXION_BD = objetoConexionBD.conexionBD("bdPlain");
        }

        public DataSet FnUserValidate(List<string> objLstParamUser)
        {
            DataSet oDs;

            try
            {
                SqlDataAdapter oDa;
                SqlConnection oConexion = new SqlConnection(_CADENA_CONEXION_BD);
                SqlCommand oCommand = new SqlCommand("SP_VALIDATE_USER", oConexion);

                SqlParameter oParameter;
                this._userName = objLstParamUser[0].ToString();
                this._password = objLstParamUser[1].ToString();


                oParameter = oCommand.Parameters.Add("@userName", SqlDbType.VarChar, 10);
                oParameter.Value = this._userName;

                oParameter = oCommand.Parameters.Add("@password", SqlDbType.VarChar, 10);
                oParameter.Value = this._password;

                oCommand.CommandType = CommandType.StoredProcedure;

                oDa = new SqlDataAdapter(oCommand);
                oDs = new DataSet();
                oDa.Fill(oDs);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return oDs;
        }

    }
}
