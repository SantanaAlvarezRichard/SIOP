using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using System.Data.OracleClient;
using log4net;
using System.Xml;
using System.Net;
using System.Xml.Serialization;
using System.Globalization;
using System.Runtime.InteropServices;
using System.IO;
using System.Diagnostics;
using System.Configuration;


namespace Claro.SIOP.Datos
{
    public class cldalcPortabilidad
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcPortabilidad));

        public List<clbeClientePortado> GetDatosClientePortOut(string TipoDoc, string NroDoc, string NroLinea, ref string codRespuesta, ref string msgRespuesta)
        {
            List<clbeClientePortado> lstClientesPort = new List<clbeClientePortado>();

            IDataReader dr = null;
        



            DAABRequest.Parameter[] arrParam = {                                                    
                                                    new DAABRequest.Parameter("P_TIPO_BUSQ" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FECHA_INI" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FECHA_FIN" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_NRO_LINEA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_TIPO_DOC" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_NRO_DOC" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CURSOR", DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_CODE_RESULT", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_MENS_RESULT", DbType.String,ParameterDirection.Output)
                                                   };


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            arrParam[0].Value = "2";
            arrParam[3].Value = NroLinea;
            arrParam[4].Value = TipoDoc;
            arrParam[5].Value = NroDoc;

            cldalcGWPDatos obj = new cldalcGWPDatos(cldalcGWP.BD_GWP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcGWP.PKG_PORTA_COBRANZA + ".PORTASS_REPORTE_PORTA_COBRA";

            obRequest.Parameters.AddRange(arrParam);

            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                codRespuesta = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[7]).Value);
                msgRespuesta = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[8]).Value);

                log.Info(String.Format(String.Concat("[GetDatosClientePortOut] - cldalcPortabilidad - codRespuesta: ", codRespuesta)));
                log.Info(String.Format(String.Concat("[GetDatosClientePortOut] - cldalcPortabilidad - msgRespuesta: ", msgRespuesta)));


                while (dr.Read())
                {
                    var ClientePort = new clbeClientePortado
                    {
                        Cliente = Funciones.CheckStr(dr["PORTAV_NOMBRE_ABONADO"]),
                        TipoDocumentoIden = Funciones.CheckStr(dr["PORTAC_TIPO_DOCUMENTO"]),
                        NroDocumentoIden = Funciones.CheckStr(dr["PORTAV_NUMERO_DOCUMENTO"]),
                        NroLinea = Funciones.CheckStr(dr["PORTAV_NUMERO_A_PORTAR"]),
                        TipoPort = Funciones.CheckStr(dr["PORTAV_TIPO_PORTA"]),
                        OperadorCedente = Funciones.CheckStr(dr["PORTAC_CEDENTE"]),
                        OperadorReceptor = Funciones.CheckStr(dr["PORTAC_RECEPTOR"]),
                        FechaPortabilidad= Funciones.CheckStr(dr["PORTAT_FECHA_EJECUCION"]),
                        Deuda = "0.00",
                        Recibo = ""

                    };
                    lstClientesPort.Add(ClientePort);
                }

            }

            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "GetDatosClientePortOut", "Error", ex.Message.ToString()));
                codRespuesta = "-99";
                msgRespuesta = ex.Message.ToString();
                lstClientesPort = null;
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return lstClientesPort;
        }


        public clbeClientePortado GetDeudaPortOut(string NroLinea, string FlagDisputa, int Monto, int Antiguedad, ref string strResponseCode, ref string strResponseMsg)
        {
            clbeClientePortado ClientesPort = null;

            IDataReader dr = null;
            string codRespuesta = string.Empty;
            string msgRespuesta = string.Empty;
            string FlagReclamo = string.Empty;
            string deuda = string.Empty;
            string fecha_vcto = string.Empty;



            DAABRequest.Parameter[] arrParam = {                                                    
                                                    new DAABRequest.Parameter("pv_linea" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pv_cuenta" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pv_flag_disputa" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pn_monto" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pn_antiguedad" ,DbType.Int32 ,ParameterDirection.Input),                                                                                                 
                                                    new DAABRequest.Parameter("xv_flag", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("xn_deuda", DbType.Decimal,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("xc_cons_port_out", DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("pd_fecha_vcto", DbType.Date,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("xv_status", DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("xv_message", DbType.String,ParameterDirection.Output)
                                                   };


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            arrParam[0].Value = NroLinea;
            arrParam[2].Value = FlagDisputa;
            arrParam[3].Value = Monto;
            arrParam[4].Value = Antiguedad;

            

            cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcOAC.TS_OAC_ONE_GEST_PORT_PKG + ".PR_CONSULTAR_DEUDA_PORT_OUT";

           obRequest.Parameters.AddRange(arrParam);

            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[10]).Value);
                log.Info(String.Format(String.Concat("[GetDeudaPortOut] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[9]).Value);
                log.Info(String.Format(String.Concat("[GetDeudaPortOut] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));

                if (strResponseCode == "0")
                {


                    while (dr.Read())
                    {

                        ClientesPort = new clbeClientePortado()
                        {
                            NroLinea = NroLinea,
                            Recibo = Funciones.CheckStr(dr["NRO_DOCUMENTO"]),
                            Deuda = Funciones.CheckStr(dr["MONTO_DEUDA"]),
                            FlagDisputa = ((Funciones.CheckInt(dr["MONTO_DISPUTA"]) > 0 ? "1" : "0")),
                            DeudaDisputa = Funciones.CheckStr(dr["MONTO_DISPUTA"]),
                            FechaEmision = Funciones.CheckStr(dr["EMISION"]),
                            FechaVcto = Funciones.CheckStr(dr["VENCIMIENTO"])
                        };
                    }
                }

            }

            catch (Exception ex)
            {
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();
                log.Info(String.Format("[0]-[1]:[2]", "GetDeudaPortOut", "Error", ex.Message.ToString()));
                ClientesPort = null;
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return ClientesPort;
        }


        public HttpWebRequest CreateWebRequest()
        {

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["RutaWS_bssAgreementManagement"]);
            request.Headers.Add("SOAPAction", "'" + ConfigurationManager.AppSettings["RutaWS_bssAgreementManagement"] + "'");
            request.ContentType = "text/xml;charset=\"utf-8\"";
            request.Accept = "text/xml";
            request.Method = "POST";

            return request;
        }

        public clbeClientePortado retrieveSubscriptions(string NroLinea, string currentUser, string usuario, string clave, ref string strResponseCode, ref string strResponseMsg)
        {

            HttpWebRequest request = CreateWebRequest();

            clbeClientePortado ClientePort = null;

            request.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["TimeOut_bssAgreementManagement"].ToString());
            XmlDocument soapEnvelopeXml = new XmlDocument();

            IPAddress[] ipaddress = Dns.GetHostAddresses(Dns.GetHostName());
            string ipTransaccion = ipaddress.Where(x => x.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).FirstOrDefault().ToString();
            string vIdTransaccion = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            try
            {
                log.Info(string.Format("retrieveSubscriptions - Input : [{0}:{1}]", "currentUser", currentUser));
                log.Info(string.Format("retrieveSubscriptions - Input: [{0}:{1}]", "usuario", usuario));
                log.Info(string.Format("retrieveSubscriptions - Input: [{0}:{1}]", "NroLinea", NroLinea));
                log.Info(string.Format("retrieveSubscriptions - Input: [{0}:{1}]", "vIdTransaccion", vIdTransaccion));
                log.Info(string.Format("retrieveSubscriptions - Input: [{0}:{1}]", "currentUser", currentUser));
                log.Info(string.Format("retrieveSubscriptions - Input: [{0}:{1}]", "currentUser", currentUser));
                log.Info(string.Format("retrieveSubscriptions - Input: [{0}:{1}]", "FechaFormato", DateTime.UtcNow.ToString("s")));

                  soapEnvelopeXml.LoadXml(@"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:v2='http://claro.com.pe/esb/data/commonBusinessEntities/claroGenericHeaders/v2/' xmlns:v1='http://claro.com.pe/esb/message/bssAgreementManagement/retrieveSubscriptions/v2/' xmlns:v3='http://claro.com.pe/generic/messageFormat/v1.0/'>" +
                                           "<soapenv:Header>" +
                                              "<wsse:Security xmlns:wsse='http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd'>" +
                                                 "<wsse:UsernameToken>" +
                                                    "<wsse:Username>" + usuario + "</wsse:Username>" +
                                                    "<wsse:Password Type='http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText'>" + clave + "</wsse:Password>" +
                                                 "</wsse:UsernameToken>" +
                                              "</wsse:Security>" +
                                              "<v2:headerRequest>" +
                                                 "<v2:channel>" + ConfigurationManager.AppSettings["NombreAplicativo"] + "</v2:channel>" +
                                                 "<v2:idApplication>" + ConfigurationManager.AppSettings["CodAplicacion"] + "</v2:idApplication>" +
                                                 "<v2:userApplication>SIOP</v2:userApplication>" +
                                                 "<v2:userSession>" + currentUser + "</v2:userSession>" +
                                                 "<v2:idESBTransaction>" + vIdTransaccion + "</v2:idESBTransaction>" +
                                                 "<v2:idBusinessTransaction>" + vIdTransaccion + "</v2:idBusinessTransaction>" +
                                                 "<v2:startDate>" + DateTime.UtcNow.ToString("s") + "</v2:startDate>" +
                                                 "<v2:additionalNode/>" +
                                              "</v2:headerRequest>" +
                                              "<v3:HeaderRequest>" +
                                                 "<country>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_country"].ToString() + "</country>" +
                                                 "<language>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_language"].ToString() + "</language>" +
                                                 "<consumer>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_consumer"].ToString() + "</consumer>" +
                                                 "<system>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_system"].ToString() + "</system>" +
                                                 "<modulo>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_modulo"].ToString() + "</modulo>" +
                                                 "<pid>" + vIdTransaccion + "</pid>" +
                                                 "<userId>" + currentUser + "</userId>" +
                                                 "<dispositivo>" + ipTransaccion + "</dispositivo>" +
                                                 "<wsIp>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_wsIp"].ToString() + "</wsIp>" +
                                                 "<operation>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_operation"].ToString() + "</operation>" +
                                                 "<timestamp>" + DateTime.UtcNow.ToString("s") + "</timestamp>" +
                                                 "<msgType>" + ConfigurationManager.AppSettings["DAT_bssAgreementManagement_msgType"].ToString() + "</msgType>" +
                                              "</v3:HeaderRequest>" +
                                           "</soapenv:Header>" +
                                           "<soapenv:Body>" +
                                              "<v2:RetrieveSubscriptionsRequestMessage xmlns:v2='http://claro.com.pe/esb/message/bssAgreementManagement/retrieveSubscriptions/v2/'>" +
                                                 "<_customer>" +
                                                    "<_partyOrderItem>" +
                                                       "<_product>" +
                                                          "<_productOffering>" +
                                                             "<_partyProfileType>" +
                                                                "<ID>" + NroLinea + "</ID>" +
                                                             "</_partyProfileType>" +
                                                          "</_productOffering>" +
                                                       "</_product>" +
                                                    "</_partyOrderItem>" +
                                                 "</_customer>" +
                                              "</v2:RetrieveSubscriptionsRequestMessage>" +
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
                        string codRespuestaDP = string.Empty;
                        string msgRespuestaDP = string.Empty;
                        string codRespuestaWS = string.Empty;
                        string msgRespuestaWS = string.Empty;
                        string customerIdWS = string.Empty;
                        string estadoWS = string.Empty;
                        string fechaDesacWS = string.Empty;

                        XmlDocument xmlCod = new XmlDocument();
                        xmlCod.LoadXml(soapResult);
                        XmlNamespaceManager managerDP = new XmlNamespaceManager(xmlCod.NameTable);

                        managerDP.AddNamespace("v1", "http://claro.com.pe/generic/messageFormat/v1.0/");

                        XmlNodeList NodeCodRespuestaDP = xmlCod.SelectSingleNode("//v1:HeaderResponse", managerDP).SelectNodes("Status/code");
                        XmlNodeList NodeMsgRespuestaDP = xmlCod.SelectSingleNode("//v1:HeaderResponse", managerDP).SelectNodes("Status/message");

                        for (int i = 0; i < NodeCodRespuestaDP.Count; i++)
                        {
                            codRespuestaDP = NodeCodRespuestaDP[i].InnerText;
                            log.Info(string.Format("retrieveSubscriptions - OutPut: [{0}:{1}]", "codRespuestaDP", codRespuestaDP));
                        }

                        for (int i = 0; i < NodeMsgRespuestaDP.Count; i++)
                        {
                            msgRespuestaDP = NodeMsgRespuestaDP[i].InnerText;
                            log.Info(string.Format("retrieveSubscriptions - OutPut: [{0}:{1}]", "msgRespuestaDP", msgRespuestaDP));
                        }

                        if (codRespuestaDP == "0")
                        {

                            XmlNamespaceManager managerDetails = new XmlNamespaceManager(xmlCod.NameTable);

                            managerDetails.AddNamespace("S", "http://claro.com.pe/esb/message/bssAgreementManagement/retrieveSubscriptions/v2/");
                            managerDetails.AddNamespace("ns0", "http://claro.com.pe/esb/message/bssAgreementManagement/retrieveSubscriptions/v2/");
                            managerDetails.AddNamespace("env", "http://schemas.xmlsoap.org/soap/envelope/");
                            managerDetails.AddNamespace("wsa", "http://www.w3.org/2005/08/addressing");

                            XmlNodeList NodeCodRespuestaWS = xmlCod.SelectSingleNode("//S:RetrieveSubscriptionsResponseMessage", managerDetails).SelectNodes("responseStatus/codeResponse");
                            XmlNodeList NodeMsgRespuestaWS = xmlCod.SelectSingleNode("//S:RetrieveSubscriptionsResponseMessage", managerDetails).SelectNodes("responseStatus/descriptionResponse");
                            XmlNodeList CustomerIdWS = xmlCod.SelectSingleNode("//S:RetrieveSubscriptionsResponseMessage", managerDetails).SelectNodes("responseData/_subscriptionsType/_customer/ID");
                            XmlNodeList EstadoWS = xmlCod.SelectSingleNode("//S:RetrieveSubscriptionsResponseMessage", managerDetails).SelectNodes("responseData/_subscriptionsType/_customer/_customerAccount/_partyRole/status");
                            XmlNodeList FechaDesacWS = xmlCod.SelectSingleNode("//S:RetrieveSubscriptionsResponseMessage", managerDetails).SelectNodes("responseData/_subscriptionsType/_customer/_customerAccount/_partyRole/_partyRoleProductOffering/_agreementItem/_agreement/interactionDate/endDateTime");

                            for (int i = 0; i < NodeCodRespuestaWS.Count; i++)
                            {
                                codRespuestaWS = NodeCodRespuestaWS[i].InnerText;
                                log.Info(string.Format("retrieveSubscriptions - OutPut: [{0}:{1}]", "codRespuestaWS", codRespuestaWS));
                            }

                            for (int i = 0; i < NodeMsgRespuestaWS.Count; i++)
                            {
                                msgRespuestaWS = NodeMsgRespuestaWS[i].InnerText;
                                log.Info(string.Format("retrieveSubscriptions - OutPut: [{0}:{1}]", "msgRespuestaWS", msgRespuestaWS));
                            }

                            if (codRespuestaWS == "0")
                            {
                                for (int i = 0; i < CustomerIdWS.Count; i++)
                                {
                                    customerIdWS = CustomerIdWS[i].InnerText;
                                    log.Info(string.Format("retrieveSubscriptions - OutPut: [{0}:{1}]", "customerIdWS", customerIdWS));
                                }

                                for (int i = 0; i < EstadoWS.Count; i++)
                                {
                                    estadoWS = EstadoWS[i].InnerText;
                                    log.Info(string.Format("retrieveSubscriptions - OutPut: [{0}:{1}]", "estadoWS", estadoWS));
                                }

                                for (int i = 0; i < FechaDesacWS.Count; i++)
                                {
                                    fechaDesacWS = FechaDesacWS[i].InnerText;
                                    log.Info(string.Format("retrieveSubscriptions - OutPut: [{0}:{1}]", "fechaDesacWS", fechaDesacWS));
                                }


                                ClientePort = new clbeClientePortado()
                                {
                                    NroLinea = NroLinea,
                                    CustomerId = customerIdWS,
                                    Estado = estadoWS,
                                    FechaDesacLinea = fechaDesacWS
                                };

                            }

                            strResponseCode = codRespuestaWS;
                            strResponseMsg = msgRespuestaWS;
                         
                        }
                        else
                        {
                            strResponseCode = codRespuestaDP;
                            strResponseMsg = msgRespuestaDP;
                        
                        }

                    }
                }

                return ClientePort;
            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "retrieveSubscriptions", "Error", ex.Message.ToString()));
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();
                return null;
            }
            finally
            {
                log.InfoFormat("Resultado: {0}", strResponseMsg);
                log.Info("Fin");
            }          
        
        
        }

        public List<clbeParametroDet> GetParametros(string GrupoParametro, ref string strResponseCode, ref string strResponseMsg)
        {

            List<clbeParametroDet> lstParametros = new List<clbeParametroDet>();

            IDataReader dr = null;
            string codRespuesta = string.Empty;
            string msgRespuesta = string.Empty;


            DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("K_COD_PARAMETRO", DbType.String,50, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)};

            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            arrParam[0].Value = GrupoParametro;

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_REPORTES + ".SIOPSS_CONSULTA_TBL_PARAM";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[2]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[3]).Value);
           
                log.Info(String.Format(String.Concat("[GetParametros] - cldalcPortabilidad - msgRespuesta: ", msgRespuesta)));


                while (dr.Read())
                {
                    var oParam = new clbeParametroDet
                    {
                        VALOR = Funciones.CheckStr(dr["VALOR"]),
                        DES_PARAMETRO_DET = Funciones.CheckStr(dr["DES_PARAMETRO_DET"]),
                        COM_PARAMETRO_DET = Funciones.CheckStr(dr["COM_PARAMETRO_DET"])
                    };
                  
                    lstParametros.Add(oParam);
                }

            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "GetParametros", "Error", ex.Message.ToString()));
                lstParametros = null;
                strResponseCode = "-99";
                strResponseMsg = Funciones.CheckStr(ex.Message.ToString());
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return lstParametros;

        }


        public void RegistrarClientePortado(clbeClientePortado oCliente , string currentUser, ref string strResponseCode, ref string strResponseMsg)
        {

     
            DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_CUSTOMER_ID", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_RAZON_SOCIAL", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_TIPO_DOC_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_NRO_DOC_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_LINEA", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_NRO_RECIBO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DEUDA", DbType.Decimal, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_MONTO_DISPUTA", DbType.Decimal, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHA_PORTA", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHA_DESAC", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_FECHA_VENC", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_CANTIDAD_LINEAS", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_OPERADOR_CEDENTE", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_OPERADOR_RECEPTOR", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_SERVICIOS", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_RECLAMOS", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_TIPO_PORTA", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_MOTIVO_DESAC", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                    
                                                     new DAABRequest.Parameter("PO_COD_RESULTADO", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSG_RESULTADO", DbType.String, ParameterDirection.Output)};

            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            arrParam[0].Value = oCliente.CustomerId;
            arrParam[1].Value = oCliente.Cliente;
            arrParam[2].Value = oCliente.TipoDocumentoIden;
            arrParam[3].Value = oCliente.NroDocumentoIden;
            arrParam[4].Value = oCliente.NroLinea;
           
            arrParam[6].Value = oCliente.Deuda;
            arrParam[7].Value = (oCliente.TipoPort == "PORTIN" ? "0.00" : oCliente.DeudaDisputa); 
            arrParam[8].Value = oCliente.FechaPortabilidad;

            if (oCliente.TipoPort != "PORTIN")
            {
                arrParam[5].Value = oCliente.Recibo;
                arrParam[9].Value = Convert.ToDateTime(oCliente.FechaDesacLinea);
                arrParam[10].Value = Convert.ToDateTime(oCliente.FechaVcto);
            }
                                
            arrParam[11].Value = 1;
            arrParam[12].Value = oCliente.OperadorCedente;
            arrParam[13].Value = oCliente.OperadorReceptor;
            arrParam[14].Value = "0";
            arrParam[15].Value = (oCliente.TipoPort == "PORTIN" ? "0" : oCliente.FlagDisputa);
            arrParam[16].Value = (oCliente.TipoPort == "PORTIN" ? "2" : "1");       
            arrParam[18].Value = currentUser;

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".PORSI_REG_CLIENTES_PORTADOS";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[19]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[20]).Value);


                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));
                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));


            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "RegistrarClientePortado", "Error", ex.Message.ToString()));
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();
             
            }
            finally
            {               
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

         
        }


        public void RegistrarProcesoPorta(ref clbeProcesoPorta oProceso, ref string strResponseCode, ref string strResponseMsg)
        {
            
            DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_PORTCN_TIPO_PROCESO", DbType.Int32, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_PORTCD_FECHA_INICIAL", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTCD_FECHA_FINAL", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTCN_NUM_REGISTROS", DbType.Int32, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_PORTCV_NOMBRE_ARCHIVO", DbType.String, ParameterDirection.Input),  
                                                     new DAABRequest.Parameter("PI_PORTCV_USUARIO", DbType.String, ParameterDirection.Input),  
                                                     new DAABRequest.Parameter("PO_COD_ERROR", DbType.String, ParameterDirection.Output),                                                    
                                                     new DAABRequest.Parameter("PO_MSG_ERROR", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_PROCESO_ID", DbType.Int32, ParameterDirection.Output)};

            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            arrParam[0].Value = oProceso.tipoProceso;

            if (oProceso.tipoProceso == 1)
            {
                arrParam[4].Value = oProceso.nombreArchivo;
            }
            else
            {
                arrParam[1].Value = oProceso.fechaInicial;
                arrParam[2].Value = oProceso.fechaFinal;
            }

            arrParam[3].Value = oProceso.nroRegistros;
            arrParam[5].Value = oProceso.usuarioReg;



            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".GTPORTI_REGISTRAR_CAB";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[6]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[7]).Value);
                oProceso.procesoId = Funciones.CheckInt(((IDataParameter)obRequest.Parameters[8]).Value);
             

                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));
                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));
                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - oProceso.procesoId: ", oProceso.procesoId)));


            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "RegistrarProcesoPorta", "Error", ex.Message.ToString()));
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();

            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }


        }

        public void RegistrarDetallePorta(clbeClientePortado oProceso, ref string strResponseCode, ref string strResponseMsg)
        {

            DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_PORTCN_ID", DbType.Int32, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_PORTDN_ID_DET", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_ORIGEN", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_CUSTOMER_ID", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_PORTDV_CUSTNUM", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_CO_ID", DbType.String, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_PORTDV_SOL_PORTA", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_NOMBRES", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_NRO_DOC", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_PORTDV_TELEFONO_PORT", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_ESTADO_LINEA", DbType.String, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_PORTDN_NRO_LINEAS", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_OPER_CEDENTE", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_OPER_RECEPTOR", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_PORTDD_FECHA_PORTA", DbType.Date, ParameterDirection.Input),                                                 
                                                     new DAABRequest.Parameter("PI_PORTDN_COD_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_OBSERVACION", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_USUARIO_REG", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_COD_ERROR", DbType.String, ParameterDirection.Output),                                                    
                                                     new DAABRequest.Parameter("PO_MSG_ERROR", DbType.String, ParameterDirection.Output)};
                                                   

            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            arrParam[0].Value = oProceso.ProcesoId;
            arrParam[1].Value = oProceso.ProcesoDetId;
            arrParam[2].Value = oProceso.Origen; 
            arrParam[3].Value = oProceso.CustomerId;
            arrParam[4].Value = oProceso.Custnum;
            arrParam[5].Value = oProceso.CoId;
            arrParam[6].Value = oProceso.SolicitudPorta;
            arrParam[7].Value = oProceso.Cliente;
            arrParam[8].Value = oProceso.NroDocumentoIden;
            arrParam[9].Value = oProceso.NroLinea;
            arrParam[10].Value = oProceso.EstadoLinea;
            arrParam[11].Value = oProceso.CantidadLineas;
            arrParam[12].Value = oProceso.OperadorCedente;
            arrParam[13].Value = oProceso.OperadorReceptor;

            if(oProceso.FechaPortabilidad != null){
                arrParam[14].Value = Convert.ToDateTime(oProceso.FechaPortabilidad);  
            }
                    
            arrParam[15].Value = oProceso.FlagEstadoError;
            arrParam[16].Value = oProceso.DescEstadoError;
            arrParam[17].Value = oProceso.Usuario;

            
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".GTPORTI_REGISTRAR_DET";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[18]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[19]).Value);
            

                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));
                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));
            

            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "RegistrarDetallePorta", "Error", ex.Message.ToString()));
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();

            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }


        }

        public void RegistrarDetalleRecibo(int procesoId, int detProcesoId, clbeRecibosPortabilidad oRecibo, ref string strResponseCode, ref string strResponseMsg)
        {

            DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_PORTCN_ID", DbType.Int32, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_PORTDN_ID_DET", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDV_RECIBO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDD_FECHA_EMISION", DbType.DateTime, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_PORTDD_FECHA_VCTO", DbType.DateTime, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_PORTDN_MNTO_ORIGINAL", DbType.Double, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_PORTDN_MNTO_RECLAMO", DbType.Double, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_PORTDN_MNTO_SALDO", DbType.Double, ParameterDirection.Input),  
                                                     new DAABRequest.Parameter("PI_PORTDV_USUARIO_REG", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_COD_ERROR", DbType.String, ParameterDirection.Output),                                                    
                                                     new DAABRequest.Parameter("PO_MSG_ERROR", DbType.String, ParameterDirection.Output)};


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            arrParam[0].Value = procesoId;
            arrParam[1].Value = detProcesoId;
            arrParam[2].Value = oRecibo.Recibo;

            if (oRecibo.FechaEmision != null)
            {
                arrParam[3].Value = Convert.ToDateTime(oRecibo.FechaEmision);
            }

            if (oRecibo.FechaVcto != null)
            {
                arrParam[4].Value = Convert.ToDateTime(oRecibo.FechaVcto);
            }

            arrParam[5].Value = Math.Round(oRecibo.MontoRecibo, 2);
            arrParam[6].Value =  Math.Round(oRecibo.MontoReclamoSoles,2);
            arrParam[7].Value = Math.Round(oRecibo.MontoSaldoSoles, 2);
            arrParam[8].Value = oRecibo.UsuarioReg;


            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".GTPORTI_REGISTRAR_RECIBO";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[9]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[10]).Value);


                log.Info(String.Format(String.Concat("[RegistrarDetalleRecibo] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));
                log.Info(String.Format(String.Concat("[RegistrarDetalleRecibo] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));


            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "RegistrarDetalleRecibo", "Error", ex.Message.ToString()));
                strResponseCode = "2";
                strResponseMsg = "Error al Registrar Recibo";

            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }


        }


        public void ActualizarProcesoPortaCab(clbeProcesoPorta oProceso, ref string strResponseCode, ref string strResponseMsg)
        {

            DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_PORTCN_ID", DbType.Int32, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_PROCESO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_OBSERVACION", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_NRO_REGISTROS", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_COD_ERROR", DbType.String, ParameterDirection.Output),                                                    
                                                     new DAABRequest.Parameter("PO_MSG_ERROR", DbType.String, ParameterDirection.Output)};


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            arrParam[0].Value = oProceso.procesoId;
            arrParam[1].Value = oProceso.tipoProceso;
            arrParam[2].Value = oProceso.estado;
            arrParam[3].Value = oProceso.observacion;
            arrParam[4].Value = oProceso.nroRegistros;
       

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".GTPORTU_ACTUALIZAR_CAB";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[6]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[7]).Value);


                log.Info(String.Format(String.Concat("[RegistrarDetalleRecibo] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));
                log.Info(String.Format(String.Concat("[RegistrarDetalleRecibo] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));


            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "ActualizarProcesoPortaCab", "Error", ex.Message.ToString()));
                strResponseCode = "2";
                strResponseMsg = "Error al actualizar Cabecera del Proceso";

            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }


        }

        public List<clbeProcesoPorta> ConsultarPortaCabecera(int? procesoId, int tipoPorta, DateTime? fechaDesde, DateTime? fechaHasta, ref string strResponseCode, ref string strResponseMsg)
        {
            List<clbeProcesoPorta> lstProcesos = new List<clbeProcesoPorta>();
           
            IDataReader dr = null;

            DAABRequest.Parameter[] arrParam = {                                                    
                                                    new DAABRequest.Parameter("PI_PORTCN_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_TIPO_PROCESO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHA_DESDE" ,DbType.DateTime ,ParameterDirection.Input),  
                                                    new DAABRequest.Parameter("PI_FECHA_HASTA" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CURSOR", DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_COD_ERROR", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSG_ERROR", DbType.String,ParameterDirection.Output)
                                                   };


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            if (procesoId != null)
            {
                arrParam[0].Value = procesoId;
            }


            if (tipoPorta != 0)
            {
                arrParam[1].Value = tipoPorta;
            }

            if (fechaDesde != null)
            {
                arrParam[2].Value = fechaDesde;
            }

            if (fechaHasta != null)
            {
                arrParam[3].Value = fechaHasta;
            }

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".GTPORTS_CONSULTAR_CAB";
            obRequest.Parameters.AddRange(arrParam);

            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[5]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[6]).Value);

                if (strResponseCode == "0")
                {
                    while (dr.Read())
                    {

                        clbeProcesoPorta proceso = new clbeProcesoPorta
                        {
                            procesoId = Funciones.CheckInt(dr["PROCESO_ID"]),
                            tipoProceso = Funciones.CheckInt(dr["PORTCN_TIPO_PROCESO"]),
                            tipoProcesoDes = Funciones.CheckStr(dr["TIPO_PROCESO"]),
                            fechaInicial = (dr["PORTCD_FECHA_INICIAL"] == DBNull.Value ? "" : Convert.ToDateTime(Funciones.CheckStr(dr["PORTCD_FECHA_INICIAL"])).ToString("dd/MM/yyyy")),
                            fechaFinal = (dr["PORTCD_FECHA_FINAL"] == DBNull.Value ? "" : Convert.ToDateTime(Funciones.CheckStr(dr["PORTCD_FECHA_FINAL"])).ToString("dd/MM/yyyy")),
                            nroRegistros = Funciones.CheckInt(dr["PORTCN_NUM_REGISTROS"]),
                            nroRegistrosOK = Funciones.CheckInt(dr["REG_EXITOSO"]),
                            nroRegistrosError = Funciones.CheckInt(dr["REG_ERROR"]),
                            nombreArchivo = Funciones.CheckStr(dr["PORTCV_NOMBRE_ARCHIVO"]),
                            estado = Funciones.CheckInt(dr["PORTCN_ESTADO"]),
                            estadoDes = Funciones.CheckStr(dr["ESTADODES"]),
                            observacion = Funciones.CheckStr(dr["PORTCN_OBSERVACION"]),
                            usuarioReg = Funciones.CheckStr(dr["PORTCV_USUARIO_REG"]),
                            fechaReg = Funciones.CheckDate(dr["PORTCD_FECHA_REG"]),
                            filtro = Funciones.CheckStr(dr["FILTRO"])

                        };

                        lstProcesos.Add(proceso);

                    }
                }

            }

            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "ConsultarPortaCabecera", "Error", ex.Message.ToString()));
                strResponseCode = "2";
                strResponseMsg = "Error al Consultar los Procesos de Portabilidad";
                return null;
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return lstProcesos;

        }

        public List<clbeClientePortado> ConsultarPortaDetalle(int? procesoId, ref string strResponseCode, ref string strResponseMsg)
        {
            List<clbeClientePortado> lstClientesPortados = new List<clbeClientePortado>();

            IDataReader dr = null;

            DAABRequest.Parameter[] arrParam = {                                                    
                                                    new DAABRequest.Parameter("PI_PORTCN_ID" ,DbType.Int32 ,ParameterDirection.Input),                                                
                                                    new DAABRequest.Parameter("P_CURSOR", DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_COD_ERROR", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSG_ERROR", DbType.String,ParameterDirection.Output)
                                                   };


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;
          
                arrParam[0].Value = procesoId;
            

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".GTPORTS_CONSULTAR_DET";
            obRequest.Parameters.AddRange(arrParam);

            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[2]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[3]).Value);

                if (strResponseCode == "0")
                {
                    while (dr.Read())
                    {

                        clbeClientePortado cliente = new clbeClientePortado
                        {
                            ProcesoId = Funciones.CheckInt(dr["PORTCN_ID"]),
                            ProcesoDetId = Funciones.CheckInt(dr["PORTDN_ID_DET"]),
                            Custnum = Funciones.CheckStr(dr["PORTDV_CUSTNUM"]),
                            Cliente = Funciones.CheckStr(dr["PORTDV_NOMBRES"]),
                            NroDocumentoIden = Funciones.CheckStr(dr["PORTDV_NRO_DOC"]),
                            NroLinea = Funciones.CheckStr(dr["PORTDV_TELEFONO_PORT"]),
                            CantidadLineas = Funciones.CheckInt(dr["PORTDN_NRO_LINEAS"]),
                            OperadorCedente = Funciones.CheckStr(dr["PORTDV_OPER_CEDENTE"]),
                            OperadorReceptor = Funciones.CheckStr(dr["PORTDV_OPER_RECEPTOR"]),
                            FechaPortabilidad = (dr["PORTDD_FECHA_PORTA"] == DBNull.Value ? "" : Convert.ToDateTime(Funciones.CheckStr(dr["PORTDD_FECHA_PORTA"])).ToString("dd/MM/yyyy")),
                            Recibo = Funciones.CheckStr(dr["PORTDV_RECIBO"]),
                            FechaEmision = (dr["PORTDD_FECHA_EMISION"] == DBNull.Value ? "" : Convert.ToDateTime(Funciones.CheckStr(dr["PORTDD_FECHA_EMISION"])).ToString("dd/MM/yyyy")),
                            FechaVcto = (dr["PORTDD_FECHA_VCTO"] == DBNull.Value ? "" : Convert.ToDateTime(Funciones.CheckStr(dr["PORTDD_FECHA_VCTO"])).ToString("dd/MM/yyyy")),
                            MontoOriginal = Funciones.CheckDbl(dr["PORTDN_MNTO_ORIGINAL"]),
                            MontoSaldo = Funciones.CheckDbl(dr["PORTDN_MNTO_SALDO"]),
                            MontoReclamo = Funciones.CheckDbl(dr["PORTDN_MNTO_RECLAMO"]),
                            EstadoDesc = Funciones.CheckStr(dr["PORTDV_OBSERVACION"])
                        };

                        lstClientesPortados.Add(cliente);

                    }
                }

            }

            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "ConsultarPortaDetalle", "Error", ex.Message.ToString()));
                strResponseCode = "2";
                strResponseMsg = "Error al Consultar los clientes portados";
                return null;
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return lstClientesPortados;

        }

        public clbeClientePortado ValidarLineaGWP(clbeClientePortado oPorta , string tipoProceso)
        {
            clbeClientePortado ClienteGWP = new clbeClientePortado();
            string codRespuesta = "";
            string mensajeRespuesta = "";

            IDataReader dr = null;
            
            DAABRequest.Parameter[] arrParam = {                                                    
                                                    new DAABRequest.Parameter("PI_LINEA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_TIPO_POR" ,DbType.String ,ParameterDirection.Input),                                               
                                                    new DAABRequest.Parameter("P_CURSOR", DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_COD_ERROR", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSG_ERROR", DbType.String,ParameterDirection.Output)
                                                   };


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            arrParam[0].Value = oPorta.NroLinea;
            arrParam[1].Value = tipoProceso;


            cldalcGWPDatos obj = new cldalcGWPDatos(cldalcGWP.BD_GWP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcGWP.PKG_PORTA_COBRANZA + ".GTPORTS_CONSULTAR_PORT";

            obRequest.Parameters.AddRange(arrParam);

            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                codRespuesta = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[3]).Value);
                mensajeRespuesta = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[4]).Value);

                if (codRespuesta == "0")
                {
                    while (dr.Read())
                    {

                        ClienteGWP.SolicitudPorta = Funciones.CheckStr(dr["NUPOC_NUM_SOLICITUD"]);
                        ClienteGWP.FechaPortabilidad = Funciones.CheckDate(dr["NUPOT_FECHA_EJECUCION"]).ToString();
                        ClienteGWP.OperadorReceptor = Funciones.CheckStr(dr["OPERADOR_RECEPTOR"]);
                        ClienteGWP.OperadorCedente = Funciones.CheckStr(dr["OPERADOR_CEDENTE"]);
                        ClienteGWP.FlagEstadoError = "0";
                        ClienteGWP.DescEstadoError = "OK";

                    }                
                }
                else if (codRespuesta == "1")
                {
                    ClienteGWP.FlagEstadoError = "1";
                    ClienteGWP.DescEstadoError = "No se encontro portabilidad en GWP";                
                }

                else if (codRespuesta == "2")
                {
                    ClienteGWP.FlagEstadoError = "2";
                    ClienteGWP.DescEstadoError = "Error al validar Linea GWP";                
                }
       

            }

            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "ValidarLineaGWP", "Error", ex.Message.ToString()));
                ClienteGWP.FlagEstadoError = "2";
                ClienteGWP.DescEstadoError = "Error al validar Linea GWP";  
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return ClienteGWP;
         
        }

        public void ActualizarEstadoCliente(clbeClientePortado oCliente, string currentUser, ref string strResponseCode, ref string strResponseMsg)
        {


            DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("PI_CUSTOMER_ID", DbType.String, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PI_TIPO_DOC_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_NRO_DOC_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_LINEA", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_TIPO_PORT", DbType.String, ParameterDirection.Input),  
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.String, ParameterDirection.Input),  
                                                     new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("PO_COD_RESULTADO", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSG_RESULTADO", DbType.String, ParameterDirection.Output)};

            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            
            arrParam[0].Value = oCliente.CustomerId;         
            arrParam[1].Value = oCliente.TipoDocumentoIden;
            arrParam[2].Value = oCliente.NroDocumentoIden;
            arrParam[3].Value = oCliente.NroLinea;
            arrParam[4].Value = (oCliente.TipoPort == "PORTIN" ? "2" : "1");
            arrParam[5].Value = oCliente.Estado;
            arrParam[6].Value = currentUser; 
        
                    
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".PORSU_CLIENTES_PORTADOS";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[7]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[8]).Value);


                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));
                log.Info(String.Format(String.Concat("[RegistrarClientePortado] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));


            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "ActualizarEstadoCliente", "Error", ex.Message.ToString()));
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();

            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }


        }

        public List<clbeClientePortado> ConsultarClientePortado(clbeClientePortado oCliente, string FechaPortInicio, string FechaPorFin, string GestionIni, string GestionFin, ref string strResponseCode, ref string strResponseMsg)
        {


            List<clbeClientePortado> lstClientesPortados = new List<clbeClientePortado>();

            IDataReader dr = null;
            string codRespuesta = string.Empty;
            string msgRespuesta = string.Empty;


            DAABRequest.Parameter[] arrParam = { 
                                                                                                        
                                                     new DAABRequest.Parameter("PI_TIPO_DOC_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_NRO_DOC_IDENTIDAD", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_LINEA", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_FECHA_PORT_INI", DbType.String, ParameterDirection.Input),  
                                                     new DAABRequest.Parameter("PI_FECHA_PORT_FIN", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_OPERADOR", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_SERV_ACTIVOS", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_RECLAMO", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_TIPO_PORT", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_GESTIONADO_INI", DbType.String, ParameterDirection.Input), 
                                                     new DAABRequest.Parameter("PI_GESTIONADO_FIN", DbType.String, ParameterDirection.Input),  
                                                     new DAABRequest.Parameter("PI_ESTADO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_DEUDA", DbType.Decimal, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_COD_RESULTADO", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSG_RESULTADO", DbType.String, ParameterDirection.Output)};

            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            arrParam[0].Value = oCliente.TipoDocumentoIden;
            arrParam[1].Value = oCliente.NroDocumentoIden;
            arrParam[2].Value = oCliente.NroLinea;
            arrParam[3].Value = FechaPortInicio;
            arrParam[4].Value = FechaPorFin;
            arrParam[5].Value = oCliente.OperadorReceptor;
            arrParam[6].Value = oCliente.Servicios;
            arrParam[7].Value = oCliente.FlagDisputa;
            arrParam[8].Value = oCliente.TipoPort;
            arrParam[9].Value = GestionIni;
            arrParam[10].Value = GestionFin;
            arrParam[11].Value = oCliente.Estado;
            arrParam[12].Value = Convert.ToDecimal(oCliente.Deuda);


            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_PORTABILIDAD + ".PORSS_LISTAR_CLI_PORT";
            obRequest.Parameters.AddRange(arrParam);


            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[14]).Value);
                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[15]).Value);    


                while (dr.Read())
                {
                    var oCli= new clbeClientePortado
                    {

                        CustomerId = Funciones.CheckStr(dr["PORV_CUSTOMER_ID"]),
                        Cliente = Funciones.CheckStr(dr["PORTV_RAZON_SOCIAL"]),
                        TipoDocumentoIden = Funciones.CheckStr(dr["PORTN_TIPO_DOCUMENTO_IDENT"]),
                        TipoDocumentoDesc = Funciones.CheckStr(dr["DESC_TIPO_DOC"]),
                        NroDocumentoIden = Funciones.CheckStr(dr["PORTV_NRO_DOCUMENTO_IDENT"]),
                        NroLinea = Funciones.CheckStr(dr["PORTV_LINEA"]),
                        OperadorReceptor = Funciones.CheckStr(dr["PORTV_OPERADOR_RECEPTOR"]),
                        OperadorReceptorDesc = Funciones.CheckStr(dr["DESC_OPERADOR"]),
                        Recibo = Funciones.CheckStr(dr["PORTV_NRO_RECIBO"]),
                        Deuda = Funciones.CheckStr(dr["PORTF_DEUDA"]),
                        TipoPort = Funciones.CheckStr(dr["PORTV_TIPO_PORT"]),
                        FechaPortabilidad = Funciones.CheckDate(dr["PORTD_FECHA_PORT"]).ToShortDateString(),
                        FechaDesacLinea = Funciones.CheckDate(dr["PORTD_FECHA_DESAC"]).ToShortDateString(),
                        Estado = Funciones.CheckStr(dr["PORTV_ESTADO"]),
                        EstadoDesc = Funciones.CheckStr(dr["DESC_ESTADO"])
                    };

                    lstClientesPortados.Add(oCli);
                }

                return lstClientesPortados;

            }
            catch (Exception ex)
            {
                log.Info(String.Format("[0]-[1]:[2]", "ConsultarClientePortado", "Error", ex.Message.ToString()));
                strResponseCode = "-99";
                strResponseMsg = ex.Message.ToString();
                return null;

            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }


        }

        public List<clbeRecibosPortabilidad> GetDeudaClientePortOut(string customerId, ref string cliente, ref string dni_ruc, ref string strResponseCode, ref string strResponseMsg)
        {
                        
            List<clbeRecibosPortabilidad> lstRecibos = new List<clbeRecibosPortabilidad>();

            clbeRecibosPortabilidad recibo = null;

            double montoDeuda = 0;

            IDataReader dr = null;  

            DAABRequest.Parameter[] arrParam = {                                                    
                                                    new DAABRequest.Parameter("PI_CUSTOMER" ,DbType.String ,ParameterDirection.Input),                                                                                                                                                   
                                                    new DAABRequest.Parameter("P_CURSOR", DbType.Object, ParameterDirection.Output),                                                   
                                                    new DAABRequest.Parameter("CODIGOERROR", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENSAJEERROR", DbType.String,ParameterDirection.Output)
                                                   };


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            arrParam[0].Value = customerId;

            cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcOAC.TS_OAC_ONE_GEST_PORT_PKG + ".PR_OBTENER_DEUDACLIENTE";

            obRequest.Parameters.AddRange(arrParam);

            try
            {

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                strResponseCode = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[2]).Value);
                log.Info(String.Format(String.Concat("[GetDeudaClientePortOut] - cldalcPortabilidad - strResponseCode: ", strResponseCode)));


                strResponseMsg = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[3]).Value);
                log.Info(String.Format(String.Concat("[GetDeudaClientePortOut] - cldalcPortabilidad - strResponseMsg: ", strResponseMsg)));

               
                if (strResponseCode == "0")
                {
                    while (dr.Read())
                    {

                        recibo = new clbeRecibosPortabilidad()
                        {

                            Recibo = Funciones.CheckStr(dr["NRO_DOC"]),
                            MontoRecibo = Funciones.CheckDbl(dr["MONTO_FAC"]),
                            MontoSaldoSoles = Funciones.CheckDbl(dr["SALDO_SOLES"]),
                            MontoReclamoSoles = Funciones.CheckDbl(dr["RECLAMO_SOLES"]),                         
                            FechaEmision = (dr["EMISION"] == DBNull.Value ? "" : Convert.ToDateTime(dr["EMISION"]).ToString("dd/MM/yyyy")),
                            FechaVcto = (dr["VENCIMIENTO"] == DBNull.Value ? "" : Convert.ToDateTime(dr["VENCIMIENTO"]).ToString("dd/MM/yyyy")),                        
                           
                        };

                        cliente = Funciones.CheckStr(dr["PARTY_NAME"]);
                        dni_ruc = Funciones.CheckStr(dr["DOC_IDENTIDAD"]);

                        montoDeuda = montoDeuda + Funciones.CheckDbl(dr["MONTO_FAC"]);
                        lstRecibos.Add(recibo);
                    }
                }

                if (montoDeuda < Funciones.CheckInt(ConfigurationSettings.AppSettings["ConstDeudaMinima"]))
                {
                    lstRecibos = null;
                    strResponseCode = "3";
                    strResponseMsg = "La deuda no supera los " + 30 + "soles.";

                
                }

            }

            catch (Exception ex)
            {
                strResponseCode = "2";
                strResponseMsg = ex.Message.ToString();
                log.Info(String.Format("[0]-[1]:[2]", "GetDeudaClientePortOut", "Error", ex.Message.ToString()));
                return null;
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return lstRecibos;
        }

    }
}

