using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Collections;
using AjaxPro;
using System.Net;
using System.IO;
using System.Reflection;
using log4net;

namespace Claro.SIOP.WS
{
    public class RestServiceGeneral
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestIngresoExtornoWS).Name);

        public RestServiceGeneral()
        {
        }

        public static object PostInvoque(string name, string urlTimeOut_Rest, Hashtable header, object objRequest, Type objResponse)
        {

            try
            {
                log.InfoFormat("INICIO [consultarDatosOCCs()]: {0} ", ConfigurationManager.AppSettings[name]); 
                HttpWebRequest request = HttpWebRequest.Create(ConfigurationManager.AppSettings[name]) as HttpWebRequest;
                request.Method = "POST";
                request.Headers = GetHeaders(header);
                request.Accept = "application/json";
                request.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["constTimeOutConsultarDatosOCCs"]);
                request.ContentType = "application/json";                
                string data = JavaScriptSerializer.Serialize(objRequest);
                log.InfoFormat("[Parametros]: {0} ", data);
                byte[] byteArray = Encoding.UTF8.GetBytes(data);
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                WebResponse ws = request.GetResponse();
                using (Stream stream = ws.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                    string responseString = reader.ReadToEnd();                    
                    return JavaScriptDeserializer.DeserializeFromJson(responseString, objResponse) as object;
                }

            }
            catch (Exception ex)
            {
                log.ErrorFormat("Error [PostInvoque()]: {0} ", ex.Message);
                
            }
            return objResponse;
        }

        private static WebHeaderCollection GetHeaders(Hashtable table)
        {
            WebHeaderCollection Headers = new WebHeaderCollection();            
            foreach (DictionaryEntry entry in table)
            {
                Headers.Add(entry.Key.ToString(), entry.Value != null ? entry.Value.ToString() : null);
            }

            return Headers;
        }

    }

}
