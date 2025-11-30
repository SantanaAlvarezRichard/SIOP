using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using System.Configuration;
using Claro.SIOP.Common;
using log4net;
using Claro.SIOP.WS.WSDAT_BSCSIX;

namespace Claro.SIOP.Datos
{
    public class BWDataBSCSIX
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BWDataBSCSIX));

        public clbeClientePortado ValidarLineaPortIN(clbeClientePortado oPorta, string p_id_log)
       {
            
          bscsixSOAP11BindingQSService oBscsIx = new bscsixSOAP11BindingQSService();
          
        infoClienteLineaRequestType request = new infoClienteLineaRequestType();
          infoClienteLineaResponseType response = new infoClienteLineaResponseType();

           HeaderRequestType HeaderRequest = new HeaderRequestType();

           clbeClientePortado oRespuesta = new clbeClientePortado();
              
           oBscsIx.Url = ConfigurationManager.AppSettings["ConstUrlWSDataBSCSIX"];
           oBscsIx.Timeout = Funciones.CheckInt(ConfigurationSettings.AppSettings["TimeoutWSDataBSCSIX"]);
            
            try 
	        {
                HeaderRequest.canal = "";
                HeaderRequest.idAplicacion = Funciones.CheckInt(ConfigurationSettings.AppSettings["CodAplicacion"]);
                HeaderRequest.usuarioAplicacion = Funciones.CheckStr(oPorta.Usuario);
                HeaderRequest.usuarioSesion = Funciones.CheckStr(oPorta.Usuario);
                HeaderRequest.idTransaccionESB = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Funciones.CheckStr(oPorta.ProcesoId);
                HeaderRequest.idTransaccionNegocio = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Funciones.CheckStr(oPorta.ProcesoId);
                HeaderRequest.fechaInicio = DateTime.Now;
                HeaderRequest.nodoAdicional = "";

                request.linea = "51" + oPorta.NroLinea;      
		        response = oBscsIx.infoClienteLinea(request);
                
                if (response.responseStatus.codigoRespuesta.Equals("0"))
                {                    
                    if (response.responseData.lista != null)
                    {   
                        foreach (var item in response.responseData.lista)
                        {
                            oRespuesta.CustomerId = Funciones.CheckStr(item.customerId);
                            oRespuesta.CoId = Funciones.CheckStr(item.coId);
                            oRespuesta.NroLinea = Funciones.CheckStr(oPorta.NroLinea);
                            //oRespuesta.rsDesc = Funciones.CheckStr(item.rsDesc);
                            oRespuesta.EstadoLinea = Funciones.CheckStr(item.chStatus);
                            oRespuesta.Cliente = Funciones.CheckStr(item.ccname);
                            oRespuesta.NroDocumentoIden = Funciones.CheckStr(item.rucDni);
                            oRespuesta.CantidadLineas = Funciones.CheckInt(item.lineas);
                            oRespuesta.Custnum = Funciones.CheckStr(item.custnum);
                            oRespuesta.FlagEstadoError = "0";
                            oRespuesta.DescEstadoError = "OK";
                        }
                    }

                    else
                    {
                        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Linea", oPorta.NroLinea));
                        log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", "No se encontro informacion de la linea consultada en BSCSIX"));

                        oRespuesta.NroLinea = oPorta.NroLinea;
                        oRespuesta.FlagEstadoError = "1";
                        oRespuesta.DescEstadoError = "No se encontro informacion de la linea consultada en BSCSIX";
                    }
                }            
                

                return oRespuesta;

	        }
	        catch (Exception Ex)
	        {
                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", Ex.Message.ToString()));
                oRespuesta.NroLinea = oPorta.NroLinea;
                oRespuesta.FlagEstadoError = "2";
                oRespuesta.DescEstadoError = "Error al consultar el estado de la linea en BSCSIX";
                return oRespuesta;
	        }

       }

       public List<clbeClientePortado> ValidarLineaPortOUT(clbeProcesoPorta oPorta, ref string cod_resultado, ref string msg_resultado, string p_id_log)
       {
          bscsixSOAP11BindingQSService oBscsIx = new bscsixSOAP11BindingQSService();

           infoClientePortadoRequestType request = new infoClientePortadoRequestType();
          infoClientePortadoResponseType response = new infoClientePortadoResponseType();

           oBscsIx.Url = ConfigurationManager.AppSettings["ConstUrlWSDataBSCSIX"];
           oBscsIx.Timeout = Funciones.CheckInt(ConfigurationSettings.AppSettings["TimeoutWSDataBSCSIX"]);

           List<clbeClientePortado> lstLineasPortadas = new List<clbeClientePortado>();

           HeaderRequestType HeaderRequest = new HeaderRequestType();

           try
           {

               HeaderRequest.canal = "";
               HeaderRequest.idAplicacion = Funciones.CheckInt(ConfigurationSettings.AppSettings["CodAplicacion"]);
               HeaderRequest.usuarioAplicacion = Funciones.CheckStr(oPorta.usuarioReg);
               HeaderRequest.usuarioSesion = Funciones.CheckStr(oPorta.usuarioReg);
               HeaderRequest.idTransaccionESB = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Funciones.CheckStr(oPorta.procesoId);
               HeaderRequest.idTransaccionNegocio = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Funciones.CheckStr(oPorta.procesoId);
               HeaderRequest.fechaInicio = DateTime.Now;
               HeaderRequest.nodoAdicional = "";

               request.fechaIni = Convert.ToDateTime(oPorta.fechaInicial).ToString("yyyyMMdd");
               request.fechaFin = Convert.ToDateTime(oPorta.fechaFinal).ToString("yyyyMMdd");

               log.Info(String.Format("[0]-[1]:[2]", p_id_log, "FechaInicial", Convert.ToDateTime(oPorta.fechaInicial).ToString("yyyyMMdd")));
               log.Info(String.Format("[0]-[1]:[2]", p_id_log, "FechaInicial", Convert.ToDateTime(oPorta.fechaFinal).ToString("yyyyMMdd")));

               response = oBscsIx.infoClientePortado(request);

               if (response.responseData.lista.Count() > 0)
               {
                   foreach (var item in response.responseData.lista)
                   {
                       clbeClientePortado Linea = new clbeClientePortado();

                       Linea.CustomerId = Funciones.CheckStr(item.customerId);
                       Linea.FechaActivacion = Funciones.CheckDate(item.chValidFromFormat).ToString();
                       Linea.NroLinea = (item.dnNum.Trim().Length > 2 ? item.dnNum.Trim().Substring(2) : Funciones.CheckStr(item.dnNum)); 
                       Linea.CoId = Funciones.CheckStr(item.coId);
                       Linea.FechaActivacion = Funciones.CheckDate(item.chValidFrom).ToString();
                       Linea.EstadoLinea = Funciones.CheckStr(item.chStatus);                      
                       Linea.Custnum = Funciones.CheckStr(item.custnum);
                       Linea.FlagEstadoError = "0";
                       Linea.DescEstadoError = "OK";

                       lstLineasPortadas.Add(Linea);
                   }

                   cod_resultado = "0";
                   msg_resultado = "OK";
               }
               else
               {
                   log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", "No se registros que realizaron PORT OUT en BSCSIX"));

                   cod_resultado = "1";
                   msg_resultado = "No se registros que realizaron PORT OUT en BSCSIX";
               }

               return lstLineasPortadas;

           }
           catch (Exception Ex)
           {
               log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", Ex.Message.ToString()));

               cod_resultado = "2";
               msg_resultado = "Error al consultar las portabilidades de BSCSIX";
               return null;
           }

       }   

    }
}
