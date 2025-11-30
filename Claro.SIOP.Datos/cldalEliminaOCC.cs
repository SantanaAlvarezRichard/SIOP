using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using log4net;
using System.Configuration;
using Claro.SIOP.Common;
using Claro.SIOP.Entidades;
using Claro.SIOP.WS.BookingOCCService;

namespace Claro.SIOP.Datos
{
    public class cldalEliminaOCC
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcBWConsultaLineaCuenta));
        private WS.BookingOCCService.BookingRequestWriteService oOCC = new WS.BookingOCCService.BookingRequestWriteService();

        public cldalEliminaOCC()
        {
            oOCC.Url = ConfigurationManager.AppSettings["rutaAnularOCCBSCSIX"];
            oOCC.Credentials = System.Net.CredentialCache.DefaultCredentials;
            oOCC.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["timeOut_ConsultaLineaCuentaWS"]);
        }


        public void AnulaOccsMasivas(ref clbeOCC rpt, string CustNum)
        {
            log.Info("Inicio");
            log.Info("[AnulaOccsMasivas]");
            log.InfoFormat("[Servicio]: rutaAnularOCCBSCSIX :{0}", ConfigurationManager.AppSettings["rutaAnularOCCBSCSIX"]);
            WS.BookingOCCService.bookingRequestWriteRequest objRequest = new WS.BookingOCCService.bookingRequestWriteRequest();
            WS.BookingOCCService.bookingRequestWriteResponse objResponse = new WS.BookingOCCService.bookingRequestWriteResponse();
            
            try
            {
                             
                inputAttributes oInputAttributes = new inputAttributes();
                sessionChangeRequest oSessionChangeRequest = new sessionChangeRequest();
                valuesListpartRequest[] oValues = null;
                valuesListpartRequest oValuesListpartRequest = null;
                oValues = new valuesListpartRequest[1];               
               
                oValuesListpartRequest = new valuesListpartRequest
                {                   
                    key = ConfigurationManager.AppSettings["sessionChangeRequest_key"],
                    value = ConfigurationManager.AppSettings["sessionChangeRequest_value"]
                };

                oValues[0] = oValuesListpartRequest;
                oSessionChangeRequest.values = oValues;            
                
                oInputAttributes.billingAccountIdSpecified = true;                
                oInputAttributes.actionCode = ConfigurationManager.AppSettings["actionCode"];
                oInputAttributes.feeClass = rpt.categoria;
                oInputAttributes.validFrom = Convert.ToDateTime(rpt.Fecha_validez); 
                oInputAttributes.validFromSpecified = true;
                oInputAttributes.seqno = rpt.Nro_occ;
                oInputAttributes.seqnoSpecified = true;
                if (rpt.Fac_seleccion == ConfigurationManager.AppSettings["feeTypeOCC"])
                {
                    oInputAttributes.feeType ="N";
                }
                else
                {
                    oInputAttributes.feeType = "R";
                }
                oInputAttributes.csIdPub = CustNum;                
                oInputAttributes.coIdPub = rpt.coIdPub;                
                objRequest.inputAttributes = oInputAttributes;
                objRequest.sessionChangeRequest = oSessionChangeRequest;
                log.InfoFormat("[Parametros]: actionCode :{0},feeClass :{1},validFrom :{2},seqno :{3},feeType :{4},csIdPub :{5},coIdPub :{6} ", ConfigurationManager.AppSettings["actionCode"], rpt.categoria, rpt.Fecha_validez, rpt.Nro_occ, oInputAttributes.feeType, rpt.Cuenta, rpt.coIdPub);
                objResponse=oOCC.bookingRequestWrite(objRequest);

                if (objResponse != null)
                {
                    rpt.Respuesta = 1;
                    rpt.Resultado_operacion = "Anulaciòn realizada con èxito.";
                }
                else
                {
                    rpt.Respuesta = 0;
                    rpt.Resultado_operacion = "Error de anulaciòn.";
                }
               
            }
            catch (Exception ex)
            {
                rpt.Respuesta = 0;
                rpt.Resultado_operacion = "Error de anulaciòn.";
                log.ErrorFormat("Error [AnulaOccsMasivas]: {0} ", ex.Message);
            }
            finally
            {
               
                log.Info("Fin");
            }   
        
        }
    
    }
}
