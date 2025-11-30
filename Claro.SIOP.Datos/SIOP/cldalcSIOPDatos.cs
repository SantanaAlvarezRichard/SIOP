using Claro.SIOP.DAAB;
using Claro.SIOP.Configuracion;
using System.Configuration;
using System;

namespace Claro.SIOP.Datos
{


    public class cldalcSIOPDatos
    {
        protected string mAplicacion;
        private ClaroBDConfiguracion mConfiguracion;

        public cldalcSIOPDatos(string aplicacion)
        {
            mAplicacion = aplicacion;
        }

        protected IClaroBDConfiguracion Configuracion
        {
            get
            {
                return GeneraConfiguracion();
            }
        }

        private IClaroBDConfiguracion GeneraConfiguracion()
        {

            if (mConfiguracion == null)
            {
                if ((mAplicacion == null || mAplicacion == ""))
                {
                    throw new ApplicationException("No ha especificado el Key del Código de la Aplicacion");
                }
                string archivoConfig = LeerCodAplicacion;
                if ((archivoConfig == null || archivoConfig == ""))
                {
                    throw new ApplicationException("No se encuentra el Key del Archivo de Configuracion");
                }
                mConfiguracion = SIOPConfigConexion.GetInstance(archivoConfig).Parametros;
            }
            return mConfiguracion;
        }

        public DAABRequest CreaRequest()
        {
            DAABRequest.TipoOrigenDatos obOrigen;
            if (Configuracion.Provider.IndexOf("ORA") > 0 || Configuracion.Provider == "")
            {
                obOrigen = DAABRequest.TipoOrigenDatos.ORACLE;
            }
            else
            {
                obOrigen = DAABRequest.TipoOrigenDatos.SQL;
            }
            return new DAABRequest(obOrigen, Configuracion.CadenaConexion);
        }

        protected string LeerCodAplicacion
        {
            get
            {
                return mAplicacion;
           }
        }

		public DAABRequest CreaRequestAccess()
        {
            return new DAABRequest(Configuracion.CadenaConexion);
        }

        

    }
}
