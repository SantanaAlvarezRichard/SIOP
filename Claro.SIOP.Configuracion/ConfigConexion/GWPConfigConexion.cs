using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace Claro.SIOP.Configuracion
{
   public class GWPConfigConexion
    {

         private static ClaroBDConfiguracion mGWP;
        private static System.Threading.Mutex mMutex = new System.Threading.Mutex();
        private static GWPConfigConexion mInstance;

        private GWPConfigConexion(string aplicacion)
        {
            try
            {
                mGWP = new ClaroBDConfiguracion(); 
                mGWP = DatoProduccion(aplicacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private ClaroBDConfiguracion DatoProduccion(string aplicacion)
        {
            mGWP = new ClaroBDConfiguracion();
            Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
            Object obj = Activator.CreateInstance(Tipo);
            mGWP.BaseDatos = (string)Tipo.InvokeMember("BaseDatos", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mGWP.Usuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mGWP.Password = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });

            mGWP.Servidor = string.Empty;
            mGWP.Provider = string.Empty;
            mGWP.MaxPoolSize = ConfigurationManager.AppSettings["BSCSMaxPoolSize"];
            mGWP.MinPoolSize = ConfigurationManager.AppSettings["BSCSMinPoolSize"];
            mGWP.ConnectionLifetime = ConfigurationManager.AppSettings["BSCSConnectionLifetime"];
            mGWP.Pooling = ConfigurationManager.AppSettings["BSCSPooling"];
            return mGWP;
        }
        public static GWPConfigConexion GetInstance(string aplicacion)
        {
            mMutex.WaitOne();
            if ((mInstance == null))
            {             
                mInstance = new GWPConfigConexion(aplicacion);
            }
            mMutex.ReleaseMutex();
            return mInstance;
        }
        public ClaroBDConfiguracion Parametros
        {
            get
            {
                return mGWP;
            }
        }
    }
}
