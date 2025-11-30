using System;
using System.Collections;
using Claro.SIOP.Entidades;
using System.Configuration;
using Claro.SIOP.WS;

namespace Claro.SIOP.Datos
{
    public class cldalcTransaccionPagos
    {
        public cldalcTransaccionPagos() { }
 
        public clbeInOut crearPago(clbeInOut pago)
        {
            WS.TransaccionPagos.CrearPagoDetServicioReqType servreq = new WS.TransaccionPagos.CrearPagoDetServicioReqType();
            WS.TransaccionPagos.CrearPagoDetServicioReqType[] opagoservreq = new WS.TransaccionPagos.CrearPagoDetServicioReqType[1];
            WS.TransaccionPagos.CrearPagoDetDocumentoReqType docureq = new WS.TransaccionPagos.CrearPagoDetDocumentoReqType();
            WS.TransaccionPagos.CrearPagoDetDocumentoReqType[] opagodocreq = new WS.TransaccionPagos.CrearPagoDetDocumentoReqType[1];
            WS.TransaccionPagos.TransaccionPagos transaccion = new WS.TransaccionPagos.TransaccionPagos();
            transaccion.Url = ConfigurationManager.AppSettings["strRutaWSOACTransaccionPagos"]; 

            string xCodAplicacion; 
            string xCodMoneda; 
            string xTipoIdentific;
            string xDatoIdentific; 
            string xNombreCliente; 
            string xTrace; 
            string xRucAcreedor; 
            string xNroIdentifCli; 
            string xNroOperacionCobr; 
            string xNroOperacionAcre; 
            string xNroReferencia;
            string xCodZonaDeudor; 
            string xDatoTransaccion;
            Claro.SIOP.WS.TransaccionPagos.CrearPagoDetServicioRespType[] xDetDocumentos;
            string xErrStatus; 
            string xErrMessage;

            string extorno = null;
            
            extorno = pago.pExtorno;

            docureq.pTipoServicio = pago.pTipoServicio;
            docureq.pNumeroDoc = pago.pNumeroDoc;
            docureq.pMontoOrigDeuda = pago.pMontoOrigDeuda;
            docureq.pMontoPagado = pago.pMontoPagado;
            docureq.pPeriodoCotizacion = pago.pPeriodoCotizacion;
            docureq.pCodConcepto1 = pago.pCodConcepto1;
            docureq.pCodConcepto2 = pago.pCodConcepto2;
            docureq.pCodConcepto3 = pago.pCodConcepto3;
            docureq.pCodConcepto4 = pago.pCodConcepto4;
            docureq.pCodConcepto5 = pago.pCodConcepto5;
            docureq.pImporteConcepto1 = pago.pImporteConcepto1;
            docureq.pImporteConcepto2 = pago.pImporteConcepto2;
            docureq.pImporteConcepto3 = pago.pImporteConcepto3;
            docureq.pImporteConcepto4 = pago.pImporteConcepto4;
            docureq.pImporteConcepto5 = pago.pImporteConcepto5;
            docureq.pDatoDocumento = pago.pDatoDocumento;
            
            if (pago.pNumeroDoc != "")
            {
            opagodocreq[0] = docureq;
            }

            servreq.pEstadoDeudor = "";// pago.pEstadoDeudor;
            servreq.pCodTipoServicio = pago.pTipoServicio;
            servreq.pNroDocs = pago.pNroDocs;
            servreq.pMontoPagado = pago.pMontoPagado;
            servreq.pDatoServicio = pago.pDatoServicio;
            
            //servreq.pDetalleDocs[0] = opagodocreq[0];

            opagoservreq[0] = servreq;
            opagoservreq[0].pDetalleDocs = opagodocreq;
           
            transaccion.crearPago(
            "",//pago.IdCor.ToString(),
            pago.pCodAplicacion,
            ref extorno,
            pago.pCodBanco,
            pago.pCodReenvia,
            pago.pCodMoneda,
            pago.pTipoIdentific,
            pago.pDatoIdentific,
            pago.pFechaHora,
            "", //pago.pTrace,
            pago.pNroOperacion,
            pago.pNombreComercio,
            pago.pNroComercio,
            pago.pCodAgencia,
            pago.pCodCanal,
            pago.pCodCiudad,
            pago.pNroTerminal,
            pago.pPlaza,
            pago.pMedioPago,
            pago.pNroReferencia,
            pago.pNroCheque1,
            pago.pNroCheque2,
            pago.pNroCheque3,
            pago.pPlazaBcoCheque1,
            pago.pPlazaBcoCheque2,
            pago.pPlazaBcoCheque3,
            pago.pBcoGiradCheque1,
            pago.pBcoGiradCheque2,
            pago.pBcoGiradCheque3,
            pago.pPagoEfectivo,
            pago.pPagoTotal,
            pago.pDatoTransaccion,
            opagoservreq,
            out xCodAplicacion,
            out xCodMoneda,
            out xTipoIdentific,
            out xDatoIdentific,
            out xNombreCliente,
            out xTrace,
            out xRucAcreedor,
            out xNroIdentifCli,
            out xNroOperacionCobr,
            out xNroOperacionAcre,
            out xNroReferencia,
            out xCodZonaDeudor,
            out xDatoTransaccion,
            out xDetDocumentos,
            out xErrStatus,
            out xErrMessage
                );
            if (xErrStatus == "E")
            {
                pago.resultado = -1;
            }
            else if (xErrStatus == null)
            {
                pago.resultado = -1;
            }
            else
            {
                pago.resultado = Convert.ToInt32(xErrStatus);
            }
            pago.MsgError = xErrMessage;

            return pago;
        }

        public clbeInOut anularPago(clbeInOut pago)
        {
            WS.TransaccionPagos.TransaccionPagos transaccion = new WS.TransaccionPagos.TransaccionPagos();
            transaccion.Url = ConfigurationManager.AppSettings["strRutaWSOACTransaccionPagos"];

            string fechahoraOrig;
            string xCodAplicacion; 
            string xExtorno; 
            string xCodMoneda; 
            string xTipoIdentific; 
            string xDatoIdentific; 
            string xNombreCliente; 
            string xTrace; 
            string xRucAcreedor; 
            string xNroIdentifCli; 
            string xNroOperacionCobr; 
            string xNroOperacionAcre; 
            string xNroReferencia; 
            string xImportePago; 
            string xCodZonaDeudor; 
            string xNroServAnulados; 
            Claro.SIOP.WS.TransaccionPagos.CrearAnulDetServicioRespType[] xDetDocumentos; 
            string xErrStatus; 
            string xErrMessage;
            //string extorno = "0";

            fechahoraOrig = pago.pFechaHoraOrig.ToString("yyyy-MM-dd") + "T00:00:00.000-05:00";

            transaccion.crearAnulacion(
            pago.IdCor.ToString(),
            pago.pCodAplicacion,
            pago.pExtorno,
            "",//pago.pCodBanco,
            "",//pago.pCodReenvia,
            "",//pago.pCodMoneda,
            "",//pago.pTipoIdentific,
            "",//pago.pDatoIdentific,
            pago.pFechaHora,
            "", //pago.pTrace,
            pago.pNroOperacion,
            "", //pago.pNombreComercio,
            "", //pago.pNroComercio,
            "", //pago.pCodAgencia,
            "", //pago.pCodCanal,
            "", //pago.pCodCiudad,
            "", //pago.pNroTerminal,
            "", //pago.pPlaza,
            "", //pago.pNroReferencia,
            "",//pago.pImporteConcepto1,
            "", //pago.pCodTipoServicio,
            "", //pago.pCodBancoOrig,
            "", //pago.pCodReenviaOrig,
            "", //pago.pTraceOrig,
            //pago.pFechaHoraOrig.ToString("YYYY-MM-DD") + "T00:00:00.000-05:00",
            fechahoraOrig,
            pago.pNroOperCobOrig,
            "",
            out xCodAplicacion,
            out xExtorno,
            out xCodMoneda,
            out xTipoIdentific,
            out xDatoIdentific,
            out xNombreCliente,
            out xTrace,
            out xRucAcreedor,
            out xNroIdentifCli,
            out xNroOperacionCobr,
            out xNroOperacionAcre,
            out xNroReferencia,
            out xImportePago,
            out xCodZonaDeudor,
            out xNroServAnulados,
            out xDetDocumentos,
            out xErrStatus,
            out xErrMessage
                );
            if (xErrStatus == "E")
            {
                pago.resultado = -1;
            }
            else if (xErrStatus == null)
            {
                pago.resultado = -1;
            }
            else
            {
            pago.resultado = Convert.ToInt32(xErrStatus);
            }
            pago.MsgError = xErrMessage;


            return pago;
        }
       
    }
}
