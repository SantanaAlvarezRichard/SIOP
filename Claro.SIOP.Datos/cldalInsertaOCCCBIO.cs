using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using log4net;
using System.Configuration;
using Claro.SIOP.WS.CON_CREATE_OCC_WS;
using System.Globalization;
namespace Claro.SIOP.Datos
{
    public class cldalInsertaOCCCBIO
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcBWConsultaLineaCuenta));
        private WS.CON_CREATE_OCC_WS.BookingRequestWriteServiceSoap11QSService oOCC = new WS.CON_CREATE_OCC_WS.BookingRequestWriteServiceSoap11QSService();
        public cldalInsertaOCCCBIO()
        {
            oOCC.Url = ConfigurationManager.AppSettings["rutaInsertaOCCBSCSIX"];//INICIATIVA-556 SIOP 5
            oOCC.Credentials = System.Net.CredentialCache.DefaultCredentials;
            oOCC.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["timeOut_ConsultaLineaCuentaCBIOWS"]);
        }
        public void InsertaOCCCBIO(ref clbeOCC rpt,string CustNum)
        {
            log.Info("Inicio");
            log.Info("[InsertaOCCCBIO]");
            log.InfoFormat("[Servicio]: rutaInsertaOCCBSCSIX :{0}", ConfigurationManager.AppSettings["rutaInsertaOCCBSCSIX"]);
            WS.CON_CREATE_OCC_WS.bookingRequestWriteRequest objRequest = new WS.CON_CREATE_OCC_WS.bookingRequestWriteRequest();
            WS.CON_CREATE_OCC_WS.bookingRequestWriteResponse objResponse = new WS.CON_CREATE_OCC_WS.bookingRequestWriteResponse();

            try
            {
                money oAmount = new money();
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
                oInputAttributes.actionCode = ConfigurationManager.AppSettings["actionCodeInsertOCC"];
                oInputAttributes.feeClass = ConfigurationManager.AppSettings["feeClass"];

                string Fecha_validez = rpt.Fecha_validez;
                DateTime validFrom;
                validFrom = DateTime.ParseExact(Fecha_validez, "yyyyMMdd", CultureInfo.InvariantCulture);            

                oInputAttributes.validFrom = Convert.ToDateTime(validFrom);// DateTime.UtcNow.ToString("s") + "Z";
                oInputAttributes.validFromSpecified = true;
                oInputAttributes.rpcode = Convert.ToInt64(ConfigurationManager.AppSettings["rpcodeInsertOCC"]);
                oInputAttributes.spcode = Convert.ToInt64(ConfigurationManager.AppSettings["spcodeInsertOCC"]);
                oInputAttributes.sncode = rpt.Cod_Registro;
                oInputAttributes.sncodeSpecified = true;
                oInputAttributes.rpVscode = Convert.ToInt64(ConfigurationManager.AppSettings["rpVscode"]); 
                oInputAttributes.rpVscodeSpecified = true;
                oAmount.amount=Convert.ToDouble(rpt.Importe);
                oAmount.currency = ConfigurationManager.AppSettings["MonedaOCC"];
                oInputAttributes.amount = oAmount;
                oInputAttributes.remark = rpt.Comentario;
                oInputAttributes.feeType = ConfigurationManager.AppSettings["feeTypeOCC_Crear"];
                oInputAttributes.csIdPub = CustNum;
                oInputAttributes.coIdPub = rpt.coIdPub;
                objRequest.inputAttributes = oInputAttributes;
                objRequest.sessionChangeRequest = oSessionChangeRequest;
                log.InfoFormat("[Parametros]: actionCode :{0},feeClass :{1},validFrom :{2},rpcode :{3},spcode :{4},sncode :{5},rpVscode :{6},amount :{7},currency :{8},remark :{9},feeType :{10},csIdPub :{11},coIdPub :{12} ",ConfigurationManager.AppSettings["actionCode"], ConfigurationManager.AppSettings["feeClass"], rpt.Fecha_validez, Convert.ToInt64(ConfigurationManager.AppSettings["rpcodeInsertOCC"]),ConfigurationManager.AppSettings["spcodeInsertOCC"],rpt.Cod_Registro, ConfigurationManager.AppSettings["rpVscode"], rpt.Importe, ConfigurationManager.AppSettings["MonedaOCC"], rpt.Comentario, ConfigurationManager.AppSettings["feeTypeOCC"], CustNum, rpt.coIdPub);
                objResponse = oOCC.bookingRequestWrite(objRequest);

                if (objResponse != null)
                {
                    rpt.Respuesta = 1;
                    rpt.Resultado_operacion = "Insercion realizada con èxito.";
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
                rpt.Resultado_operacion = ex.Message;
                log.ErrorFormat("Error [AnulaOccsMasivas]: {0} ", ex.Message);
            }
            finally
            {

                log.Info("Fin");
            }

        }
    }
}
