using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Entidades.IngresoExtornoRest;
using Claro.SIOP.Entidades.DataPowerRest;
using log4net;//agregar al manual la referencia

namespace Claro.SIOP.WS
{
    public class RestIngresoExtornoWS
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestIngresoExtornoWS).Name);
        
        //--Procesar
        public clbeProcesarIngresoExtornoResponse ProcesarIngresoExtorno(clbeProcesarIngresoExtornoRequest objIngresoExtornoRequest, clbeAuditoriaRequest objBEAuditoriaREST)
        {
            clbeProcesarIngresoExtornoResponse objResponse = new clbeProcesarIngresoExtornoResponse();
            log.Info("[ProcesarIngresoExtorno]:Inicio");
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
                objResponse = RestServiceDP.PostInvoqueDP<clbeProcesarIngresoExtornoResponse>("strProcesarIngresoExtornoAsyn", paramHeader, objIngresoExtornoRequest, "strIngresoExtornoRestTimeOut", "strUsrIngresoExtornoAsynRest", "strPassIngresoExtornoAsynRest");
            }
            catch (Exception ex)
            {
                log.ErrorFormat("Error [ProcesarIngresoExtorno]: {0} ", ex.Message);
            } 
            log.Info("[ProcesarIngresoExtorno]:Fin");
            return objResponse;
        }

        //--Consultar Conciliacion
        public clbeConsConciIngresoExtornoResponse ConsultarConciliacionIngresoExtorno(clbeConsConciIngresoExtornoRequest objIngresoExtornoRequest, clbeAuditoriaRequest objBEAuditoriaREST)
        {
            clbeConsConciIngresoExtornoResponse objResponse = new clbeConsConciIngresoExtornoResponse();
            log.Info("[clbeConsConciIngresoExtornoResponse]:Inicio");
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
                objResponse = RestServiceDP.PostInvoqueDP<clbeConsConciIngresoExtornoResponse>("strConsConciIngresoExtornoAsyn", paramHeader, objIngresoExtornoRequest, "strIngresoExtornoRestTimeOut", "strUsrIngresoExtornoAsynRest", "strPassIngresoExtornoAsynRest");
            }
            catch (Exception ex)
            {
                log.ErrorFormat("Error [clbeConsConciIngresoExtornoResponse]: {0} ", ex.Message);
            }
            log.Info("[clbeConsConciIngresoExtornoResponse]:Fin");
            return objResponse;
        }

        //--Consultar Proceso
        public clbeConsProcIngresoExtornoResponse ConsultarProcesoIngresoExtorno(clbeConsProcIngresoExtornoRequest objIngresoExtornoRequest, clbeAuditoriaRequest objBEAuditoriaREST)
        {
            clbeConsProcIngresoExtornoResponse objResponse = new clbeConsProcIngresoExtornoResponse();
            log.Info("[ProcesarIngresoExtorno]:Inicio");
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
                objResponse = RestServiceDP.PostInvoqueDP<clbeConsProcIngresoExtornoResponse>("strConsProcProcesarIngresoExtornoAsyn", paramHeader, objIngresoExtornoRequest, "strIngresoExtornoRestTimeOut", "strUsrIngresoExtornoAsynRest", "strPassIngresoExtornoAsynRest");
            }
            catch (Exception ex)
            {
                log.ErrorFormat("Error [ProcesarIngresoExtorno]: {0} ", ex.Message);
            }
            log.Info("[ProcesarIngresoExtorno]:Fin");
            return objResponse;
        }


    }
}
