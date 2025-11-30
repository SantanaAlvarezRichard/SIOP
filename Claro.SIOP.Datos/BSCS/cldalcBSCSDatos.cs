using Claro.SIOP.DAAB; 
using Claro.SIOP.Configuracion; 
using System.Configuration; 
using System;

namespace Claro.SIOP.Datos
{
  
    
    public class cldalcBSCSDatos
    {
        protected string mAplicacion;
        private ClaroBDConfiguracion mConfiguracion;

        public cldalcBSCSDatos(string aplicacion)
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
                if ((mAplicacion == null || mAplicacion == string.Empty))
                {
                    throw new ApplicationException("No ha especificado el Key del Código de la Aplicacion");
                }
                string archivoConfig = LeerCodAplicacion;
                if ((archivoConfig == null || archivoConfig == string.Empty))
                {
                    throw new ApplicationException("No se encuentra el Key del Archivo de Configuracion");
                }

                mConfiguracion = BSCSConfigConexion.GetInstance(archivoConfig).Parametros;
            }
            return mConfiguracion;
        }

        public DAABRequest CreaRequest()
        {
            DAABRequest.TipoOrigenDatos obOrigen;
            if (Configuracion.Provider.IndexOf("ORA") > 0 || Configuracion.Provider == string.Empty)
            {
                obOrigen = DAABRequest.TipoOrigenDatos.ORACLE;
            }
            else
            {
                obOrigen = DAABRequest.TipoOrigenDatos.SQL;
            }
            return new DAABRequest(obOrigen, Configuracion.CadenaConexion);
        }

        public DAABRequest CreaRequestAccess()
        {
            return new DAABRequest(Configuracion.CadenaConexion);
        }

        protected string LeerCodAplicacion
        {
            get
            {
                return mAplicacion;// ConfigurationSettings.AppSettings[mAplicacion];
            }
        }

    }
}
