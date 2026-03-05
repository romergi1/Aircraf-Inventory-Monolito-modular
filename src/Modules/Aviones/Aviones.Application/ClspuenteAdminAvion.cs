using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Modules.Aviones.Application
{
    public class ClspuenteAdminAvion
    {
        Modules.Aviones.Infrastructure.Sql.clsAdminPlane objetoAdminAvion = new Modules.Aviones.Infrastructure.Sql.clsAdminPlane();

        public DataSet SELECCION_TIPOS_AVION()
        {
            DataSet dtsTiposAvion;
            dtsTiposAvion = objetoAdminAvion.FN_SELECCION_TIPOS_AVIONES();
            return dtsTiposAvion;
        }

        public DataSet SELECCION_EMPRESAS()
        {
            DataSet dtsEmpresaAvion;
            dtsEmpresaAvion = objetoAdminAvion.FN_SELECCIONA_EMPRESAS();
            return dtsEmpresaAvion;
        }

        public DataSet SELECCION_CODIGO_PROXIMO_AVION()
        {
            DataSet dtsEmpresaAvion;
            dtsEmpresaAvion = objetoAdminAvion.FN_SELECCIONA_CODIGO_AVION_PROXIMO();
            return dtsEmpresaAvion;
        }

        public DataSet INSERTAR_ACTUALIZAR_AVION(int id_avion,string descripcion_avion,int id_empresa,int id_tipo_avion,int numero_pasa ,string capacidad_carga)
        {
            DataSet dtsInsertarAvion;

            objetoAdminAvion._id_avion = id_avion;
            objetoAdminAvion._descripcion_avion = descripcion_avion;
            objetoAdminAvion._id_empresa = id_empresa;
            objetoAdminAvion._id_tipo_avion = id_tipo_avion;
            objetoAdminAvion._numero_pasa = numero_pasa;
            objetoAdminAvion._capacidad_carga = capacidad_carga;

            dtsInsertarAvion = objetoAdminAvion.FN_INSERTA_ACTUALIZA_AVION();
            return dtsInsertarAvion;
        }

        public DataSet SELECCION_AVION(int id_avion)
        {
            DataSet dtsSelAvion;
            objetoAdminAvion._id_avion = id_avion;
            dtsSelAvion = objetoAdminAvion.FN_CONSULTA_AVION_ID_TODO();
            return dtsSelAvion;            
        }

        public bool ELIMINAR_AVION(int id_avion)
        {
            bool respuesta = false;
            objetoAdminAvion._id_avion = id_avion;
            respuesta = objetoAdminAvion.FN_ELIMINA_AVION();
            return respuesta;
        }
    }
}
