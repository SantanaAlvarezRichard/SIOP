using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;


namespace Claro.SIOP.Configuracion
{
    public class SIOPConfigConexion
    {
        private static ClaroBDConfiguracion mSIOP;
        private static System.Threading.Mutex mMutex = new System.Threading.Mutex();
        private static SIOPConfigConexion mInstance;

        private SIOPConfigConexion(string aplicacion)
        {
            try
            {
                mSIOP = new ClaroBDConfiguracion();
                /*string flag_prueba = ConfigurationManager.AppSettings["FlagPrueba"];
                if (flag_prueba == "1") //PARA TRABAJAR DESARROLLO
                    mSIOP = DatoPrueba(aplicacion);
                else*/
                    mSIOP = DatoProduccion(aplicacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*private ClaroBDConfiguracion DatoPrueba(string aplicacion)
        {
            if (aplicacion == "SIOPDB")
            {
                mSIOP.BaseDatos = "TORA10G_NEW.TIM.COM.PE";
                mSIOP.Usuario = "USRSIOP";
                mSIOP.Password = "usr2adm";
                mSIOP.Servidor = string.Empty;
                mSIOP.Provider = string.Empty;
                mSIOP.MaxPoolSize = ConfigurationManager.AppSettings["SIOPMaxPoolSize"];
                mSIOP.MinPoolSize = ConfigurationManager.AppSettings["SIOPMinPoolSize"];
                mSIOP.ConnectionLifetime = ConfigurationManager.AppSettings["SIOPConnectionLifetime"];
                mSIOP.Pooling = ConfigurationManager.AppSettings["SIOPPooling"];
            }
            return mSIOP;
        }*/
        private ClaroBDConfiguracion DatoProduccion(string aplicacion)
        {
            mSIOP = new ClaroBDConfiguracion();
            Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
            Object obj = Activator.CreateInstance(Tipo);
            mSIOP.BaseDatos = (string)Tipo.InvokeMember("BaseDatos", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mSIOP.Usuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mSIOP.Password = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });

            mSIOP.Servidor = string.Empty;
            mSIOP.Provider = string.Empty;
            mSIOP.MaxPoolSize = ConfigurationManager.AppSettings["SIOPMaxPoolSize"];
            mSIOP.MinPoolSize = ConfigurationManager.AppSettings["SIOPMinPoolSize"];
            mSIOP.ConnectionLifetime = ConfigurationManager.AppSettings["SIOPConnectionLifetime"];
            mSIOP.Pooling = ConfigurationManager.AppSettings["SIOPPooling"];
            return mSIOP;
        }
        public static SIOPConfigConexion GetInstance(string aplicacion)
        {
            mMutex.WaitOne();
            if ((mInstance == null))
            {
                mInstance = new SIOPConfigConexion(aplicacion);
            }
            mMutex.ReleaseMutex();
            return mInstance;
        }
        public ClaroBDConfiguracion Parametros
        {
            get
            {
                return mSIOP;
            }
        }
    }
}
