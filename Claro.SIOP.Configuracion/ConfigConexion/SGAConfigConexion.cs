using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;


namespace Claro.SIOP.Configuracion
{
    public class SGAConfigConexion
    {
        private static ClaroBDConfiguracion mSGA;
        private static System.Threading.Mutex mMutex = new System.Threading.Mutex();
        private static SGAConfigConexion mInstance;

        private SGAConfigConexion(string aplicacion)
        {
            try
            {
                mSGA = new ClaroBDConfiguracion();
                /*string flag_prueba = ConfigurationManager.AppSettings["FlagPrueba"];
                if (flag_prueba == "1") //PARA TRABAJAR DESARROLLO
                    mBSCS = DatoPrueba(aplicacion);
                else*/
                //mSGA = DatoProduccion(aplicacion);
                //mSGA = DatoPrueba(aplicacion);
                mSGA = DatoProduccion(aplicacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*
        private ClaroBDConfiguracion DatoPrueba(string aplicacion)
        {
            if (aplicacion == "SGADB")
            {
                mSGA.BaseDatos = "SGADBUAT";
                mSGA.Usuario = "it_consulta";
                mSGA.Password = "it_consulta2011";
                mSGA.Servidor = string.Empty;
                mSGA.Provider = string.Empty;
                mSGA.MaxPoolSize = ConfigurationManager.AppSettings["SGAMaxPoolSize"];
                mSGA.MinPoolSize = ConfigurationManager.AppSettings["SGAMinPoolSize"];
                mSGA.ConnectionLifetime = ConfigurationManager.AppSettings["SGAConnectionLifetime"];
                mSGA.Pooling = ConfigurationManager.AppSettings["SGAPooling"];

            }
            return mSGA;
        }
        */

        private ClaroBDConfiguracion DatoProduccion(string aplicacion)
        {
            mSGA = new ClaroBDConfiguracion();
            Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
            Object obj = Activator.CreateInstance(Tipo);
            mSGA.BaseDatos = (string)Tipo.InvokeMember("BaseDatos", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mSGA.Usuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mSGA.Password = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });

            mSGA.Servidor = string.Empty;
            mSGA.Provider = string.Empty;
            mSGA.MaxPoolSize = ConfigurationManager.AppSettings["SGAMaxPoolSize"];
            mSGA.MinPoolSize = ConfigurationManager.AppSettings["SGAMinPoolSize"];
            mSGA.ConnectionLifetime = ConfigurationManager.AppSettings["SGAConnectionLifetime"];
            mSGA.Pooling = ConfigurationManager.AppSettings["SGAPooling"];
            return mSGA;
        }
        public static SGAConfigConexion GetInstance(string aplicacion)
        {
            mMutex.WaitOne();
            if ((mInstance == null))
            {
                //mInstance = new BSCSConfigConexion(aplicacion);
                mInstance = new SGAConfigConexion(aplicacion);
            }
            mMutex.ReleaseMutex();
            return mInstance;
        }
        public ClaroBDConfiguracion Parametros
        {
            get
            {
                return mSGA;
            }
        }
    }
}
