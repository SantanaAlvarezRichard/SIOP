using Claro.SIOP.Entidades.AuditRest.AuditResponse.AuditSave;
using Claro.SIOP.Entidades.AuditRest;
using Claro.SIOP.Entidades.DataPowerRest;
using System;
using System.Collections;
using Claro.SIOP.WS.AuditDP;
using log4net;
using Claro.SIOP.Entidades.AuditRest.AuditResponse;
using System.Configuration;

namespace Claro.SIOP.Negocios
{
    /// <summary>
    /// IDEA-141929
    /// Global Hitss
    /// RU01
    /// Fecha: 20/10/2023
    /// <summary>
    public static class ClbcAuditProcess
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ClbcAuditProcess).Name);

        public static ClbeAuditResponseSave SaveAudit(ClbeAuditRequest<HeaderRequest, ClbeAuditRecordRequest> request)
        {
            try {
                Hashtable paramHeader = new Hashtable();
                paramHeader.Add("idTransaccion", request.MessageRequest.Header.HeaderRequest.pid);
                paramHeader.Add("timestamp", DateTime.Now);
                paramHeader.Add("msgid", request.MessageRequest.Body.RecordRequest.RegistroRequest.Transaction);
                paramHeader.Add("userId", request.MessageRequest.Header.HeaderRequest.userId);

                request.MessageRequest.Body.RecordRequest.RegistroRequest.ClientName = ObtenerNombreUsuario(request);

                ClbeAuditResponse<ClbeAuditHeaderResponse, ClbeAuditResponseSave> response = RestSaveAudit.SaveAudit(request, paramHeader);

                return response.MessageResponse.Body.AuditResponse;
            }
            catch (Exception ex) {
                log.Error("Error - [SaveAudit]", ex);

                return new ClbeAuditResponseSave()
                {
                    TransactionCode = request.MessageRequest.Body.RecordRequest.RegistroRequest.Transaction,
                    ResponseCode = "-1",
                    ResponseMessage = ex.Message
                }; 
            }
        }

        private static string ObtenerNombreUsuario(ClbeAuditRequest<HeaderRequest, ClbeAuditRecordRequest> request)
        {
            try
            {
                WS.WSSeguridad.EbsAuditoriaService ebsAuditoria = new WS.WSSeguridad.EbsAuditoriaService()
                {
                    Url = ConfigurationManager.AppSettings["strRutaWSAuditoria"],
                    Credentials = System.Net.CredentialCache.DefaultCredentials
                };

                WS.WSSeguridad.AccesoRequest solicitarUsuario = new WS.WSSeguridad.AccesoRequest()
                {
                    usuario = request.MessageRequest.Header.HeaderRequest.userId,
                    aplicacion = request.MessageRequest.Body.RecordRequest.RegistroRequest.ClientName
                };
                WS.WSSeguridad.AccesoResponse respuestaUsuario = ebsAuditoria.leerDatosUsuario(solicitarUsuario);

                log.Info(string.Concat("[SaveAudit] URL - EbsAuditoriaService: ", ConfigurationManager.AppSettings["strRutaWSAuditoria"]));
                log.Info(string.Concat("[SaveAudit] Respuesta: ", respuestaUsuario.resultado.estado));

                if (respuestaUsuario.resultado.estado == "1")
                {
                    string nombres = string.Concat(respuestaUsuario.empleado.nombres, " ", respuestaUsuario.empleado.paterno, " ", respuestaUsuario.empleado.materno);
                    return nombres.Length > 50 ? nombres.Substring(0, 49) : nombres;
                }
                else
                {
                    log.Error(string.Concat("Error - [SaveAudit]:", respuestaUsuario.resultado.mensaje));
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                log.Error("Erro - [SaveAudit]", ex);
                return string.Empty;
            }
        }
    }
}
