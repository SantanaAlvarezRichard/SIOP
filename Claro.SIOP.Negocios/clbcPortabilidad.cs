using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using System.Threading.Tasks;
using Claro.SIOP.WS;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcPortabilidad
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcPortabilidad));

        public List<clbeClientePortado> GetDatosClientePortOut(string TipoDoc, string NroDoc, string NroLinea , ref string codRespuesta, ref string msgRespuesta)
        {
            return new cldalcPortabilidad().GetDatosClientePortOut(TipoDoc,NroDoc,NroLinea,ref codRespuesta,ref msgRespuesta);
        }

        public List<clbeParametroDet> GetParametros(string GrupoParametro, ref string strResponseCode, ref string strResponseMsg)
        {
            return new cldalcPortabilidad().GetParametros(GrupoParametro, ref strResponseCode, ref strResponseMsg);
        }

        public clbeClientePortado GetDeudaPortOut(string NroLinea, string FlagDisputa, int Monto, int Antiguedad, ref string strResponseCode, ref string strResponseMsg)
        {
            return new cldalcPortabilidad().GetDeudaPortOut(NroLinea, FlagDisputa, Monto, Antiguedad,ref strResponseCode, ref strResponseMsg);

        }

        public clbeClientePortado retrieveSubscriptions(string NroLinea, string currentUser, string usuario, string clave, ref string strResponseCode, ref string strResponseMsg)
        {
            return new cldalcPortabilidad().retrieveSubscriptions(NroLinea, currentUser, usuario, clave, ref strResponseCode, ref strResponseMsg);
        }

        public void RegistrarClientePortado(clbeClientePortado oCliente, string currentUser, ref string strResponseCode, ref string strResponseMsg)
        {

            new cldalcPortabilidad().RegistrarClientePortado(oCliente, currentUser, ref strResponseCode, ref strResponseMsg);
        }

        public void ActualizarEstadoCliente(clbeClientePortado oCliente, string currentUser, ref string strResponseCode, ref string strResponseMsg)
        {

            new cldalcPortabilidad().ActualizarEstadoCliente(oCliente, currentUser, ref strResponseCode, ref strResponseMsg);
        }

        public List<clbeClientePortado> ConsultarClientePortado(clbeClientePortado oCliente, string FechaPortInicio, string FechaPorFin, string GestionIni, string GestionFin, ref string strResponseCode, ref string strResponseMsg)
        {
           return new cldalcPortabilidad().ConsultarClientePortado(oCliente, FechaPortInicio, FechaPorFin, GestionIni,GestionFin, ref strResponseCode, ref strResponseMsg);
        }

        public void RegistrarProcesoPorta(ref clbeProcesoPorta oProceso, ref string strResponseCode, ref string strResponseMsg)
        {
            new cldalcPortabilidad().RegistrarProcesoPorta(ref oProceso, ref strResponseCode, ref strResponseMsg);        
        }

        public void ActualizarProcesoPorta( clbeProcesoPorta oProceso, ref string strResponseCode, ref string strResponseMsg)
        {
            new cldalcPortabilidad().ActualizarProcesoPortaCab(oProceso, ref strResponseCode, ref strResponseMsg);
        }

        public List<clbeProcesoPorta> ObtenerProcesoPorta(int? idProceso, int tipoPorta, DateTime? fechaDesde, DateTime? FechaHasta, ref string strResponseCode, ref string strResponseMsg)
        {
            return new cldalcPortabilidad().ConsultarPortaCabecera(idProceso, tipoPorta, fechaDesde, FechaHasta, ref strResponseCode, ref strResponseMsg);
        }

        public List<clbeClientePortado> ObtenerDetalleProcesoPorta(int? idProceso,  ref string strResponseCode, ref string strResponseMsg)
        {
            return new cldalcPortabilidad().ConsultarPortaDetalle(idProceso, ref strResponseCode, ref strResponseMsg);
        }

        public Task ProcesarPortIN(int idProceso, List<clbeClientePortado> ListaRegistros, string p_id_log)
        {
            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "ProcesarPortIN", "Inicio"));

            return new Task(() =>
            {
                try
                {                   
                    BWDataBSCSIX oPortaClienteBSCSIX = new BWDataBSCSIX();
                    clbeClientePortado DatosLinea = new clbeClientePortado();
                    cldalcPortabilidad oPortabilidad = new cldalcPortabilidad();
                    List<clbeClientePortado> ListaPortINDetalle = new List<clbeClientePortado>();
                    
                    string cod_respuesta ="";
                    string msg_respuesta = "";

                    ValidarEstadoLinea(idProceso, ref ListaRegistros, p_id_log);
                    ValidarLineaGWP(ref ListaRegistros, "PORT_IN", p_id_log);

                    foreach (clbeClientePortado Detalle in ListaRegistros)
                    {
                        try
                        {
                            oPortabilidad.RegistrarDetallePorta(Detalle, ref cod_respuesta, ref msg_respuesta);

                            if (!cod_respuesta.Equals("0"))
                            {
                                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", msg_respuesta));
                            }
                        }
                        catch (Exception ex)
                        {
                            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()));
                        }                     

                    }
                    
                    clbeProcesoPorta oProcesoFinal = new clbeProcesoPorta();
                    oProcesoFinal.procesoId = idProceso;
                    oProcesoFinal.tipoProceso = 1;
                    oProcesoFinal.estado = 2;
                    oProcesoFinal.observacion = "OK";
                    oProcesoFinal.nroRegistros = (ListaRegistros == null ? 0 : ListaRegistros.Count());

                    ActualizarProcesoPorta(oProcesoFinal,ref cod_respuesta, ref msg_respuesta);

                }
                catch (Exception ex)
                {
                    string cod_respuesta = "";
                    string msg_respuesta = "";

                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()));

                    clbeProcesoPorta oProcesoFinal = new clbeProcesoPorta();
                    oProcesoFinal.procesoId = idProceso;
                    oProcesoFinal.tipoProceso = 1;
                    oProcesoFinal.estado = 2;
                    oProcesoFinal.observacion = ex.Message.ToString();
                    oProcesoFinal.nroRegistros = (ListaRegistros == null ? 0 : ListaRegistros.Count());

                    ActualizarProcesoPorta(oProcesoFinal, ref cod_respuesta, ref msg_respuesta);
                }

                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "ProcesarPortIN", "Fin"));
            });

           

        }


        public Task ProcesarPortOUT(int idProceso, clbeProcesoPorta oProceso, string p_id_log)
        {
            return new Task(() =>
            {

                BWDataBSCSIX oPortaClienteBSCSIX = new BWDataBSCSIX();
                clbeClientePortado DatosLinea = new clbeClientePortado();
                cldalcPortabilidad oPortabilidad = new cldalcPortabilidad();
                List<clbeClientePortado> ListaPortOut = new List<clbeClientePortado>();

                try
                {
                   

                    string cod_respuesta = "";
                    string msg_respuesta = "";


                    ListaPortOut = oPortaClienteBSCSIX.ValidarLineaPortOUT(oProceso, ref cod_respuesta, ref msg_respuesta, p_id_log);

                    if (cod_respuesta == "0")
                    {
                        ValidarDeuda(ref ListaPortOut, idProceso, p_id_log);
                        ValidarLineaGWP(ref ListaPortOut, "PORT_OUT", p_id_log);

                        foreach (clbeClientePortado Detalle in ListaPortOut)
                        {
                            try
                            {
                                oPortabilidad.RegistrarDetallePorta(Detalle, ref cod_respuesta, ref msg_respuesta);

                                if (!cod_respuesta.Equals("0"))
                                {
                                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", msg_respuesta));
                                }
                                else
                                {
                                    foreach (clbeRecibosPortabilidad Recibo in Detalle.RecibosDeuda)
                                    {

                                        oPortabilidad.RegistrarDetalleRecibo(Detalle.ProcesoId, Detalle.ProcesoDetId, Recibo, ref cod_respuesta, ref msg_respuesta);

                                        if (!cod_respuesta.Equals("0"))
                                        {
                                            log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", msg_respuesta));
                                        }
                                    }
                                }
                            }
                            catch (Exception Ex)
                            {
                                log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", Ex.Message.ToString()));
                            }

                        }


                        clbeProcesoPorta oProcesoFinal = new clbeProcesoPorta();
                        oProcesoFinal.procesoId = idProceso;
                        oProcesoFinal.tipoProceso = 2;
                        oProcesoFinal.estado = 2;
                        oProcesoFinal.observacion = "OK";
                        oProcesoFinal.nroRegistros = (ListaPortOut == null ? 0 : ListaPortOut.Count());

                        ActualizarProcesoPorta(oProcesoFinal, ref cod_respuesta, ref msg_respuesta);


                    }
                    else
                    {
                        clbeProcesoPorta oProcesoFinal = new clbeProcesoPorta();
                        oProcesoFinal.procesoId = idProceso;
                        oProcesoFinal.tipoProceso = 2;
                        oProcesoFinal.estado = 2;
                        oProcesoFinal.observacion = msg_respuesta;
                        oProcesoFinal.nroRegistros = (ListaPortOut == null ? 0 : ListaPortOut.Count());

                        ActualizarProcesoPorta(oProcesoFinal, ref cod_respuesta, ref msg_respuesta);
                    
                    }
                         

                }
                catch (Exception ex)
                {
                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()));

                    string cod_respuesta = "";
                    string msg_respuesta = "";

                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()));

                    clbeProcesoPorta oProcesoFinal = new clbeProcesoPorta();
                    oProcesoFinal.procesoId = idProceso;
                    oProcesoFinal.tipoProceso = 2;
                    oProcesoFinal.estado = 2;
                    oProcesoFinal.observacion = ex.Message.ToString();
                    oProcesoFinal.nroRegistros = ListaPortOut.Count();

                    ActualizarProcesoPorta(oProcesoFinal, ref cod_respuesta, ref msg_respuesta);
                }
            });

        }

        public void ValidarDeuda(ref List<clbeClientePortado> ListaRegistros, int procesoId, string p_id_log )
        {    
        

            int detalleId = 0;
            clbeClientePortado DatosLineaGWP = new clbeClientePortado();
            List<clbeRecibosPortabilidad> Recibos = new List<clbeRecibosPortabilidad>();
            cldalcPortabilidad oPortabilidad = new cldalcPortabilidad();

            List<clbeClientePortado> lstRemove = new List<clbeClientePortado>();
            string cod_respuesta = "";
            string msg_respuesta = "";
            string cliente = "";
            string dni_ruc = "";

            foreach (clbeClientePortado Linea in ListaRegistros)
            {
                try
                {
                    
                    Recibos = oPortabilidad.GetDeudaClientePortOut(Linea.Custnum, ref cliente, ref dni_ruc,ref cod_respuesta, ref msg_respuesta);

                    if (cod_respuesta == "0")
                    {
                        detalleId++;
                        Linea.ProcesoId = procesoId;
                        Linea.ProcesoDetId = detalleId;
                        Linea.RecibosDeuda = Recibos;
                        Linea.Cliente = cliente;
                        Linea.NroDocumentoIden = dni_ruc;
                    }
                    else
                    {
                        lstRemove.Add(Linea);                                      
                    }       

                }
                catch (Exception ex)
                {
                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()));
                    ListaRegistros.Remove(Linea);                    
                 
                }

            }

            foreach (clbeClientePortado Linea in lstRemove)
            {
                ListaRegistros.Remove(Linea);
            }


        }

        public void ValidarLineaGWP(ref List<clbeClientePortado> ListaRegistros, string TipoProceso, string p_id_log)
        {
            
            BWDataBSCSIX oPortaClienteBSCSIX = new BWDataBSCSIX();

            int detalleId = 0;
            clbeClientePortado DatosLineaGWP = new clbeClientePortado();
            cldalcPortabilidad oPortabilidad = new cldalcPortabilidad();

            foreach (clbeClientePortado Linea in ListaRegistros.Where(x=> x.FlagEstadoError == "0"))
            {
                try
                {
                    detalleId++;
                    DatosLineaGWP = oPortabilidad.ValidarLineaGWP(Linea, TipoProceso);

                    Linea.SolicitudPorta = DatosLineaGWP.SolicitudPorta;
                    Linea.FechaPortabilidad = DatosLineaGWP.FechaPortabilidad;
                    Linea.OperadorReceptor = DatosLineaGWP.OperadorReceptor;
                    Linea.OperadorCedente = DatosLineaGWP.OperadorCedente;
                    Linea.FlagEstadoError = DatosLineaGWP.FlagEstadoError;
                    Linea.DescEstadoError = DatosLineaGWP.DescEstadoError;
                                 
                }
                catch (Exception ex)
                {                   
                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()));

                    Linea.FlagEstadoError = "3";
                    Linea.DescEstadoError = "Error al validar Linea GWP";                    
                }
            
            }
            
        }

        public void ValidarEstadoLinea(int idProceso, ref List<clbeClientePortado> ListaRegistros, string p_id_log)
        {
                        

            BWDataBSCSIX oPortaClienteBSCSIX = new BWDataBSCSIX();

            int detalleId = 0;
            clbeClientePortado DatosLinea = new clbeClientePortado();

            foreach (clbeClientePortado Linea in ListaRegistros)
            {
                try
                {
                    detalleId++;
                    DatosLinea = oPortaClienteBSCSIX.ValidarLineaPortIN(Linea, p_id_log);
                    Linea.ProcesoId = idProceso;
                    Linea.ProcesoDetId = detalleId;
                    Linea.CustomerId = DatosLinea.CustomerId;
                    Linea.CoId = DatosLinea.CoId;
                    Linea.EstadoLinea = DatosLinea.EstadoLinea;
                    Linea.Cliente = DatosLinea.Cliente;
                    Linea.NroDocumentoIden = DatosLinea.NroDocumentoIden;
                    Linea.CantidadLineas = DatosLinea.CantidadLineas;
                    Linea.Custnum = DatosLinea.Custnum;
                    Linea.FlagEstadoError = DatosLinea.FlagEstadoError;
                    Linea.DescEstadoError = DatosLinea.DescEstadoError;

                }
                catch (Exception ex)
                {
                    
                    log.Info(String.Format("[0]-[1]:[2]", p_id_log, "Error", ex.Message.ToString()));

                    Linea.ProcesoId = idProceso;
                    Linea.ProcesoDetId = detalleId;
                    Linea.FlagEstadoError = "3";
                    Linea.DescEstadoError = "Error al consultar el estado de la linea en BSCSIX";
                }

            }
          

        }


    }
}
