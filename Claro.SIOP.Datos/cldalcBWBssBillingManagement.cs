using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP;
using System.Configuration;
using log4net;
using Claro.SIOP.Common;
using System.Xml.Serialization;
using System.Globalization;
using System.Runtime.InteropServices;
using System.IO;
using System.Diagnostics;
using System.Configuration;
using System.Xml;
using System.Net;

namespace Claro.SIOP.Datos
{
   public class cldalcBWBssBillingManagement
    {
        //Proy-40018
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcBWBssBillingManagement));     
        //UsernameToken oUserNameToken = null;
        public HttpWebRequest CreateWebRequest()
        {         

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["RutaWS_BssBillingManagement"]);
            request.Headers.Add("SOAPAction", "'" + ConfigurationManager.AppSettings["RutaWS_BssBillingManagement"] + "'");
            request.ContentType = "text/xml;charset=\"utf-8\"";
            request.Accept = "text/xml";
            request.Method = "POST";

            return request;
        }


        public void ActualizarFecha(string currentUser, string usuario, string clave, string strDocumento, DateTime FechaAmpliacion, ref string strResponseCode, ref string strResponseMsg)
        {

            HttpWebRequest request = CreateWebRequest();
        
            request.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["TimeOut_BssBillingManagement"].ToString());
            XmlDocument soapEnvelopeXml = new XmlDocument();

            IPAddress[] ipaddress = Dns.GetHostAddresses(Dns.GetHostName());
            string ipTransaccion = ipaddress.Where(x => x.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).FirstOrDefault().ToString();
            string vIdTransaccion = DateTime.Now.ToString("yyyyMMddHHmmssfff");      
            try
            {
                log.Info(string.Format("ActualizarFecha - Input : [{0}:{1}]","currentUser",currentUser));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "usuario", usuario));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "strDocumento", strDocumento));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "strFechaVencimiento", FechaAmpliacion));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "strFechaVencimientoFormato", FechaAmpliacion.ToString("s")));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "vIdTransaccion", vIdTransaccion));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "currentUser", currentUser));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "currentUser", currentUser));
                log.Info(string.Format("ActualizarFecha - Input: [{0}:{1}]", "FechaFormato", DateTime.UtcNow.ToString("s")));
              
                soapEnvelopeXml.LoadXml(@"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:v1='http://claro.com.pe/generic/messageFormat/v1.0/'>"+
                                        "<soap:Header xmlns:soap='http://schemas.xmlsoap.org/soap/envelope/'>"+
                                        "<wsse:Security xmlns:wsse='http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd'>"+
                                        "<wsse:UsernameToken>"+
                                        "<wsse:Username>" + usuario + "</wsse:Username>" +
                                        "<wsse:Password Type='http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText'>" + clave + "</wsse:Password>" +
                                        "</wsse:UsernameToken>"+
                                        "</wsse:Security>"+
                                        "<v1:HeaderRequest>" +
                                        "<country>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_country"].ToString() + "</country>" +
                                        "<language>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_language"].ToString() + "</language>" +
                                        "<consumer>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_consumer"].ToString() + "</consumer>" +
                                        "<system>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_system"].ToString() + "</system>" +
                                        "<modulo>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_modulo"].ToString() + "</modulo>" +
                                        "<pid>" + vIdTransaccion + "</pid>" +
                                        "<userId>"+ currentUser + "</userId>" +
                                        "<dispositivo>" + ipTransaccion + "</dispositivo>" +
                                        "<wsIp>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_wsIp"].ToString() + "</wsIp>" +
                                        "<operation>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_operation"].ToString() + "</operation>" +
                                        "<timestamp>" + DateTime.UtcNow.ToString("s") + "</timestamp>" +
                                        "<msgType>" + ConfigurationManager.AppSettings["DAT_BssBillingManagement_msgType"].ToString() + "</msgType>" +
                                        "<VarArg>   " +
                                            "<Arg>" +
                                               "<key>?</key>" +
                                               "<value>?</value>" +
                                            "</Arg>" +
                                        "</VarArg>" +
                                        "</v1:HeaderRequest>" +
                                        "<v2:headerRequest xmlns:v2='http://claro.com.pe/esb/data/commonBusinessEntities/claroGenericHeaders/v2/'>"+
                                        "<v2:channel>" + ConfigurationManager.AppSettings["NombreAplicativo"] + "</v2:channel>" +
                                        "<v2:idApplication>" + ConfigurationManager.AppSettings["CodAplicacion"] + "</v2:idApplication>" +
                                        "<v2:userApplication>USRSIOP</v2:userApplication>"+
                                        "<v2:userSession>" + currentUser  + "</v2:userSession>" +
                                        "<v2:idESBTransaction>" + vIdTransaccion + "</v2:idESBTransaction>" +
                                        "<v2:idBusinessTransaction>" + vIdTransaccion + "</v2:idBusinessTransaction>" +
                                        "<v2:startDate>" + DateTime.UtcNow.ToString("s") + "</v2:startDate>" +
                                        "<v2:additionalNode/>"+
                                        "</v2:headerRequest>"+
                                        "</soap:Header>"+
                                        "<soapenv:Body>"+
                                        "<v2:UpdateInvoiceDueDateRequestMessage xmlns:v2='http://claro.com.pe/esb/message/bssBillingManagement/updateInvoiceDueDate/v2/'>"+
                                        "<_customerBill>"+
                                        "<_partyBill>"+
                                        "<billNo>" + strDocumento + "</billNo>" +
                                        "</_partyBill>"+
                                        "<_customerBillSpec>"+
                                        "<_customerBillingCycle>"+
                                        "<billingDate>" + FechaAmpliacion.ToString("s") + "</billingDate>" +
                                        "</_customerBillingCycle>"+
                                        "</_customerBillSpec>"+
                                        "</_customerBill>"+
                                        "</v2:UpdateInvoiceDueDateRequestMessage>"+
                                        "</soapenv:Body>" +
                                        "</soapenv:Envelope>");

                using (Stream stream = request.GetRequestStream())
                {
                    soapEnvelopeXml.Save(stream);
                }

                using (WebResponse response = request.GetResponse())
                {
                    using (StreamReader rd = new StreamReader(response.GetResponseStream()))
                    {
                        string soapResult = rd.ReadToEnd();
                      
                        XmlDocument xmlCod = new XmlDocument();
                        xmlCod.LoadXml(soapResult);
                        XmlNamespaceManager manager = new XmlNamespaceManager(xmlCod.NameTable);

                        manager.AddNamespace("tns", "http://claro.com.pe/esb/message/bssBillingManagement/updateInvoiceDueDate/v2/");
                                       
                        XmlNodeList NodeCodRespuesta = xmlCod.SelectSingleNode("//tns:UpdateInvoiceDueDateResponseMessage", manager).SelectNodes("responseStatus/codeResponse");
                        XmlNodeList NodeMsgRespuesta = xmlCod.SelectSingleNode("//tns:UpdateInvoiceDueDateResponseMessage", manager).SelectNodes("responseStatus/descriptionResponse");

                        for (int i = 0; i < NodeCodRespuesta.Count; i++)
                        {
                            strResponseCode = NodeCodRespuesta[i].InnerText;
                            log.Info(string.Format("ActualizarFecha - OutPut: [{0}:{1}]", "strResponseCode", strResponseCode));
                        }

                        for (int i = 0; i < NodeMsgRespuesta.Count; i++)
                        {
                            strResponseMsg = NodeMsgRespuesta[i].InnerText;
                            log.Info(string.Format("ActualizarFecha - OutPut: [{0}:{1}]", "strResponseMsg", strResponseMsg));
                        }

                        if (strResponseCode != "0")
                        {
                            XmlNodeList NodeMsgRespuestaDetails = xmlCod.SelectSingleNode("//tns:UpdateInvoiceDueDateResponseMessage", manager).SelectNodes("responseStatus/errorDetails/errorDescription");

                            for (int i = 0; i < NodeMsgRespuestaDetails.Count; i++)
                            {
                                strResponseMsg = NodeMsgRespuestaDetails[i].InnerText;
                                log.Info(string.Format("ActualizarFecha - OutPut: [{0}:{1}]", "strResponseMsg", strResponseMsg));
                            }
                        }
                  
                    }
                }
     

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
