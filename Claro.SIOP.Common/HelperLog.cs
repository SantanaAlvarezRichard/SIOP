using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml;
using System.Text;

namespace Claro.SIOP.Common
{
    public class HelperLog
    {
        public HelperLog() { }
        public static void EscribirLog(string vRuta, string vNombreFila, string vMsg, bool vSobreScribir)
        {
            bool bLoggingEnabled = false;
            bLoggingEnabled = CheckLoggingEnabled();
            if (bLoggingEnabled == false) return;

            if (vRuta == string.Empty)
            {
                vRuta = GetPathLog();
            }
            vRuta += "//" + vNombreFila;

            StreamWriter sw = null;
            try
            {
                sw = new StreamWriter(vRuta, !vSobreScribir);
                sw.WriteLine("^^------------------" + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + "------------------^^" + "\r");
                sw.WriteLine(vMsg + "\r");
                sw.WriteLine("^^------------------------------------------------^^");
                sw.Flush();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sw.Close();
            }
        }
        private static bool CheckLoggingEnabled()
        {
            string strLoggingStatusConfig = string.Empty;

            strLoggingStatusConfig = GetLoggingStatusConfigFileName();
            if (strLoggingStatusConfig.Equals(string.Empty))
                return false;
            //If it's empty then enable the logging status 
            if (strLoggingStatusConfig.Equals(string.Empty))
            {
                return true;
            }
            else
            {

                //Read the value from xml and set the logging status
                bool bTemp = false;
                string loggingEnabled = string.Empty;
                loggingEnabled = ObtenerValorConfig("LoggingEnabled");
                if (loggingEnabled.Equals("0"))
                {
                    bTemp = false;
                }
                else if (loggingEnabled.Equals("1"))
                {
                    bTemp = true;
                }
                return bTemp;
            }
        }
        private static string GetLoggingStatusConfigFileName()
        {
            string strCheckinBaseDirecotry = AppDomain.CurrentDomain.BaseDirectory + "SiadimsiConfig.Config";

            if (File.Exists(strCheckinBaseDirecotry))
                return strCheckinBaseDirecotry;
            else
            {
                string strCheckinApplicationDirecotry = GetApplicationPath() + "SiadimsiConfig.Config";
                if (File.Exists(strCheckinApplicationDirecotry))
                    return strCheckinApplicationDirecotry;
                else
                    return string.Empty;
            }
        }
        private static string GetPathLog()
        {
            string strBaseDirectory = GetApplicationPath();
            try
            {
                // creamos la carpeta log
                string carpeta = "AppLog";
                string ruta = strBaseDirectory + carpeta;
                if (Directory.Exists(ruta) == false)
                {
                    Directory.CreateDirectory(strBaseDirectory + "\\" + carpeta);
                }
                return ruta;

            }
            catch (Exception)
            {
                return strBaseDirectory;
            }
        }
        private static string GetApplicationPath()
        {
            try
            {
                string strBaseDirectory = AppDomain.CurrentDomain.BaseDirectory.ToString();
                int nFirstSlashPos = strBaseDirectory.LastIndexOf("\\");
                string strTemp = string.Empty;

                if (0 < nFirstSlashPos)
                    strTemp = strBaseDirectory.Substring(0, nFirstSlashPos);

                int nSecondSlashPos = strTemp.LastIndexOf("\\");
                string strTempAppPath = string.Empty;
                if (0 < nSecondSlashPos)
                    strTempAppPath = strTemp.Substring(0, nSecondSlashPos);

                string strAppPath = strTempAppPath.Replace("bin", string.Empty);
                if (strAppPath == string.Empty)
                    strAppPath = strBaseDirectory;
                return strAppPath;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public static string ObtenerValorConfig(string vClave)
        {
            string strXmlPath = GetLoggingStatusConfigFileName();
            if (strXmlPath == string.Empty) { return string.Empty; }
            try
            {
                //Open a FileStream on the Xml file
                FileStream docIn = new FileStream(strXmlPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

                XmlDocument contactDoc = new XmlDocument();
                //Load the Xml Document
                contactDoc.Load(docIn);

                //Get a node
                XmlNodeList UserList = contactDoc.GetElementsByTagName(vClave);

                //get the value
                string strGetValue = UserList.Item(0).InnerText.ToString();
                return strGetValue;
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                return string.Empty;
            }
        }

        private static string GetPathListaXML()
        {
            string strCheckinBaseDirecotry = AppDomain.CurrentDomain.BaseDirectory + "SIADIMSIDatos.xml";

            if (File.Exists(strCheckinBaseDirecotry))
                return strCheckinBaseDirecotry;
            else
            {
                string strCheckinApplicationDirecotry = GetApplicationPath() + "SIADIMSIDatos.xml";
                if (File.Exists(strCheckinApplicationDirecotry))
                    return strCheckinApplicationDirecotry;
                else
                    return string.Empty;
            }
        }
        public static XmlNodeList ObtenerListaFromXML(string nombreLista)
        {
            XmlNodeList list = null;
            string strXmlPath = GetPathListaXML();
            if (strXmlPath == string.Empty) { return list; }
            try
            {
                //Open a FileStream on the Xml file
                FileStream docIn = new FileStream(strXmlPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                XmlDocument doc = new XmlDocument();
                //Load the Xml Document
                doc.Load(docIn);

                //Get a node				
                list = doc.SelectNodes("descendant::" + nombreLista + "/item");

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return list;
        }

    }
}
