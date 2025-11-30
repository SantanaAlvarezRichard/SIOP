using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;


namespace Claro.SIOP.Configuracion
{
    public class BSCSConfigConexion
    {
        private static ClaroBDConfiguracion mBSCS;
        private static System.Threading.Mutex mMutex = new System.Threading.Mutex();
        private static BSCSConfigConexion mInstance;

        private BSCSConfigConexion(string aplicacion)
        {
            try
            {
                mBSCS = new ClaroBDConfiguracion();
                /*string flag_prueba = ConfigurationManager.AppSettings["FlagPrueba"];
                if (flag_prueba == "1") //PARA TRABAJAR DESARROLLO
                    mBSCS = DatoPrueba(aplicacion);
                else*/
                    mBSCS = DatoProduccion(aplicacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*private ClaroBDConfiguracion DatoPrueba(string aplicacion)
        {
            if (aplicacion == "BSCSDB")
            {
                mBSCS.BaseDatos = "BSCS70_DESA.TIM.COM.PE";
                mBSCS.Usuario = "tim";
                mBSCS.Password = "tim";
                mBSCS.Servidor = string.Empty;
                mBSCS.Provider = string.Empty;
                mBSCS.MaxPoolSize = ConfigurationManager.AppSettings["BSCSMaxPoolSize"];
                mBSCS.MinPoolSize = ConfigurationManager.AppSettings["BSCSMinPoolSize"];
                mBSCS.ConnectionLifetime = ConfigurationManager.AppSettings["BSCSConnectionLifetime"];
                mBSCS.Pooling = ConfigurationManager.AppSettings["BSCSPooling"];

            }
            return mBSCS;
        }*/
        private ClaroBDConfiguracion DatoProduccion(string aplicacion)
        {
            mBSCS = new ClaroBDConfiguracion();
            Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
            Object obj = Activator.CreateInstance(Tipo);
            mBSCS.BaseDatos = (string)Tipo.InvokeMember("BaseDatos", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mBSCS.Usuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mBSCS.Password = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });

            mBSCS.Servidor = string.Empty;
            mBSCS.Provider = string.Empty;
            mBSCS.MaxPoolSize = ConfigurationManager.AppSettings["BSCSMaxPoolSize"];
            mBSCS.MinPoolSize = ConfigurationManager.AppSettings["BSCSMinPoolSize"];
            mBSCS.ConnectionLifetime = ConfigurationManager.AppSettings["BSCSConnectionLifetime"];
            mBSCS.Pooling = ConfigurationManager.AppSettings["BSCSPooling"];
            return mBSCS;
        }
        public static BSCSConfigConexion GetInstance(string aplicacion)
        {
            mMutex.WaitOne();
            if ((mInstance == null))
            {
                //mInstance = new BSCSConfigConexion(aplicacion);
                mInstance = new BSCSConfigConexion(aplicacion);
            }
            mMutex.ReleaseMutex();
            return mInstance;
        }
        public ClaroBDConfiguracion Parametros
        {
            get
            {
                return mBSCS;
            }
        }
    }
}
