using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP;
using System.Configuration;
using log4net;
using Claro.SIOP.Common;

namespace Claro.SIOP.Datos
{
    public class cldalcBWConsultaLineaCuenta
    {
        //Proy-40018
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcBWConsultaLineaCuenta));
        private WS.WSConsultaLineaCuenta.ConsultaLineaCuentaWSService oConsultaLineaCuenta = new WS.WSConsultaLineaCuenta.ConsultaLineaCuentaWSService();

         public cldalcBWConsultaLineaCuenta()
        {            
            oConsultaLineaCuenta.Url = ConfigurationManager.AppSettings["url_ConsultaLineaCuentaWS"];
            oConsultaLineaCuenta.Credentials = System.Net.CredentialCache.DefaultCredentials;
            oConsultaLineaCuenta.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["timeOut_ConsultaLineaCuentaWS"]);
        }


         public void ConsultaCuenta(string strTipoConsulta, string strValorConsulta, ref string strResponseCode, ref string strResponseMsg)
        {
            log.Info("Inicio");

            string strMsg01 = string.Empty;
            string strMsg02 = string.Empty;
            string strMsg03 = string.Empty;
            string strMsg04 = string.Empty;
            string strMsg05 = string.Empty;

            WS.WSConsultaLineaCuenta.consultarLineaCuentaRequest objRequest = new WS.WSConsultaLineaCuenta.consultarLineaCuentaRequest();
            WS.WSConsultaLineaCuenta.consultarLineaCuentaResponse objResponse = new WS.WSConsultaLineaCuenta.consultarLineaCuentaResponse();


            try
            {
                strMsg01 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg01"]);
                strMsg02 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg02"]);
                strMsg03 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg03"]);
                strMsg04 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg04"]);
                strMsg05 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg05"]);

                objRequest.tipoConsulta = strTipoConsulta;
                objRequest.valorConsulta = strValorConsulta;
                objResponse = oConsultaLineaCuenta.consultarLineaCuenta(objRequest);

                strResponseCode = objResponse.rptaConsulta;

                log.InfoFormat("Respuesta de servicio: {0}", strResponseMsg);

                if (strResponseCode == "1") { strResponseMsg = strMsg01; }
                else if (strResponseCode == "0") { strResponseMsg = strMsg02; }
                else if (strResponseCode == "2") { strResponseMsg = strMsg03; }
                else if (strResponseCode == "-1") { strResponseMsg = strMsg04; }
                else if (strResponseCode == "-2") { strResponseMsg = strMsg05; }


            }
            catch (Exception ex)
            {
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();
            }
            finally
            {
                log.InfoFormat("Resultado: {0}", strResponseMsg);
                log.Info("Fin");
            }   
        
        }
    }
}
