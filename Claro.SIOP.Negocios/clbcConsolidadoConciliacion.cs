using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using System.Threading.Tasks;
using log4net;
using System.IO;
using Config = System.Configuration.ConfigurationManager;

namespace Claro.SIOP.Negocios
{
    public class clbcConsolidadoConciliacion
    {
        private static ILog Log = LogManager.GetLogger(typeof(clbcConsolidadoConciliacion));

        public List<clbeConsolidadoConciliacion> ListaReporteConsolidConcil(clbeConsolidadoConciliacion objEntConsolidadoConciliacion)
        {
            return new cldalcConsolidadoConciliacion().ListaReporteConsolidConcil(objEntConsolidadoConciliacion);
        }

        public clbeAuditReportConcil BusquedaReporteHojasTrabajo(clbeConsolidadoConciliacion c, ref List<clbeEntidadRec> listER1, ref List<clbeEntidadRec> listER2, ref List<clbePlataforma> listP1, ref List<clbePlataforma> listP2)
        {
            return new cldalcConsolidadoConciliacion().BusquedaReporteHojasTrabajo(c, ref listER1, ref listER2, ref listP1, ref listP2);
        }

        public clbeAuditReportConcil Confirmar(clbeConsolidadoConciliacion i)
        {
            return new cldalcConsolidadoConciliacion().Confirmar(i); 
        }


        public Task ProcesoConsolidadoPago(string Fecha, string Usuario) {
            string RespuestaCod = string.Empty;
            string RespuestaMsj = string.Empty;
            string DirectorioArchivo = string.Empty;
            string NombreArchivo = string.Empty;
            string RutaArchivo = string.Empty;
            int RespuestaID = 0;
            int EstadoID = 0;
            byte[] ByteArchivo = null;
            clbeSolicitudConsolidado OSolicitud = null;
            clbeEnvioCorreo OEnvio = null;
            clbeArchivoAdjunto OArchivo = null;
            List<clbeArchivoAdjunto> LstArchivo = new List<clbeArchivoAdjunto>();

            return new Task(() => {
                try {
                    Log.InfoFormat("Inicio proceso Consolidado Pago => Fch:{0}, Usuario:{1}", Fecha, Usuario);

                    DirectorioArchivo = Config.AppSettings["RUTA_ConsolidadoPago"].ToString();
                    NombreArchivo = Config.AppSettings["CONS_NombreArchivoCP"].ToString();

                    OSolicitud = new clbeSolicitudConsolidado
                    {
                        FchSolicitud = Fecha,
                        Usuario = Usuario
                    };
                    new cldalcConsolidadoConciliacion().SolicitudConsolidadoInsert(OSolicitud, ref RespuestaCod, ref RespuestaMsj, ref RespuestaID);
                    if (RespuestaCod == "0")
                    {
                        List<clbeConsolidadoConciliacion> LstPagos = new cldalcConsolidadoConciliacion().ConsolidadoPagos(Fecha, ref RespuestaCod, ref RespuestaMsj);
                        if (RespuestaCod == "0") {
                            if (!Directory.Exists(DirectorioArchivo))
                            {
                                Directory.CreateDirectory(DirectorioArchivo);
                            }
                            if (LstPagos != null)
                            {
                                if (LstPagos.Count > 1) { 
                                    NombreArchivo = NombreArchivo + Fecha.Replace('/','_').Replace('/','_') + ".csv";
                                    RutaArchivo = DirectorioArchivo + NombreArchivo;

                                    if (File.Exists(RutaArchivo))
                                    {
                                        File.Delete(RutaArchivo);
                                    }

                                    using (StreamWriter FileCP = new StreamWriter(RutaArchivo,true)) {
                                        foreach (var Item in LstPagos) {
                                            FileCP.WriteLine(Item.Trama);
                                        }
                                        FileCP.Close();
                                    }

                                    ByteArchivo = FN_ConvertFiletoByte(RutaArchivo, ref RespuestaCod, ref RespuestaMsj);
                                    Log.InfoFormat("Convertir archivo a byte: {0}", RespuestaMsj);
                                    if (RespuestaCod == "0")
                                    {
                                        OArchivo = new clbeArchivoAdjunto
                                        {
                                            strNombre = NombreArchivo,
                                            strCabecera = string.Empty,
                                            byteArchivo = ByteArchivo
                                        };
                                        LstArchivo.Add(OArchivo);

                                        OEnvio = new clbeEnvioCorreo
                                        {
                                            strRemitente = Config.AppSettings["CP_Remitente"],
                                            strDestinatario = Config.AppSettings["CP_Destinatario"],
                                            strAsunto = string.Format(Config.AppSettings["CP_Asunto"],Fecha),
                                            strMensaje = string.Format(Config.AppSettings["CP_Mensaje"],Fecha,LstPagos.Count-1),
                                            strHtmlFlag = string.Empty,
                                            lstArchivoAdjunto = LstArchivo
                                        };
                                        new clbcEnvioCorreo().FN_EnvioCorreo(OEnvio, ref RespuestaCod, ref RespuestaMsj);
                                        if (RespuestaCod == "0")
                                        {
                                            EstadoID = 3;
                                        }
                                        else
                                        {
                                            EstadoID = 2;
                                        }
                                    }
                                    else {
                                        EstadoID = 3;
                                    }
                                }
                                else
                                {
                                    OEnvio = new clbeEnvioCorreo
                                    {
                                        strRemitente = Config.AppSettings["CP_Remitente"],
                                        strDestinatario = Config.AppSettings["CP_Destinatario"],
                                        strAsunto = string.Format(Config.AppSettings["CP_Asunto"], Fecha),
                                        strMensaje = string.Format(Config.AppSettings["CP_MensajeError"], Fecha),
                                        strHtmlFlag = string.Empty
                                    };
                                    new clbcEnvioCorreo().FN_EnvioCorreo(OEnvio, ref RespuestaCod, ref RespuestaMsj);

                                    RespuestaCod = "-1";
                                    RespuestaMsj = Config.AppSettings["MSJ_NoExisteReg"].ToString();
                                    EstadoID = 3;
                                }
                            }
                            else {
                                RespuestaCod = "-1";
                                RespuestaMsj = Config.AppSettings["MSJ_NoExisteReg"].ToString();
                                EstadoID = 3;
                            }
                        }

                        EstadoID = 2;
                    }
                }
                catch (Exception ex)
                {
                    RespuestaCod = "-1";
                    RespuestaMsj = Convert.ToString(ex.Message);
                    EstadoID = 3;
                }
                finally {
                    OSolicitud = new clbeSolicitudConsolidado
                    {
                        ID = RespuestaID,
                        EstadoID = EstadoID
                    };
                    new cldalcConsolidadoConciliacion().SolicitudConsolidadoUpdate(OSolicitud, ref RespuestaCod, ref RespuestaMsj);

                    if (File.Exists(RutaArchivo))
                    {
                        File.Delete(RutaArchivo);
                    }

                    Log.InfoFormat("Resultado reporte consolidado pagos => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);
                }
            });
        }

        public Task ProcesoConsolidadoPagoHT(string Fecha, string Usuario, Int32 Entidad, Int32 TipoPago, string Moneda)
        {
            string RespuestaCod = string.Empty;
            string RespuestaMsj = string.Empty;
            string DirectorioArchivo = string.Empty;
            string NombreArchivo = string.Empty;
            string RutaArchivo = string.Empty;
            int RespuestaID = 0;
            int EstadoID = 0;
            byte[] ByteArchivo = null;
            clbeSolicitudConsolidado OSolicitud = null;
            clbeEnvioCorreo OEnvio = null;
            clbeArchivoAdjunto OArchivo = null;
            List<clbeArchivoAdjunto> LstArchivo = new List<clbeArchivoAdjunto>();

            return new Task(() =>
            {
                try
                {
                    Log.InfoFormat("Inicio procesoProcesoConsolidadoPagoHT => Fch:{0}, Usuario:{1}", Fecha, Usuario);

                    DirectorioArchivo = Config.AppSettings["RUTA_ConsolidadoPago"].ToString();
                    NombreArchivo = Config.AppSettings["CONS_NombreArchivoHT"].ToString();

                    ObjetoReporteHojaTrabjo LstPagos = new cldalcConsolidadoConciliacion().DReporteHojaTrabajo(Fecha, Entidad, TipoPago, Moneda, ref RespuestaCod, ref RespuestaMsj);
                    
                    if (RespuestaCod == "0")
                        {
                            if (!Directory.Exists(DirectorioArchivo))
                            {
                                Directory.CreateDirectory(DirectorioArchivo);
                            }
                            if (LstPagos.cpagt_ht_entidad_rec1 != null || LstPagos.cpagt_ht_entidad_rec2 != null || LstPagos.cpagt_ht_plataforma1 != null || LstPagos.cpagt_ht_plataforma2 != null)
                            {
                                    NombreArchivo = NombreArchivo + Fecha.Replace('/', '_').Replace('/', '_') + ".csv";
                                    RutaArchivo = DirectorioArchivo + NombreArchivo;

                                    if (File.Exists(RutaArchivo))
                                    {
                                        File.Delete(RutaArchivo);
                                    }

                                    using (StreamWriter FileCP = new StreamWriter(RutaArchivo, true))
                                    {
                                            FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19}", "Cod Entidad", "Entidad", "Tipo Pago", "Fecha Pago", "Dato Pago", "Codigo Cliente", "Moneda", "Monto", "Nro Operacion", "Codigo Sap", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Terminal", "Estado", "Codigo Transaccion");
                                            if (LstPagos.cpagt_ht_entidad_rec1 != null)
                                            {
                                                foreach (var Item in LstPagos.cpagt_ht_entidad_rec1)
                                                {
                                                    FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19}", Item.EREHI_ENTIDAD, Item.EREHV_DES_ENTIDAD, Item.EREHV_DESC_TIPO_PAGO, Item.EREHD_FEC_PAGO, Item.EREHV_DATO_PAGO, Item.EREHV_CUSTOMER_ID, Item.EREHV_MONEDA, Item.EREHN_IMPORTE, Item.EREHV_NUM_OPERACION, Item.EREHV_COD_SAP, Item.EREHV_NUMOPER_TRANSAC, Item.EREHV_DNI, Item.EREHV_IDENTIFICADOR, Item.EREHV_TRACE, Item.EREHV_TELEFONO, Item.EREHV_COD_RA, Item.EREHV_IDEN_SERVICIO, Item.EREHV_TERMINAL, Item.EREHV_DES_ESTADO, Item.EREHV_COD_TRANSACCION);
                                                }
                                            }
                                       
                                            FileCP.WriteLine();
                                            FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19}", "Cod Entidad", "Entidad", "Tipo Pago", "Fecha Pago", "Dato Pago", "Codigo Cliente", "Moneda", "Monto", "Nro Operacion", "Codigo Sap", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Terminal", "Estado", "Codigo Transaccion");
                                            if (LstPagos.cpagt_ht_entidad_rec2 != null)
                                            {
                                                 foreach (var Item2 in LstPagos.cpagt_ht_entidad_rec2)
                                        {
                                            FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19}", Item2.EREHI_ENTIDAD, Item2.EREHV_DES_ENTIDAD, Item2.EREHV_DESC_TIPO_PAGO, Item2.EREHD_FEC_PAGO, Item2.EREHV_DATO_PAGO, Item2.EREHV_CUSTOMER_ID, Item2.EREHV_MONEDA, Item2.EREHN_IMPORTE, Item2.EREHV_NUM_OPERACION, Item2.EREHV_COD_SAP, Item2.EREHV_NUMOPER_TRANSAC, Item2.EREHV_DNI, Item2.EREHV_IDENTIFICADOR, Item2.EREHV_TRACE, Item2.EREHV_TELEFONO, Item2.EREHV_COD_RA, Item2.EREHV_IDEN_SERVICIO, Item2.EREHV_TERMINAL, Item2.EREHV_DES_ESTADO, Item2.EREHV_COD_TRANSACCION);
                                        }
                                            }
                                       
                                            FileCP.WriteLine();
                                            FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21}", "Cod Entidad", "Entidad", "Tipo Pago", "Origen", "Fecha Pago", "Dato Pago", "Codigo Cliente", "Nombre Cliente", "Num Operacion", "Num Recibo", "Moneda", "Monto", "Codigo SAP", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Estado", "Codigo Transaccion");
                                            if (LstPagos.cpagt_ht_plataforma1 != null)
                                            {
                                                 foreach (var item3 in LstPagos.cpagt_ht_plataforma1)
                                        {
                                            FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21}", item3.PLAHI_ENTIDAD, item3.PLAHV_DES_ENTIDAD, item3.PLAHV_DESC_TIPO_PAGO, item3.PLAHV_ORIGEN, item3.PLAHD_FEC_PAGO, item3.PLAHV_DATO_PAGO, item3.PLAHV_CUSTOMER_ID, item3.PLAHV_NOMBRE, item3.PLAHV_NUM_OPERACION, item3.PLAHV_RECIBO, item3.PLAHV_MONEDA, item3.PLAHN_IMPORTE, item3.PLAHV_COD_SAP, item3.PLAHV_NUM_TRANSACCION, item3.PLAHV_DNI, item3.PLAHV_IDENTIFICADOR, item3.PLAHV_TRACE, item3.PLAHV_NUM_SERVICIO, item3.PLAHV_NUM_DRAM, item3.PLAHV_SERVICIO, item3.PLAHI_DEC_ESTADO, item3.PLAHV_COD_TRANSACCION);
                                        }
                                            }
                                       
                                            FileCP.WriteLine();
                                            FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21}", "Cod Entidad", "Entidad", "Tipo Pago", "Origen", "Fecha Pago", "Dato Pago", "Codigo Cliente", "Nombre Cliente", "Num Operacion", "Num Recibo", "Moneda", "Monto", "Codigo SAP", "Nro Transaccion", "DNI", "Identificador", "Trace", "Telefono", "Codigo DRAM", "Identificador de Servicio", "Estado", "Codigo Transaccion");
                                            if (LstPagos.cpagt_ht_plataforma2 != null)
                                            {
                                               foreach (var item4 in LstPagos.cpagt_ht_plataforma2)
                                        {
                                            FileCP.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21}", item4.PLAHI_ENTIDAD, item4.PLAHV_DES_ENTIDAD, item4.PLAHV_DESC_TIPO_PAGO, item4.PLAHV_ORIGEN, item4.PLAHD_FEC_PAGO, item4.PLAHV_DATO_PAGO, item4.PLAHV_CUSTOMER_ID, item4.PLAHV_NOMBRE, item4.PLAHV_NUM_OPERACION, item4.PLAHV_RECIBO, item4.PLAHV_MONEDA, item4.PLAHN_IMPORTE, item4.PLAHV_COD_SAP, item4.PLAHV_NUM_TRANSACCION, item4.PLAHV_DNI, item4.PLAHV_IDENTIFICADOR, item4.PLAHV_TRACE, item4.PLAHV_NUM_SERVICIO, item4.PLAHV_NUM_DRAM, item4.PLAHV_SERVICIO, item4.PLAHI_DEC_ESTADO, item4.PLAHV_COD_TRANSACCION);
                                        }  
                                            }
                                       
                                        FileCP.Close();
                                    }

                                    ByteArchivo = FN_ConvertFiletoByte(RutaArchivo, ref RespuestaCod, ref RespuestaMsj);
                                    Log.InfoFormat("Convertir archivo a byte: {0}", RespuestaMsj);
                                    if (RespuestaCod == "0")
                                    {
                                        int cantidad = 0;
                                        if (LstPagos.cpagt_ht_entidad_rec1 != null)
                                        {
                                            cantidad = cantidad + LstPagos.cpagt_ht_entidad_rec1.Count - 1;
                                        }
                                        if (LstPagos.cpagt_ht_entidad_rec2 != null)
                                        {
                                             cantidad = cantidad + LstPagos.cpagt_ht_entidad_rec2.Count - 1;
                                        }
                                        if (LstPagos.cpagt_ht_plataforma1 != null)
                                        {
                                             cantidad = cantidad + LstPagos.cpagt_ht_plataforma1.Count - 1;
                                        }
                                        if (LstPagos.cpagt_ht_plataforma2 != null)
                                        {
                                            cantidad = cantidad + LstPagos.cpagt_ht_plataforma2.Count - 1;
                                        }
                                        OArchivo = new clbeArchivoAdjunto
                                        {
                                            strNombre = NombreArchivo,
                                            strCabecera = string.Empty,
                                            byteArchivo = ByteArchivo
                                        };
                                        LstArchivo.Add(OArchivo);

                                        OEnvio = new clbeEnvioCorreo
                                        {
                                            strRemitente = Config.AppSettings["CP_Remitente"],
                                            strDestinatario = Config.AppSettings["CP_Destinatario"],
                                            strAsunto = string.Format(Config.AppSettings["HT_Asunto"], Fecha),
                                            strMensaje = string.Format(Config.AppSettings["HT_Mensaje"], Fecha, cantidad),
                                            strHtmlFlag = string.Empty,
                                            lstArchivoAdjunto = LstArchivo
                                        };
                                        new clbcEnvioCorreo().FN_EnvioCorreo(OEnvio, ref RespuestaCod, ref RespuestaMsj);
                                        if (RespuestaCod == "0")
                                        {
                                            EstadoID = 3;
                                        }
                                        else
                                        {
                                            EstadoID = 2;
                                        }
                                    }
                                    else
                                    {
                                        EstadoID = 3;
                                    }
                            }
                            else
                            {
                                OEnvio = new clbeEnvioCorreo
                                {
                                    strRemitente = Config.AppSettings["CP_Remitente"],
                                    strDestinatario = Config.AppSettings["CP_Destinatario"],
                                    strAsunto = string.Format(Config.AppSettings["HT_Asunto"], Fecha),
                                    strMensaje = string.Format(Config.AppSettings["CP_MensajeError"], Fecha),
                                    strHtmlFlag = string.Empty
                                };
                                new clbcEnvioCorreo().FN_EnvioCorreo(OEnvio, ref RespuestaCod, ref RespuestaMsj);

                                RespuestaCod = "-1";
                                RespuestaMsj = Config.AppSettings["MSJ_NoExisteReg"].ToString();
                                EstadoID = 3;
                            }
                        }

                        EstadoID = 2;
                }
                catch (Exception ex)
                {
                    RespuestaCod = "-1";
                    RespuestaMsj = Convert.ToString(ex.Message);
                    EstadoID = 3;
                }
                finally
                {
                    if (File.Exists(RutaArchivo))
                    {
                        File.Delete(RutaArchivo);
                    }
                    Log.InfoFormat("Resultado reporte consolidado pagos => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);
                }
            });
        }

        private byte[] FN_ConvertFiletoByte(string RutaArchivo, ref string RespuestaCod, ref string RespuestaMsj)
        {
            byte[] byteResponse = null;
            try
            {
                byteResponse = File.ReadAllBytes(RutaArchivo);
                RespuestaCod = "0";
                RespuestaMsj = "OK";
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = ex.Message.ToString();
            }
            return byteResponse;
        }

        public List<clbeSolicitudConsolidado> FN_ListaSolicitudes(string Fecha, ref string RespuestaCod, ref string RespuestaMsj) {
            List<clbeSolicitudConsolidado> LstSolicitud = new List<clbeSolicitudConsolidado>();

            LstSolicitud = new cldalcConsolidadoConciliacion().ListaSolicitudes(Fecha, ref RespuestaCod, ref RespuestaMsj);
            if (RespuestaCod == "0")
            {
                if (LstSolicitud != null)
                {
                    if (LstSolicitud.Count == 0) {
                        RespuestaCod = "-1";
                        RespuestaMsj = Config.AppSettings["MSJ_NoExisteReg"];
                    }
                }
                else {
                    RespuestaCod = "-1";
                    RespuestaMsj = Config.AppSettings["MSJ_NoExisteReg"];
                }
            }

            return LstSolicitud;
        }

        public ObjetoReporteHojaTrabjo BReporteHojaTrabajo(string vfechaPago, Int32 vEntidad, Int32 vTipoPago, string vMoneda, ref string RespuestaCod, ref string RespuestaMsj){

            ObjetoReporteHojaTrabjo ObjReporteHojaTrabjo = new ObjetoReporteHojaTrabjo();
            try
            {
                ObjReporteHojaTrabjo = new cldalcConsolidadoConciliacion().DReporteHojaTrabajo(vfechaPago, vEntidad, vTipoPago, vMoneda, ref RespuestaCod, ref RespuestaMsj);
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }

            return ObjReporteHojaTrabjo;
        }

        public List<clbeEntidad> BlEntidades(ref string RespuestaCod, ref string RespuestaMsj) {
            
            List<clbeEntidad> lEntidades = new List<clbeEntidad>();
            try
            {
                lEntidades = new cldalcConsolidadoConciliacion().DlEntidades(ref RespuestaCod, ref RespuestaMsj);
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }

            return lEntidades;
        }

        public List<clbeTipoPago> BlTipoPagos(string vFechaPago, string iCodEntidad, ref string RespuestaCod, ref string RespuestaMsj) {

            List<clbeTipoPago> lTipoPagos = new List<clbeTipoPago>();
            try
            {
                lTipoPagos = new cldalcConsolidadoConciliacion().DlTipoPagos(vFechaPago, iCodEntidad, ref RespuestaCod, ref RespuestaMsj);
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }

            return lTipoPagos;
        }
    }
}
