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
    public class cldalcBWConsultaLineaCuentaCBIO
    {
        
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcBWConsultaLineaCuenta));
        private WS.ConsultaLineaCuentaCBIOWS.ConsultaLineaCuentaWSService oConsultaLineaCuenta = new WS.ConsultaLineaCuentaCBIOWS.ConsultaLineaCuentaWSService();

        public cldalcBWConsultaLineaCuentaCBIO()
        {
            log.Info(ConfigurationManager.AppSettings["url_ConsultaLineaCuentaCBIOWS"]);
            oConsultaLineaCuenta.Url = ConfigurationManager.AppSettings["url_ConsultaLineaCuentaCBIOWS"];            
            oConsultaLineaCuenta.Credentials = System.Net.CredentialCache.DefaultCredentials;
            oConsultaLineaCuenta.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["timeOut_ConsultaLineaCuentaCBIOWS"]);
        }


        public void ConsultaCuenta(string strTipoConsulta, string strValorConsulta,ref string strcodCuenta, ref string strResponseCode, ref string strResponseMsg)
        {
            log.Info("Inicio");

            string strMsg01 = string.Empty;
            string strMsg02 = string.Empty;
            string strMsg03 = string.Empty;
            string strMsg04 = string.Empty;
            string strMsg05 = string.Empty;
            Claro.SIOP.WS.ConsultaLineaCuentaCBIOWS.ItmType oCursor = new Claro.SIOP.WS.ConsultaLineaCuentaCBIOWS.ItmType(); 
            WS.ConsultaLineaCuentaCBIOWS.consultarLineaCuentaRequest objRequest = new WS.ConsultaLineaCuentaCBIOWS.consultarLineaCuentaRequest();
            WS.ConsultaLineaCuentaCBIOWS.consultarLineaCuentaResponse objResponse = new WS.ConsultaLineaCuentaCBIOWS.consultarLineaCuentaResponse();


            try
            {
                strMsg01 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg01"]);
                strMsg02 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg02"]);
                strMsg03 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg03"]);
                strMsg04 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg04"]);
                strMsg05 = Funciones.CheckStr(ConfigurationManager.AppSettings["ConsultaLineaCuentaWSMsg05"]);
                log.InfoFormat("TipoConsulta: {0}", strTipoConsulta);
                objRequest.tipoConsulta = strTipoConsulta;
                log.InfoFormat("ValorConsulta: {0}", strValorConsulta);
                objRequest.valorConsulta = strValorConsulta;
                objResponse = oConsultaLineaCuenta.consultarLineaCuenta(objRequest);

                strResponseCode = objResponse.rptaConsulta;
                oCursor = objResponse.cursorDatos[0];
                strcodCuenta = oCursor.codCuenta;
                log.InfoFormat("Respuesta de servicio: {0}", strResponseMsg);

                if (strResponseCode == "1") { strResponseMsg = strMsg01; }
                else if (strResponseCode == "0") { strResponseMsg = strMsg02; }
                else if (strResponseCode == "2") { strResponseMsg = strMsg03; }
                else if (strResponseCode == "-1") { strResponseMsg = strMsg04; }
                else if (strResponseCode == "-2") { strResponseMsg = strMsg05; }


            }
            catch (Exception ex)
            {
                strResponseCode = "0";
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
