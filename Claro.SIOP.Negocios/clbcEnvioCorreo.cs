using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Services;
using Claro.SIOP.Entidades;
using Claro.SIOP.WS.WSEnvioCorreo;
using log4net;
using Config = System.Configuration.ConfigurationManager;

namespace Claro.SIOP.Negocios
{
    public class clbcEnvioCorreo
    {
        private static ILog log = LogManager.GetLogger(typeof(clbcEnvioCorreo));

        public void FN_EnvioCorreo(clbeEnvioCorreo OEnvioCorreo, ref string strResponseCode, ref string strResponseMsg)
        {
            EnvioCorreoSBPortTypeSOAP11BindingQSService oService = new WS.WSEnvioCorreo.EnvioCorreoSBPortTypeSOAP11BindingQSService();
            AuditTypeRequest oRequestAuditoria = new AuditTypeRequest();
            AuditTypeResponse oResponse = new AuditTypeResponse();
            ArchivoAdjunto oArchivo = null;

            ArchivoAdjunto[] lstArchivo = null;
            ParametroOpcionalComplexType[] lstResponseParamOptional = new ParametroOpcionalComplexType[1];

            string strRemitente = string.Empty;
            string strDestinatario = string.Empty;
            string strAsunto = string.Empty;
            string strMensaje = string.Empty;
            string strHtmlFlag = string.Empty;
            int intRow = 0;

            try
            {
                if (OEnvioCorreo.lstArchivoAdjunto != null)
                {
                    lstArchivo = new ArchivoAdjunto[OEnvioCorreo.lstArchivoAdjunto.Count()];
                    foreach (var item in OEnvioCorreo.lstArchivoAdjunto)
                    {
                        oArchivo = new ArchivoAdjunto
                        {
                            nombre = item.strNombre,
                            cabecera = item.strCabecera,
                            archivo = item.byteArchivo
                        };
                        lstArchivo[intRow] = oArchivo;
                        intRow++;
                    }
                }
                else
                {
                    lstArchivo = new ArchivoAdjunto[0];
                }

                oService.Url = Config.AppSettings["RUTA_WSEnvioCorreo"];

                oRequestAuditoria.idTransaccion = DateTime.Now.ToString("yyyyMMddhhmmss");
                oRequestAuditoria.codigoAplicacion = Config.AppSettings["CodAplicacion"];
                oRequestAuditoria.ipAplicacion = "";
                oRequestAuditoria.usrAplicacion = "";

                strRemitente = OEnvioCorreo.strRemitente;
                strDestinatario = OEnvioCorreo.strDestinatario;
                strAsunto = OEnvioCorreo.strAsunto;
                strMensaje = OEnvioCorreo.strMensaje;
                strHtmlFlag = OEnvioCorreo.strHtmlFlag;

                oResponse = oService.enviarCorreo(oRequestAuditoria, strRemitente, strDestinatario, strAsunto, strMensaje, strHtmlFlag, lstArchivo, null, out lstResponseParamOptional);
                strResponseCode = oResponse.codigoRespuesta;
                strResponseMsg = oResponse.mensajeRespuesta;
            }
            catch (Exception ex)
            {
                strResponseCode = "-1";
                strResponseMsg = ex.Message.ToString();
            }
            finally {
                log.InfoFormat("Resultado => cod:{0}, msg:{1}", strResponseCode, strResponseMsg);
            }
        }
    }
}
