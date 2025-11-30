using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades.consultarDatosOCCRest;
using System.Collections;
using Claro.SIOP.Common;
using System.Configuration;
using log4net;
using Claro.SIOP.Entidades;

namespace Claro.SIOP.WS.consultarDatosOCCRest
{
    public class consultarDatosOCCRest
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(RestIngresoExtornoWS).Name);
        public consultarDatosOCCRest()
		{

					
		}
        public List<clbeOCC> consultarDatosOCCs(string user, string cuenta,string custcode, string periodo, ref string codRespuesta, ref string descRespuesta)
        {

            MessageResponseConsultarOCC respons = new MessageResponseConsultarOCC();
            consultarDatosOCCResponseType objResponseCliente = new consultarDatosOCCResponseType();
            consultarDatosOCCRequest objRequest = new consultarDatosOCCRequest();
            consultarDatosOCCRequestType oType = new consultarDatosOCCRequestType();            
            List<listaOpcional>  olistaopcional =new List<listaOpcional>();
            List<clbeOCC> lstOCC =new List<clbeOCC>();
            object objResponse;

            try
            {

                olistaopcional.Add(new listaOpcional() { clave = ConfigurationManager.AppSettings["clave"], valor = ConfigurationManager.AppSettings["valor"] });
                olistaopcional.Add(new listaOpcional() { clave = ConfigurationManager.AppSettings["clave2"], valor = ConfigurationManager.AppSettings["valor2"] });
              
                Hashtable datosHeader = new Hashtable();
                string fecha = DateTime.UtcNow.ToString("s") + "Z";
                datosHeader.Add("idTransaccion", DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                datosHeader.Add("msgid", DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                datosHeader.Add("timestamp", fecha);
                datosHeader.Add("userId", user);

                #region bodyCBIO
                oType.cuenta = Funciones.CheckStr(cuenta);
                oType.periodo = Funciones.CheckStr(periodo);
                oType.listaopcional = olistaopcional;
                objRequest.consultarDatosOCCRequestType = oType;
                

                #endregion
                string urlRest = "rutaWSconsultarDatosOCC";
                string urlTimeOut_Rest = "constTimeOutConsultarDatosOCCs";

                objResponse = RestServiceGeneral.PostInvoque(urlRest, urlTimeOut_Rest, datosHeader, objRequest, typeof(MessageResponseConsultarOCC));

                respons = (MessageResponseConsultarOCC)objResponse;

                foreach (datosOCC element in respons.consultarDatosOCCResponseType.responseData.datosOCC)
                {
                    clbeOCC occ = new clbeOCC();
                    if (String.IsNullOrEmpty(element.cuenta))
                    {
                        occ.Cuenta = custcode;
                    }
                    else
                    {
                        occ.Cuenta = element.cuenta.ToString();
                    }
                    occ.Razon_social = element.razonSocial.ToString();
                    occ.Nro_occ = int.Parse(element.nroOCC.ToString());
                    occ.Fac_seleccion = element.factSeleccionada.ToString();
                    occ.Periodo = int.Parse(element.periodos.ToString());
                    if (occ.Periodo == 0)
                    {
                        occ.facturada = ConfigurationManager.AppSettings["Esfacturada"];
                    }
                    else
                    {
                        occ.facturada = ConfigurationManager.AppSettings["Nofacturada"];
                    }
                    occ.Importe = element.importe.ToString();
                    occ.Nombre_occ = element.nombreOCC.ToString();
                    occ.Comentario = element.comentario.ToString();
                    occ.Fecha_ingreso = element.fecIngreso.ToString();
                    occ.Cta_contable = element.cuentaContable.ToString();
                    occ.Fecha_validez = element.fecValidez.ToString();
                    if (String.IsNullOrEmpty(element.coidPub))
                    {
                        occ.coIdPub =" ";
                        
                    }
                    else 
                    {
                        occ.coIdPub = element.coidPub.ToString();
                    }

                    if (String.IsNullOrEmpty(element.categoria))
                    {
                        
                        occ.categoria = " "; 
                    }
                    else
                    {
                        occ.categoria = element.categoria.ToString(); 
                    }
                    
                     
                    lstOCC.Add(occ);
                }
                                
                string strIdTransaccion = objResponseCliente.responseAudit.idTransaccion;
                string strCodigoRespuesta = objResponseCliente.responseAudit.codigoRespuesta;
                string strMensajeRespuesta = objResponseCliente.responseAudit.mensajeRespuesta;
                codRespuesta = strCodigoRespuesta;
                descRespuesta = strMensajeRespuesta;

            }
            catch (Exception ex)
            {
                codRespuesta = "-1";
                descRespuesta = ex.Message.ToString();
                log.ErrorFormat("Error [consultarDatosOCCs()]: {0} ", ex.Message);                

            }
            return lstOCC;
        }

    }
}
