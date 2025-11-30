using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SAP.Middleware.Connector;
using System.Configuration;
using Claro.Padmin.Common;

namespace SAPSystemConectar
{
    public class SAPSystemConectar : IDestinationConfiguration
    {
        public bool ChangeEventsSupported()
        {
            return true;

        }
        public event RfcDestinationManager.ConfigurationChangeHandler ConfigurationChanged;
        public RfcConfigParameters GetParameters(string destinationName)
        {
            RfcConfigParameters parms = new RfcConfigParameters();
            String strAplicacion, strCliente, strUsuario, strPassword;
            String strLanguage, strApplicationServer, strSistema;
            /*string flagPrueba = clsCommon.getValueFromConfig<String>("FlagPrueba");
            if ("1".Equals(flagPrueba))
            {
            strCliente = ConfigurationManager.AppSettings["CLIENTE_SAP2"];
            strUsuario = ConfigurationManager.AppSettings["USUARIO_SAP2"];//"USRSICAP";
            strPassword = ConfigurationManager.AppSettings["PASSWORD_SAP2"];//"12345678";
                /*}
                else
                {*/
                strAplicacion = ConfigurationManager.AppSettings["KEYSAP2"];
                Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
                Object obj = Activator.CreateInstance(Tipo);
                strCliente = (string)Tipo.InvokeMember("BaseDatos", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { strAplicacion });
                strUsuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { strAplicacion });
                strPassword = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { strAplicacion });
                /*}*/
            strLanguage = ConfigurationManager.AppSettings["IDIOMA_SAP2"];
            strApplicationServer = ConfigurationManager.AppSettings["SERVIDOR_SAP2"];
            strSistema = ConfigurationManager.AppSettings["SISTEMA_SAP2"];
            parms.Add(RfcConfigParameters.AppServerHost, strApplicationServer);
            parms.Add(RfcConfigParameters.SystemNumber, strSistema);
            parms.Add(RfcConfigParameters.User, strUsuario);
            parms.Add(RfcConfigParameters.Password, strPassword);
            parms.Add(RfcConfigParameters.Client, strCliente);
            parms.Add(RfcConfigParameters.Language, strLanguage);
            parms.Add(RfcConfigParameters.PoolSize, "10");
            parms.Add(RfcConfigParameters.PeakConnectionsLimit, "20"); //MaxPoolSize
            parms.Add(RfcConfigParameters.ConnectionIdleTimeout, "600");//IdleTimeout
            return parms;
        }
    }
}
