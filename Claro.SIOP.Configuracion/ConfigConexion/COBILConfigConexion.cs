using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;


namespace Claro.SIOP.Configuracion
{
    public class COBILConfigConexion
    {
        private static ClaroBDConfiguracion mBDCobiling;
        private static System.Threading.Mutex mMutex = new System.Threading.Mutex();
        private static COBILConfigConexion mInstance;

        private COBILConfigConexion(string aplicacion)
        {
            try
            {
                mBDCobiling = new ClaroBDConfiguracion();
                //string flag_prueba = ConfigurationManager.AppSettings["FlagPrueba"];
                //if (flag_prueba == "1") //PARA TRABAJAR DESARROLLO
                //    mBDCobiling = DatoPrueba(aplicacion);
                //else
                    mBDCobiling = DatoProduccion(aplicacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //private ClaroBDConfiguracion DatoPrueba(string aplicacion)
        //{
        //    if (aplicacion == "COBILDB")
        //    {
        //        mBDCobiling.BaseDatos = "COBIL_DESA";
        //        mBDCobiling.Usuario = "USRSIOP";
        //        mBDCobiling.Password = "USRSIOP";
        //        mBDCobiling.Servidor = string.Empty;
        //        mBDCobiling.Provider = string.Empty;
        //        mBDCobiling.MaxPoolSize = ConfigurationManager.AppSettings["COBILMaxPoolSize"];
        //        mBDCobiling.MinPoolSize = ConfigurationManager.AppSettings["COBILMinPoolSize"];
        //        mBDCobiling.ConnectionLifetime = ConfigurationManager.AppSettings["COBILConnectionLifetime"];
        //        mBDCobiling.Pooling = ConfigurationManager.AppSettings["COBILPooling"];
        //    }
        //    return mBDCobiling;
        //}
         
        private ClaroBDConfiguracion DatoProduccion(string aplicacion)
        {
            mBDCobiling = new ClaroBDConfiguracion();
            Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
            Object obj = Activator.CreateInstance(Tipo);
            mBDCobiling.BaseDatos = (string)Tipo.InvokeMember("BaseDatos", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mBDCobiling.Usuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mBDCobiling.Password = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { aplicacion });
            mBDCobiling.Servidor = string.Empty;
            mBDCobiling.Provider = string.Empty;
            mBDCobiling.MaxPoolSize = ConfigurationManager.AppSettings["COBILMaxPoolSize"];
            mBDCobiling.MinPoolSize = ConfigurationManager.AppSettings["COBILMinPoolSize"];
            mBDCobiling.ConnectionLifetime = ConfigurationManager.AppSettings["COBILConnectionLifetime"];
            mBDCobiling.Pooling = ConfigurationManager.AppSettings["COBILPooling"];
            return mBDCobiling;
        }
        public static COBILConfigConexion GetInstance(string aplicacion)
        {
            mMutex.WaitOne();
            if ((mInstance == null))
            {
                mInstance = new COBILConfigConexion(aplicacion);
            }
            mMutex.ReleaseMutex();
            return mInstance;
        }
        public ClaroBDConfiguracion Parametros
        {
            get
            {
                return mBDCobiling;
            }
        }
    }
}
