using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Entidades.ConsultarFraccionamiento.Request;
using Claro.SIOP.Entidades.ConsultarFraccionamiento.Response;
using Claro.SIOP.Entidades.DataPowerRest;
using log4net;

namespace Claro.SIOP.WS.RestReference
{
    public class RestConsultarFraccionamientoMasivo
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestConsultarFraccionamientoMasivo).Name);

        public ConsultarFraccionamientoDtpResponse ConsultarFraccionamientoMasivo(ConsultarFraccionamientoDtpRequest objIngresoExtornoRequest, clbeAuditoriaRequest objBEAuditoriaREST,ref bool respuestaDtp)
        {
            respuestaDtp = true;
            ConsultarFraccionamientoDtpResponse objResponse = new ConsultarFraccionamientoDtpResponse();
            log.Info("[ConsultarFraccionamientoMasivo RestConsultarFraccionamientoMasivo]:Inicio");
            try
            {
                Hashtable paramHeader = new Hashtable();
                paramHeader.Add("idTransaccion", objBEAuditoriaREST.idTransaccion);
                paramHeader.Add("ipApplication", objBEAuditoriaREST.ipApplication);
                paramHeader.Add("nombreAplicacion", objBEAuditoriaREST.applicationName);
                paramHeader.Add("usuarioAplicacion", objBEAuditoriaREST.usuarioAplicacion);
                paramHeader.Add("nameRegEdit", objBEAuditoriaREST.nameRegEdit);
                paramHeader.Add("userId", objBEAuditoriaREST.userId);
                paramHeader.Add("applicationCode", objBEAuditoriaREST.applicationCode);
                paramHeader.Add("idTransaccionNegocio", objBEAuditoriaREST.idTransaccionNegocio);
                paramHeader.Add("applicationCodeWS", objBEAuditoriaREST.applicationCodeWS);
                paramHeader.Add("timestamp", objBEAuditoriaREST.timestamp);
                paramHeader.Add("msgid", objBEAuditoriaREST.msgid);

                paramHeader.Add("aplicacion", objBEAuditoriaREST.ipApplication);

                objResponse = RestServiceDP.PostInvoqueDP<ConsultarFraccionamientoDtpResponse>("urlConsutlarFraccionamientoRest", paramHeader, objIngresoExtornoRequest, "strConsultarFraccionamientoTimeOut", "strUserConsultarFraccionamiento", "strPassConsultarFraccionamiento");
            }
            catch (Exception ex)
            {
                respuestaDtp = false;
                log.ErrorFormat("Error [ConsultarFraccionamientoMasivo RestConsultarFraccionamientoMasivo]: {0} ", ex.Message);
            }
            log.Info("[ConsultarFraccionamientoMasivo RestConsultarFraccionamientoMasivo]:Fin");
            return objResponse;
        }

    }
}
