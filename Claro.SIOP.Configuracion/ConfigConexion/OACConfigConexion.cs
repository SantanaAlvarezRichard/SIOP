using System;
using System.Configuration;


namespace Claro.SIOP.Configuracion
{
    public class OACConfigConexion
    {
        private static ClaroBDConfiguracion mOAC;
        private static System.Threading.Mutex mMutex = new System.Threading.Mutex();
        private static OACConfigConexion mInstance;

        private OACConfigConexion(string aplicacion)
        {
            try
            {
                mOAC = new ClaroBDConfiguracion();
                /*string flag_prueba = ConfigurationManager.AppSettings["FlagPrueba"];
                if (flag_prueba == "1") //PARA TRABAJAR DESARROLLO
                    mOAC = DatoPrueba(aplicacion);
                else*/
                    mOAC = DatoProduccion(aplicacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*private ClaroBDConfiguracion DatoPrueba(string aplicacion)
        {
            if (aplicacion == "OACDB")
            {
                mOAC.BaseDatos = "OAC_DESA.TIM.COM.PE";
                mOAC.Usuario = "APPS";
                mOAC.Password = "APPS";
                mOAC.Servidor = string.Empty;
                mOAC.Provider = string.Empty;
                mOAC.MaxPoolSize = ConfigurationManager.AppSettings["SGAMaxPoolSize"];
                mOAC.MinPoolSize = ConfigurationManager.AppSettings["SGAMinPoolSize"];
                mOAC.ConnectionLifetime = ConfigurationManager.AppSettings["SGAConnectionLifetime"];
                mOAC.Pooling = ConfigurationManager.AppSettings["SGAPooling"];
        
            }
            return mOAC;
        }*/       
        private ClaroBDConfiguracion DatoProduccion(string aplicacion)
            {
            mOAC = new ClaroBDConfiguracion();
            Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
            Object obj = Activator.CreateInstance(Tipo);
            mOAC.BaseDatos = (string)Tipo.InvokeMember("BaseDatos", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mOAC.Usuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mOAC.Password = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });

                mOAC.Servidor = string.Empty;
                mOAC.Provider = string.Empty;
            mOAC.MaxPoolSize = ConfigurationManager.AppSettings["OACMaxPoolSize"];
            mOAC.MinPoolSize = ConfigurationManager.AppSettings["OACMinPoolSize"];
            mOAC.ConnectionLifetime = ConfigurationManager.AppSettings["OACConnectionLifetime"];
            mOAC.Pooling = ConfigurationManager.AppSettings["OACPooling"];
            return mOAC;
        }
        public static OACConfigConexion GetInstance(string aplicacion)
        {
            mMutex.WaitOne();
            if ((mInstance == null))
            {
                mInstance = new OACConfigConexion(aplicacion);
            }
            mMutex.ReleaseMutex();
            return mInstance;
        }

        public ClaroBDConfiguracion Parametros
        {
            get
            {
                return mOAC;
            }
        }
    }
}
