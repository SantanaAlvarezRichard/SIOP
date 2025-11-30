using System;
using log4net;
using System.Net;
using System.IO;
using System.Configuration;


namespace Claro.SIOP.WS.RestServices
{
    /// <summary>
    /// IDEA-141929
    /// Global Hitss
    /// RU01
    /// Fecha: 27/10/2023
    /// <summary>
    public static class RestServiceNewDP
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestServiceNewDP).Name);

        /// <summary>
        /// Metodo para enviar y procesar datos del servicio ingresado
        /// </summary>
        /// <param name="url">Llave de servicio en Web.config</param>
        /// <param name="method">metodo de consulta</param>
        /// <param name="timeOut">Llave de tiempo de espera para respuesta de servicio en Web.config</param>
        /// <param name="requestXml">Request formato xml</param>
        /// <returns></returns>
        public static string PostXML(string url, string method, string timeOut, string requestXml) {
            string responseXml = string.Empty;
            try {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings[url]);
                request.Method = method;
                request.Accept = "application/json";
                request.Credentials = System.Net.CredentialCache.DefaultCredentials;
                request.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings[timeOut]);
                System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                Byte[] byteArray = encoding.GetBytes(requestXml);
                request.ContentType = "text/xml";
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                WebResponse httpResponse = request.GetResponse();
                StreamReader StreamReader;
                StreamReader = new StreamReader(httpResponse.GetResponseStream());
                responseXml = StreamReader.ReadToEnd().ToString();
            }
            catch (Exception ex) {
                log.Error(ex);
            }
            return responseXml;
        }
    }
}
