using Newtonsoft.Json;// PONER EN EL MANUAL INSTALACION
using System;
using log4net;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
//using System.ServiceModel;
using System.Text;
using System.Web.Script.Serialization;// PONER EN EL MANUAL INSTALACION System.Web.Extension
using System.Configuration;


namespace Claro.SIOP.WS
{
    public static class RestServiceDP
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestServiceDP).Name);

        private static WebHeaderCollection GetHeadersDP(Hashtable table)
        {
            WebHeaderCollection Headers = new WebHeaderCollection();
            foreach (DictionaryEntry entry in table)
            {
                Headers.Add(entry.Key.ToString(), entry.Value != null ? entry.Value.ToString() : null);
            }

            string strEncryptedBase64 = DES.GetEncryptedBase64Config(table);

            if (strEncryptedBase64 != "1" && strEncryptedBase64 != "-1" && strEncryptedBase64 != "-2" && strEncryptedBase64 != "-3")
            {
                //Headers.Add("Authorization", "Basic " + "dXNyUG9ydFNpb0ludENsYTpRQHZlMTIzNDU2"/*strEncryptedBase64*/);
                Headers.Add("Authorization", "Basic " + strEncryptedBase64);
            }

            return Headers;
        }

        private static string urlServices(string name, Hashtable paramUrl, string[] param, out int timeout)
        {
            string strUrl = System.Configuration.ConfigurationManager.AppSettings[name];
            log.Info(string.Format("URL[" + name + "]:" + strUrl));
            timeout = 360000;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(strUrl);
            if (param != null && param.Length > 0)
                foreach (string item in param)
                {
                    sb.Append("/" + item.ToString());
                }
            if (paramUrl != null && paramUrl.Count > 0)
            {
                bool blState = true;
                foreach (DictionaryEntry entry in paramUrl)
                {
                    if (entry.Value == null || entry.Key == null) continue;
                    if (blState)
                    {
                        sb.Append("?" + entry.Key.ToString() + "=" + entry.Value.ToString());
                        blState = false;
                    }
                    else
                    {
                        sb.Append("&" + entry.Key.ToString() + "=" + entry.Value.ToString());
                    }
                }
            }
            return sb.ToString();
        }

        public static T GetInvoqueDP<T>(string strPathService, Hashtable objHeader, Hashtable paramUrl, string usrDatapower, string passDatapower, params string[] param)
        {
            int strtimeout;
            HttpWebRequest request = HttpWebRequest.Create(urlServices(strPathService, paramUrl, param, out strtimeout)) as HttpWebRequest;
            request.Method = "GET";
            objHeader.Add("strUsrAplicacionEncriptado", System.Configuration.ConfigurationManager.AppSettings[usrDatapower]);
            objHeader.Add("strClaveUsrEncriptado", System.Configuration.ConfigurationManager.AppSettings[passDatapower]);
            request.Headers = GetHeadersDP(objHeader);
            request.Accept = "application/json";
            request.ContentType = "application/json";
            request.Timeout = strtimeout;
            String responseString;
            WebResponse ws = request.GetResponse();
            using (Stream stream = ws.GetResponseStream())
            {
                StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                responseString = reader.ReadToEnd();
            }
            return JsonConvert.DeserializeObject<T>(responseString);
        }

        public static T PostInvoqueDP<T>(string name, Hashtable objHeader, object obj, string WsTimeOut, string usrDatapower, string passDatapower)
        {
            T result = default(T);
            HttpWebRequest request = HttpWebRequest.Create(System.Configuration.ConfigurationManager.AppSettings[name]) as HttpWebRequest;
            request.Method = "POST";
            objHeader.Add("strUsrAplicacionEncriptado", System.Configuration.ConfigurationManager.AppSettings[usrDatapower]);
            objHeader.Add("strClaveUsrEncriptado", System.Configuration.ConfigurationManager.AppSettings[passDatapower]);
            request.Headers = GetHeadersDP(objHeader);
            request.Accept = "application/json";
            JavaScriptSerializer Serializer = new JavaScriptSerializer();
            string data = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
            byte[] byteArray = Encoding.UTF8.GetBytes(data);
            request.Timeout = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings[WsTimeOut]);
            log.Info(String.Format("[PostInvoque] Request:{0}: ", data));
            log.Info(string.Format("Valor de TimeOut:" + request.Timeout));
            request.ContentType = "application/json";
            request.ContentLength = byteArray.Length;
            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();
            try
            {
                WebResponse ws = request.GetResponse();
                using (Stream stream = ws.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                    String responseString = reader.ReadToEnd();
                    result = JsonConvert.DeserializeObject<T>(responseString);
                }
            }
            catch (WebException ex)
            {
                WebResponse ws = ex.Response;
                String responseString = String.Empty;
                using (Stream stream = ws.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                    responseString = reader.ReadToEnd();
                    result = JsonConvert.DeserializeObject<T>(responseString);
                }
                log.Error(string.Format("{0} - {1}", ex.Message, responseString));
            }
            return result;

        }


    }
}
