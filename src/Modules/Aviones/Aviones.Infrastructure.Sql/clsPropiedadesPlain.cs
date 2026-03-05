using System;
using System.Collections.Generic;
using System.Text;

namespace Modules.Aviones.Infrastructure.Sql
{
    public class clsPropiedadesPlain
    {
        private int id_avion;

        public int _id_avion
        {
            get { return id_avion; }
            set { id_avion = value; }
        }

        private String descripcion_avion;

        public String _descripcion_avion
        {
            get { return descripcion_avion; }
            set { descripcion_avion = value; }
        }

        private int id_empresa;

        public int _id_empresa
        {
            get { return id_empresa; }
            set { id_empresa = value; }
        }

        private int id_tipo_avion;

        public int _id_tipo_avion
        {
            get { return id_tipo_avion; }
            set { id_tipo_avion = value; }
        }

        private int numero_pasa;

        public int _numero_pasa
        {
            get { return numero_pasa; }
            set { numero_pasa = value; }
        }

        private string capacidad_carga;

        public string _capacidad_carga
        {
            get { return capacidad_carga; }
            set { capacidad_carga = value; }
        }

        private String CADENA_CONEXION_BD;

        public String _CADENA_CONEXION_BD
        {
            get { return CADENA_CONEXION_BD; }
            set { CADENA_CONEXION_BD = value; }
        }
	
    }
}
