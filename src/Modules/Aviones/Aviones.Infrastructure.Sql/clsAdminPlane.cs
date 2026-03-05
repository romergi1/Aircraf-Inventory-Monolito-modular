using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Modules.Aviones.Infrastructure.Sql
{
    public class clsAdminPlane : clsPropiedadesPlain
    {
        //INSTANCIO OBJETO PARA OBTENER CADENA CONEXION DE CONEXIONBD
        SharedKernel.clsCONEXION objetoConexionBD = new SharedKernel.clsCONEXION();

        public clsAdminPlane()
        {
            _CADENA_CONEXION_BD = objetoConexionBD.conexionBD("bdPlain");
        }

        public DataSet FN_SELECCION_TIPOS_AVIONES()
        {
            DataSet oDs;

            try
            {
                SqlDataAdapter oDa;                
                SqlConnection oConexion = new SqlConnection(_CADENA_CONEXION_BD);
                SqlCommand oCommand = new SqlCommand("SELECCIONA_TIPOS_AVION", oConexion);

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

        public DataSet FN_SELECCIONA_EMPRESAS()
        {
            DataSet oDs;

            try
            {
                SqlDataAdapter oDa;
                SqlConnection oConexion = new SqlConnection(_CADENA_CONEXION_BD);
                SqlCommand oCommand = new SqlCommand("SELECCIONA_EMPRESAS_aVION", oConexion);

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

        public DataSet FN_INSERTA_ACTUALIZA_AVION()
        {
            DataSet oDs;

            try
            {
                SqlDataAdapter oDa;
                SqlConnection oConexion = new SqlConnection(_CADENA_CONEXION_BD);
                SqlCommand oCommand = new SqlCommand("INSERTA_ACTUALIZA_AVION", oConexion);

                SqlParameter oParameter;

                oParameter = oCommand.Parameters.Add("@id_avion", SqlDbType.Int);
                oParameter.Value = this._id_avion;

                oParameter = oCommand.Parameters.Add("@descripcion_avion", SqlDbType.VarChar,500);
                oParameter.Value = this._descripcion_avion;

                oParameter = oCommand.Parameters.Add("@id_empresa", SqlDbType.Int);
                oParameter.Value = this._id_empresa;

                oParameter = oCommand.Parameters.Add("@id_tipo_avion", SqlDbType.Int);
                oParameter.Value = this._id_tipo_avion;

                oParameter = oCommand.Parameters.Add("@numero_pasa", SqlDbType.Int);
                oParameter.Value = this._numero_pasa;

                oParameter = oCommand.Parameters.Add("@capacidad_carga", SqlDbType.VarChar,50);
                oParameter.Value = this._capacidad_carga;
                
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

        public DataSet FN_SELECCIONA_CODIGO_AVION_PROXIMO()
        {
            DataSet oDs;

            try
            {
                SqlDataAdapter oDa;
                SqlConnection oConexion = new SqlConnection(_CADENA_CONEXION_BD);
                SqlCommand oCommand = new SqlCommand("SELECCION_CODIGO_AVION_PROXIMO", oConexion);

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

        public DataSet FN_CONSULTA_AVION_ID_TODO()
        {
            DataSet oDs;

            try
            {
                SqlDataAdapter oDa;
                SqlConnection oConexion = new SqlConnection(_CADENA_CONEXION_BD);
                SqlCommand oCommand = new SqlCommand("SELECCION_AVION_POR_CODIGO_POR_TODOS", oConexion);

                SqlParameter oParameter;

                if (this._id_avion.Equals(0))
                {
                    oParameter = oCommand.Parameters.Add("@id_avion", DBNull.Value);
                }
                else
                {
                    oParameter = oCommand.Parameters.Add("@id_avion", SqlDbType.Int);
                    oParameter.Value = this._id_avion;
                }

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

        public bool FN_ELIMINA_AVION()
        {
            try
            {
                SqlConnection oConexion = new SqlConnection(_CADENA_CONEXION_BD);
                SqlCommand oCommand = new SqlCommand("ELIMINA_AVION_POR_ID_AVION", oConexion);

                SqlParameter oParameter;

                oParameter = oCommand.Parameters.Add("@ID_AVION", SqlDbType.Int);
                oParameter.Value = this._id_avion;
                
                oCommand.CommandType = CommandType.StoredProcedure;
                oConexion.Open();

                oCommand.ExecuteNonQuery();

                return true;

            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


    }
}
