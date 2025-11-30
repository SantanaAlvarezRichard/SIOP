using log4net;
using Claro.SIOP.Entidades.AuditRest.AuditResponse;
using Claro.SIOP.Entidades.AuditRest.AuditResponse.AuditSave;
using Claro.SIOP.Entidades.AuditRest;
using Claro.SIOP.Entidades.DataPowerRest;
using System;
using System.Collections;
using Newtonsoft.Json;
using Claro.SIOP.WS.RestServices;
using System.Xml;
using System.Configuration;
using Claro.SIOP.WS.ConsultaClavesWS;
using System.ServiceModel;

namespace Claro.SIOP.WS.AuditDP
{    
    /// <summary>
    /// IDEA-141929
    /// Global Hitss
    /// RU01
    /// Fecha: 20/10/2023
    /// <summary>
    public static class RestSaveAudit
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestSaveAudit).Name);
        private const string SERVICE = "SaveAudit_DP";
        private const string TIMEOUT = "SaveAudit_TimeOut";
        private const string USER = "SaveAudit_User";
        private const string PASSWORD = "SaveAudit_Password";
        private const string FILEPATH = "SaveAudit_XmlFilePath";
        private const string LOG = "SaveAudit_Log";
        private const string APPLICATIONNAME = "NombreAplicativo";
        private const string IDAPPLICATION = "strCodigoAplicacion";
        private const string Method = "POST";
        private const string ERROR_PROCESSXML = "XML se proceso con errores";
        private const string XML_WESSE = "SaveAudit_XmlWesse";
        private const string XML_REG = "SaveAudit_XmlReg";
        private const string XML_V1 = "SaveAudit_XmlV1";
        private const string XML_S = "SaveAudit_XmlS";
        private const string URL_CONSULTACLAVE = "ConsultaClave_WS";

        /// <summary>
        /// Guardar registro de auditoria enviando datos a nuevo servicio Rest
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static ClbeAuditResponse<ClbeAuditHeaderResponse, ClbeAuditResponseSave> SaveAudit(ClbeAuditRequest<HeaderRequest, ClbeAuditRecordRequest> request, Hashtable headers)
        {
            try {
                SaveLog("Info", string.Format("[SaveAudit] - Request: {0}", JsonConvert.SerializeObject(request)));
                SaveLog("Info", string.Format("[SaveAudit] - Header-idTransaccion: {0}", headers["idTransaccion"]));
                SaveLog("Info", string.Format("[SaveAudit] - Header-msgid: {0}", headers["msgid"]));
                SaveLog("Info", string.Format("[SaveAudit] - Header-userId: {0}", headers["userId"]));

                string transaction = request.MessageRequest.Body.RecordRequest.RegistroRequest.Transaction;
                string xml = AuditoriaXML(request, headers);
                SaveLog("Info", string.Format("[SaveAudit] - Request XML: {0}", xml));

                if (string.IsNullOrEmpty(xml))
                {
                    return ProcessResult(transaction, "-1", ERROR_PROCESSXML);
                }
                else
                {
                    SaveLog("Info", string.Format("[SaveAudit] - Servicio: {0}", ConfigurationManager.AppSettings[SERVICE].ToString()));

                    string result = RestServiceNewDP.PostXML(SERVICE, Method, TIMEOUT, xml);
                    SaveLog("Info", string.Format("[SaveAudit] - Response: {0}", JsonConvert.SerializeObject(result)));

                    return ProcessResult(transaction, "0", result);
                }
            }
            catch (Exception ex) {
                SaveLog("Error", string.Format("[SaveAudit] - Error: {0} ", ex.Message));
                log.Error(ex);

                return ProcessResult(string.Empty, "0", ex.Message);
            }
        }

        /// <summary>
        /// Obtener request en formato XML (texto)
        /// </summary>
        /// <param name="request">request en clases</param>
        /// <param name="headers">Registros de cabecera para servicio</param>
        /// <returns></returns>
        private static string AuditoriaXML(ClbeAuditRequest<HeaderRequest, ClbeAuditRecordRequest> request, Hashtable headers)
        {
            try
            {
                HeaderRequest itemHeaderDataPower = request.MessageRequest.Header.HeaderRequest;
                ClbeAuditRecordRequest recordRequest = request.MessageRequest.Body.RecordRequest.RegistroRequest;

                string fileReader = System.IO.File.OpenText(ConfigurationManager.AppSettings[FILEPATH] + "AuditoriasRegistradas.xml").ReadToEnd();
                string user = ConfigurationManager.AppSettings[USER].ToString();
                string password = ConfigurationManager.AppSettings[PASSWORD].ToString();
                string applicationName = ConfigurationManager.AppSettings[APPLICATIONNAME].ToString();
                string idApplication = ConfigurationManager.AppSettings[IDAPPLICATION].ToString();
                string userResult = string.Empty;
                string passwordResult = string.Empty;
                string message = string.Empty;

                string result = KeyInquiry(new ClbeAuditRequestKeyInquiry()
                {
                    TransactionCode = DateTime.Now.ToString("yyyyMMddhhmmss"),
                    ApplicationIp = itemHeaderDataPower.wsIp,
                    TransactionIp = recordRequest.IpClient,
                    ApplicationUser = recordRequest.UserAccount,
                    ApplicationCode = idApplication,
                    Application = applicationName,
                    EncryptedUser = user,
                    EncryptedKey = password,
                }, out message, out userResult, out passwordResult);

                SaveLog("Info", string.Format("[AuditoriaXML] - Obtener claves: cod:{0}, msg:{1}", result, message));

                if (!result.Equals("0")) {
                    SaveLog("Error", string.Format("[AuditoriaXML] - Error: {0} ", message));
                    return string.Empty;
                }

                SaveLog("Info", "[AuditoriaXML] - Inicio reemplazo de variables XML");

                XmlDocument objRequestRegistrarAuditoria = new XmlDocument();
                objRequestRegistrarAuditoria.XmlResolver = null;
                objRequestRegistrarAuditoria.LoadXml(fileReader);

                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [country] = {0}", itemHeaderDataPower.country));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [language] = {0}", itemHeaderDataPower.language));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [consumer] = {0}", itemHeaderDataPower.consumer));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [system] = {0}", itemHeaderDataPower.system));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [modulo] = {0}", itemHeaderDataPower.modulo));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [pid] = {0}", itemHeaderDataPower.pid));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [userId] = {0}", itemHeaderDataPower.userId));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [dispositivo] = {0}", itemHeaderDataPower.dispositivo));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [wsIp] = {0}", itemHeaderDataPower.wsIp));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [operation] = {0}", itemHeaderDataPower.operation));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [timestamp] = {0}", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss-05:00")));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [msgType] = {0}", itemHeaderDataPower.msgType));

                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [reg:Audit//reg:idTransaccion] = {0}", headers["idTransaccion"].ToString()));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [reg:Audit//reg:ipAplicacion] = {0}", recordRequest.IpServer));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [reg:Audit//reg:aplicacion] = {0}", ConfigurationManager.AppSettings[APPLICATIONNAME].ToString()));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [reg:Audit//reg:usrAplicacion] = {0}", headers["userId"].ToString()));

                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [transaccion] = {0}", recordRequest.Transaction));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [servicio] = {0}", recordRequest.Service));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [ipCliente] = {0}", recordRequest.IpClient));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [nombreCliente] = {0}", recordRequest.ClientName));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [ipServidor] = {0}", recordRequest.IpServer));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [nombreServidor] = {0}", recordRequest.ServerName));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [cuentaUsuario] = {0}", recordRequest.UserAccount));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [telefono] = {0}", recordRequest.Phone));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [monto] = {0}", recordRequest.Amount));
                SaveLog("Info", string.Format("[AuditoriaXML] - Variable [texto] = {0}", recordRequest.Text));
                
                XmlNamespaceManager wsse = new XmlNamespaceManager(objRequestRegistrarAuditoria.NameTable);
                wsse.AddNamespace("wsse", ConfigurationManager.AppSettings[XML_WESSE].ToString());
                objRequestRegistrarAuditoria.SelectSingleNode("//wsse:Username", wsse).InnerText = userResult;
                objRequestRegistrarAuditoria.SelectSingleNode("//wsse:Password", wsse).InnerText = passwordResult;
                
                XmlNamespaceManager v1 = new XmlNamespaceManager(objRequestRegistrarAuditoria.NameTable);
                v1.AddNamespace("v1", ConfigurationManager.AppSettings[XML_V1].ToString());
                objRequestRegistrarAuditoria.SelectSingleNode("//country").InnerText = itemHeaderDataPower.country;
                objRequestRegistrarAuditoria.SelectSingleNode("//language").InnerText = itemHeaderDataPower.language;
                objRequestRegistrarAuditoria.SelectSingleNode("//consumer").InnerText = itemHeaderDataPower.consumer;
                objRequestRegistrarAuditoria.SelectSingleNode("//system").InnerText = itemHeaderDataPower.system;
                objRequestRegistrarAuditoria.SelectSingleNode("//modulo").InnerText = itemHeaderDataPower.modulo;
                objRequestRegistrarAuditoria.SelectSingleNode("//pid").InnerText = itemHeaderDataPower.pid;
                objRequestRegistrarAuditoria.SelectSingleNode("//userId").InnerText = itemHeaderDataPower.userId;
                objRequestRegistrarAuditoria.SelectSingleNode("//dispositivo").InnerText = itemHeaderDataPower.dispositivo;
                objRequestRegistrarAuditoria.SelectSingleNode("//wsIp").InnerText = itemHeaderDataPower.wsIp;
                objRequestRegistrarAuditoria.SelectSingleNode("//operation").InnerText = itemHeaderDataPower.operation;
                objRequestRegistrarAuditoria.SelectSingleNode("//timestamp").InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss-05:00");
                objRequestRegistrarAuditoria.SelectSingleNode("//msgType").InnerText = itemHeaderDataPower.msgType;

                XmlNamespaceManager reg = new XmlNamespaceManager(objRequestRegistrarAuditoria.NameTable);
                reg.AddNamespace("reg", ConfigurationManager.AppSettings[XML_REG].ToString());
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:Audit//reg:idTransaccion", reg).InnerText = headers["idTransaccion"].ToString();
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:Audit//reg:ipAplicacion", reg).InnerText = recordRequest.IpServer;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:Audit//reg:aplicacion", reg).InnerText = ConfigurationManager.AppSettings[APPLICATIONNAME].ToString();
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:Audit//reg:usrAplicacion", reg).InnerText = headers["userId"].ToString();
                
                XmlNamespaceManager sch = new XmlNamespaceManager(objRequestRegistrarAuditoria.NameTable);
                sch.AddNamespace("reg", ConfigurationManager.AppSettings[XML_REG].ToString());
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:transaccion", sch).InnerText = recordRequest.Transaction;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:servicio", sch).InnerText = recordRequest.Service;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:ipCliente", sch).InnerText = recordRequest.IpClient;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:nombreCliente", sch).InnerText = recordRequest.ClientName;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:ipServidor", sch).InnerText = recordRequest.IpServer;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:nombreServidor", sch).InnerText = recordRequest.ServerName;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:cuentaUsuario", sch).InnerText = recordRequest.UserAccount;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:telefono", sch).InnerText = recordRequest.Phone;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:monto", sch).InnerText = recordRequest.Amount;
                objRequestRegistrarAuditoria.SelectSingleNode("//reg:texto", sch).InnerText = recordRequest.Text;

                SaveLog("Info", "[AuditoriaXML] - Fin reemplazo de variables XML");

                return objRequestRegistrarAuditoria.InnerXml;
            }
            catch (Exception ex)
            {
                SaveLog("Error", string.Format("[AuditoriaXML] - Error: {0} ", ex.Message));
                log.Error(ex);
                return string.Empty;
            }
        }

        private static void SaveLog(string type, string message) {
            if (ConfigurationManager.AppSettings[LOG].ToString() == "1")
            {
                switch (type)
                {
                    case "Info":
                        log.Info(message);
                        break;
                    case "Error":
                        log.Error(message);
                        break;
                }
            }            
        }

        public static string KeyInquiry(ClbeAuditRequestKeyInquiry keyInquiry,out string mensajeResultado, out string usuarioAplicacion, out string clave)
        {
            string strCodigoResultado = null;
            try
            {
                ebsConsultaClavesPortTypeClient cliente = CreateClient(ConfigurationManager.AppSettings[URL_CONSULTACLAVE]);
                string idTransaccion = keyInquiry.TransactionCode;

                SaveLog("Info", string.Format("[KeyInquiry] - Servicio: {0}", ConfigurationManager.AppSettings[URL_CONSULTACLAVE].ToString()));
                SaveLog("Info", string.Format("[KeyInquiry] - TimeOut: {0}", ConfigurationManager.AppSettings[TIMEOUT].ToString()));

                SaveLog("Info", string.Format("[KeyInquiry] - TransactionCode: {0}", keyInquiry.TransactionCode));
                SaveLog("Info", string.Format("[KeyInquiry] - ApplicationIp: {0}", keyInquiry.ApplicationIp));
                SaveLog("Info", string.Format("[KeyInquiry] - TransactionIp: {0}", keyInquiry.TransactionIp));
                SaveLog("Info", string.Format("[KeyInquiry] - ApplicationUser: {0}", keyInquiry.ApplicationUser));
                SaveLog("Info", string.Format("[KeyInquiry] - ApplicationCode: {0}", keyInquiry.ApplicationCode));
                SaveLog("Info", string.Format("[KeyInquiry] - Application: {0}", keyInquiry.Application));
                SaveLog("Info", string.Format("[KeyInquiry] - EncryptedUser: {0}", keyInquiry.EncryptedUser));
                SaveLog("Info", string.Format("[KeyInquiry] - EncryptedKey: {0}", keyInquiry.EncryptedKey));

                strCodigoResultado = cliente.desencriptar(ref idTransaccion,
                                                            keyInquiry.ApplicationIp,
                                                            keyInquiry.TransactionIp,
                                                            keyInquiry.ApplicationUser,
                                                            keyInquiry.ApplicationCode,
                                                            keyInquiry.Application,
                                                            keyInquiry.EncryptedUser,
                                                            keyInquiry.EncryptedKey,
                                                            out mensajeResultado,
                                                            out usuarioAplicacion,
                                                            out clave);
            }
            catch (Exception ex)
            {
                SaveLog("Error", string.Format("[KeyInquiry] - Error: {0} ", ex.Message));
                log.Error(ex);
                mensajeResultado = ex.Message;
                usuarioAplicacion = string.Empty;
                clave = string.Empty;
                strCodigoResultado = "-1";
            }
            return strCodigoResultado;
        }

        private static ebsConsultaClavesPortTypeClient CreateClient(string strURL)
        {
            BasicHttpBinding binding = new BasicHttpBinding();

            binding.MaxBufferSize = int.MaxValue;
            binding.ReaderQuotas = System.Xml.XmlDictionaryReaderQuotas.Max;
            binding.MaxReceivedMessageSize = int.MaxValue;
            binding.AllowCookies = true;

            EndpointAddress remoteAddress = new EndpointAddress(strURL);

            return new ebsConsultaClavesPortTypeClient(binding, remoteAddress);
        }

        private static ClbeAuditResponse<ClbeAuditHeaderResponse, ClbeAuditResponseSave> ProcessResult(string transaction,string code, string response) {
            ClbeAuditResponseSave auditResponseSave = new ClbeAuditResponseSave();
            
            if (!string.IsNullOrEmpty(response) && code == "0") {
                try
                {
                    XmlDocument xmlResponse = new XmlDocument();
                    xmlResponse.XmlResolver = null;
                    xmlResponse.LoadXml(response);

                    XmlNamespaceManager ns = new XmlNamespaceManager(xmlResponse.NameTable);
                    ns.AddNamespace("S", ConfigurationManager.AppSettings[XML_S].ToString());
                    ns.AddNamespace("reg", ConfigurationManager.AppSettings[XML_REG].ToString());

                    auditResponseSave.TransactionCode = xmlResponse.SelectSingleNode("//S:Envelope/S:Body/reg:registroAuditoriaResponse/reg:AuditResponse/reg:idTransaccion", ns).InnerText;
                    auditResponseSave.ResponseCode = xmlResponse.SelectSingleNode("//S:Envelope/S:Body/reg:registroAuditoriaResponse/reg:AuditResponse/reg:codigoRespuesta", ns).InnerText;
                    auditResponseSave.ResponseMessage = xmlResponse.SelectSingleNode("//S:Envelope/S:Body/reg:registroAuditoriaResponse/reg:AuditResponse/reg:mensajeRespuesta", ns).InnerText;
                }
                catch (Exception ex) {
                    log.Error(ex);

                    auditResponseSave.ResponseCode = "-1";
                    auditResponseSave.ResponseMessage = ex.Message;
                }
            }


            return new ClbeAuditResponse<ClbeAuditHeaderResponse, ClbeAuditResponseSave>()
            {
                MessageResponse = new ClbeAuditMessageResponse<ClbeAuditHeaderResponse, ClbeAuditResponseSave>
                {
                    Header = new ClbeAuditHeader<ClbeAuditHeaderResponse>()
                    {
                        HeaderResponse = new ClbeAuditHeaderResponse()
                        {
                            Pid = transaction,
                            TimeStamp = DateTime.Now.ToString(),
                            Consumer = string.Empty,
                            Status = new ClbeAuditStatus() { 
                                Code = code,
                                Message = response
                            }
                        }
                    },
                    Body = new ClbeAuditBodyResponse<ClbeAuditResponseSave>()
                    {
                        AuditResponse = auditResponseSave
                    }
                }
            };
        }
    }
}
