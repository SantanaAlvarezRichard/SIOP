using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Entidades.CargaMasivaFinanciamiento;
using Claro.SIOP.Entidades.DataPowerRest;
using log4net;

namespace Claro.SIOP.WS.RestReference
{
    public class RestCargaMasivaFinanciamientoWS
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestCargaMasivaFinanciamientoWS).Name);

        public CargaMasivaFinanciamientoResponse GuardarArchivo(CargaMasivaFinanciamientoRequest objIngresoExtornoRequest, clbeAuditoriaRequest objBEAuditoriaREST)
        {
            CargaMasivaFinanciamientoResponse objResponse = new CargaMasivaFinanciamientoResponse();
            log.Info("[GuardarArchivo]:Inicio");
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

                objResponse = RestServiceDP.PostInvoqueDP<CargaMasivaFinanciamientoResponse>("urlFraccionamientoMasivoGuardarRest", paramHeader, objIngresoExtornoRequest, "strFraccionamientoTimeOut", "strUserFraccionamientoService", "strPassFraccionamientoService");
            }
            catch (Exception ex)
            {
                log.ErrorFormat("Error [GuardarArchivo]: {0} ", ex.Message);
            }
            log.Info("[GuardarArchivo]:Fin");
            return objResponse;
        }
    }
}
