using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcConsolidadoConciliacion
    {
        private static ILog Log = LogManager.GetLogger(typeof(cldalcConsolidadoConciliacion));

        public List<clbeConsolidadoConciliacion> ListaReporteConsolidConcil(clbeConsolidadoConciliacion objEntConsolidadoConciliacion)
        {
            List<clbeConsolidadoConciliacion> listado = new List<clbeConsolidadoConciliacion>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FECHAPROCESO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODOACENTIDAD" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDTIPOPAGO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODOACMONEDA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODREPR" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDPLATAFORMA",DbType.Int32, ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntConsolidadoConciliacion.pFechaProceso;
                arrParam[1].Value = objEntConsolidadoConciliacion.pIdLote;
                arrParam[2].Value = objEntConsolidadoConciliacion.pCodOacEntidad;
                arrParam[3].Value = objEntConsolidadoConciliacion.pIdTipoPago;
                arrParam[4].Value = objEntConsolidadoConciliacion.pCodOacMoneda;
                arrParam[5].Value = objEntConsolidadoConciliacion.pIdReproceso;
                arrParam[6].Value = objEntConsolidadoConciliacion.PPlataformaID;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_REPORT_CONSOLID";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeConsolidadoConciliacion consolidadoConciliacion = new clbeConsolidadoConciliacion();
                        consolidadoConciliacion.pCodOacEntidad = Funciones.CheckStr(dr[0]);
                        consolidadoConciliacion.pDescripcionEntidad = Funciones.CheckStr(dr[1]);
                        consolidadoConciliacion.pIdTipoPago = Funciones.CheckInt(dr[2]);
                        consolidadoConciliacion.pDescripcionTipoPago = Funciones.CheckStr(dr[3]);
                        consolidadoConciliacion.pDescripcionPlataforma = Funciones.CheckStr(dr[4]);
                        consolidadoConciliacion.pCodOacMoneda = Funciones.CheckStr(dr[5]);
                        consolidadoConciliacion.pNomCortoMoneda = Funciones.CheckStr(dr[6]);
                        consolidadoConciliacion.pTotalRecaudacion = Funciones.CheckDecimal(dr[7]);
                        consolidadoConciliacion.pTotalPlataformas = Funciones.CheckDecimal(dr[8]);
                        consolidadoConciliacion.pDiferencia = Funciones.CheckDecimal(dr[9]);
                        consolidadoConciliacion.pConfirmacion = Funciones.CheckInt(dr["CONFIRMACION"]);
                        consolidadoConciliacion.pIdLote = Funciones.CheckInt(dr["LOTE"]);
                        consolidadoConciliacion.pFechaProceso = Funciones.CheckStr(dr["FECHA_PROC"]);
                        consolidadoConciliacion.PCntRecaudacion = Funciones.CheckInt(dr["TOTAL_REG_REC"]);
                        consolidadoConciliacion.PCntPlataforma = Funciones.CheckInt(dr["TOTAL_REG_PLA"]);
                        listado.Add(consolidadoConciliacion);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public clbeAuditReportConcil BusquedaReporteHojasTrabajo(clbeConsolidadoConciliacion c, ref List<clbeEntidadRec> listER1, ref List<clbeEntidadRec> listER2, ref List<clbePlataforma> listP1, ref List<clbePlataforma> listP2)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            /*listER1 = new List<clbeEntidadRec>();
            listER2 = new List<clbeEntidadRec>();
            listP1 = new List<clbePlataforma>();
            listP1 = new List<clbePlataforma>();*/

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_FECHAPAGO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDLOTE", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDTIPOPAGO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_MONEDA", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_CODREPR", DbType.Int32, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR_1", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CURSOR_2", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CURSOR_3", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CURSOR_4", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = c.pFechaProceso;
                arrParam[1].Value = c.pIdLote;
                arrParam[2].Value = c.pIdEntidad;
                arrParam[3].Value = c.pIdTipoPago;
                arrParam[4].Value = c.pMoneda;
                arrParam[5].Value = c.pIdReproceso;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_REPORT_HOJA_TRAB";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeEntidadRec er1 = new clbeEntidadRec();

                        er1.pCodOAC = Funciones.CheckStr(dr["CODOAC_ENTIDAD"]);
                        er1.pDescripEntRec = Funciones.CheckStr(dr["DES_ENTIDAD"]); 
                        er1.pDescripTipoPago = Funciones.CheckStr(dr["TIPO_PAGO"]);
                        er1.pFechaPago = "";
                        if (Funciones.CheckStr(dr["FECHA_PAGO"]) != "") { er1.pFechaPago = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr["FECHA_PAGO"])); }
                        er1.pDatoPago = Funciones.CheckStr(dr["DATO_PAGO"]);
                        er1.pCodCliente = Funciones.CheckStr(dr["COD_CLIENTE"]);
                        er1.pMoneda = Funciones.CheckStr(dr["MONEDA"]);
                        er1.pMonto = Funciones.CheckDecimal(dr["MONTO"]);
                        er1.pTerminal = Funciones.CheckStr(dr["TERMINAL"]);
                        er1.pDescripEstado = Funciones.CheckStr(dr["ESTADO"]);

                        er1.NRO_OPERACION = Funciones.CheckStr(dr["NRO_OPERACION"]);
                        er1.CODIGO_SAP = Funciones.CheckStr(dr["CODIGO_SAP"]);
                        er1.NRO_TRANSACCION = Funciones.CheckStr(dr["NRO_TRANSACCION"]);
                        er1.DNI = Funciones.CheckStr(dr["DNI"]);
                        er1.IDENTIFICADOR = Funciones.CheckStr(dr["IDENTIFICADOR"]);
                        er1.TRACE = Funciones.CheckStr(dr["TRACE"]);
                        er1.TELEFONO = Funciones.CheckStr(dr["TELEFONO"]);
                        er1.CODIGO_DRAM = Funciones.CheckStr(dr["CODIGO_DRAM"]);
                        er1.IDENTIFICADOR_SERVICIO = Funciones.CheckStr(dr["IDENTIFICADOR_SERVICIO"]);

                        er1.CODIGO_TRANSACCION = Funciones.CheckStr(dr["TRANSACCION_HUANCAYO"]);

                        listER1.Add(er1);
                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        clbeEntidadRec er2 = new clbeEntidadRec();

                        er2.pCodOAC = Funciones.CheckStr(dr["CODOAC_ENTIDAD"]);
                        er2.pDescripEntRec = Funciones.CheckStr(dr["DES_ENTIDAD"]);
                        er2.pDescripTipoPago = Funciones.CheckStr(dr["TIPO_PAGO"]);
                        er2.pFechaPago = "";
                        if (Funciones.CheckStr(dr["FECHA_PAGO"]) != "") { er2.pFechaPago = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr["FECHA_PAGO"])); }
                        er2.pDatoPago = Funciones.CheckStr(dr["DATO_PAGO"]);
                        er2.pCodCliente = Funciones.CheckStr(dr["COD_CLIENTE"]);
                        er2.pMoneda = Funciones.CheckStr(dr["MONEDA"]);
                        er2.pMonto = Funciones.CheckDecimal(dr["MONTO"]);
                        er2.pTerminal = Funciones.CheckStr(dr["TERMINAL"]);
                        er2.pDescripEstado = Funciones.CheckStr(dr["ESTADO"]);

                        er2.NRO_OPERACION = Funciones.CheckStr(dr["NRO_OPERACION"]);
                        er2.CODIGO_SAP = Funciones.CheckStr(dr["CODIGO_SAP"]);
                        er2.NRO_TRANSACCION = Funciones.CheckStr(dr["NRO_TRANSACCION"]);
                        er2.DNI = Funciones.CheckStr(dr["DNI"]);
                        er2.IDENTIFICADOR = Funciones.CheckStr(dr["IDENTIFICADOR"]);
                        er2.TRACE = Funciones.CheckStr(dr["TRACE"]);
                        er2.TELEFONO = Funciones.CheckStr(dr["TELEFONO"]);
                        er2.CODIGO_DRAM = Funciones.CheckStr(dr["CODIGO_DRAM"]);
                        er2.IDENTIFICADOR_SERVICIO = Funciones.CheckStr(dr["IDENTIFICADOR_SERVICIO"]);

                        er2.CODIGO_TRANSACCION = Funciones.CheckStr(dr["TRANSACCION_HUANCAYO"]);

                        listER2.Add(er2);
                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        clbePlataforma p1 = new clbePlataforma();
                        p1.CODOAC_ENTIDAD = Funciones.CheckStr(dr["CODOAC_ENTIDAD"]);
                        p1.DES_ENTIDAD = Funciones.CheckStr(dr["DES_ENTIDAD"]);                                      
                        p1.pDescripTipoPago = Funciones.CheckStr(dr["TIPO_PAGO"]);
                        p1.pOrigen = Funciones.CheckStr(dr["ORIGEN"]);
                        p1.pFechaPago = "";
                        if (Funciones.CheckStr(dr["FECHA_PAGO"]) != "") { p1.pFechaPago = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr["FECHA_PAGO"])); }
                        p1.pDatoPago = Funciones.CheckStr(dr["DATO_PAGO"]);
                        p1.pCodCliente = Funciones.CheckStr(dr["COD_CLIENTE"]);
                        p1.pNomCliente = Funciones.CheckStr(dr["NOM_CLIENTE"]);
                        p1.pNumOperacion = Funciones.CheckStr(dr["NUM_OPERACION"]);
                        p1.pNumRecibo = Funciones.CheckStr(dr["NUM_RECIBO"]);
                        p1.pMoneda = Funciones.CheckStr(dr["MONEDA"]);
                        p1.pMonto = Funciones.CheckDecimal(dr["MONTO"]);
                        p1.pTerminal = Funciones.CheckStr(dr["TERMINAL"]);
                        p1.pDescripEstado = Funciones.CheckStr(dr["ESTADO"]);

                        p1.CODIGO_SAP = Funciones.CheckStr(dr["CODIGO_SAP"]);
                        p1.NRO_TRANSACCION = Funciones.CheckStr(dr["NRO_TRANSACCION"]);
                        p1.DNI = Funciones.CheckStr(dr["DNI"]);
                        p1.IDENTIFICADOR = Funciones.CheckStr(dr["IDENTIFICADOR"]);
                        p1.TRACE = Funciones.CheckStr(dr["TRACE"]);
                        p1.TELEFONO = Funciones.CheckStr(dr["TELEFONO"]);
                        p1.CODIGO_DRAM = Funciones.CheckStr(dr["CODIGO_DRAM"]);
                        p1.IDENTIFICADOR_SERVICIO = Funciones.CheckStr(dr["IDENTIFICADOR_SERVICIO"]);

                        p1.CODIGO_TRANSACCION = Funciones.CheckStr(dr["TRANSACCION_HUANCAYO"]);

                        listP1.Add(p1);
                    }

                    dr.NextResult();

                    while (dr.Read())
                    {
                        clbePlataforma p2 = new clbePlataforma();

                        p2.CODOAC_ENTIDAD = Funciones.CheckStr(dr["CODOAC_ENTIDAD"]);
                        p2.DES_ENTIDAD = Funciones.CheckStr(dr["DES_ENTIDAD"]);
                        p2.pDescripTipoPago = Funciones.CheckStr(dr["TIPO_PAGO"]);
                        p2.pOrigen = Funciones.CheckStr(dr["ORIGEN"]);
                        p2.pFechaPago = "";
                        if (Funciones.CheckStr(dr["FECHA_PAGO"]) != "") { p2.pFechaPago = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr["FECHA_PAGO"])); }
                        p2.pDatoPago = Funciones.CheckStr(dr["DATO_PAGO"]);
                        p2.pCodCliente = Funciones.CheckStr(dr["COD_CLIENTE"]);
                        p2.pNomCliente = Funciones.CheckStr(dr["NOM_CLIENTE"]);
                        p2.pNumOperacion = Funciones.CheckStr(dr["NUM_OPERACION"]);
                        p2.pNumRecibo = Funciones.CheckStr(dr["NUM_RECIBO"]);
                        p2.pMoneda = Funciones.CheckStr(dr["MONEDA"]);
                        p2.pMonto = Funciones.CheckDecimal(dr["MONTO"]);
                        p2.pTerminal = Funciones.CheckStr(dr["TERMINAL"]);
                        p2.pDescripEstado = Funciones.CheckStr(dr["ESTADO"]);

                        p2.CODIGO_SAP = Funciones.CheckStr(dr["CODIGO_SAP"]);
                        p2.NRO_TRANSACCION = Funciones.CheckStr(dr["NRO_TRANSACCION"]);
                        p2.DNI = Funciones.CheckStr(dr["DNI"]);
                        p2.IDENTIFICADOR = Funciones.CheckStr(dr["IDENTIFICADOR"]);
                        p2.TRACE = Funciones.CheckStr(dr["TRACE"]);
                        p2.TELEFONO = Funciones.CheckStr(dr["TELEFONO"]);
                        p2.CODIGO_DRAM = Funciones.CheckStr(dr["CODIGO_DRAM"]);
                        p2.IDENTIFICADOR_SERVICIO = Funciones.CheckStr(dr["IDENTIFICADOR_SERVICIO"]);

                        p2.CODIGO_TRANSACCION = Funciones.CheckStr(dr["TRANSACCION_HUANCAYO"]);

                        listP2.Add(p2);
                    }

                    dr.Close();
                }
                
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return audit;
            
        }

        public clbeAuditReportConcil Confirmar(clbeConsolidadoConciliacion i)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_CONFIRMACION", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FECREGISTRO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_LOTE", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPOPAGO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_MONEDA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ENTIDAD", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CODREPR", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pConfirmacion;
            arrParam[1].Value = i.pFechaProceso;
            arrParam[2].Value = i.pIdLote;
            arrParam[3].Value = i.pIdTipoPago;
            arrParam[4].Value = i.pMoneda;
            arrParam[5].Value = i.pIdEntidad;
            arrParam[6].Value = i.pIdReproceso;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACT_CONFIRMAR";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar CPAGSU_ACT_CONFIRMAR.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return audit;
        }

        public void SolicitudConsolidadoInsert(clbeSolicitudConsolidado OSolicitud, ref string RespuestaCod, ref string RespuestaMsj, ref int RespuestaID) {
            try
            {
                Log.InfoFormat("SIOP.PKG_SIOP_CONCILIACION.CPAGSI_CONSOLID_FPAGO");
                Log.InfoFormat("Parametros => PI_FECHA_REP:{0}, PI_USUARIO:{1}", OSolicitud.FchSolicitud, OSolicitud.Usuario);
                RespuestaCod = string.Empty;
                RespuestaMsj = string.Empty;
                RespuestaID = 0;

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FECHA_REP" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_USUARIO" ,DbType.String ,ParameterDirection.Input),
                                                    
												    new DAABRequest.Parameter("PO_ID" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = OSolicitud.FchSolicitud;
                arrParam[1].Value = OSolicitud.Usuario;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSI_CONSOLID_FPAGO";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                IDataParameter ParamCod, ParamMsj, ParamID;
                ParamID = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 3];
                ParamCod = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                ParamMsj = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];

                RespuestaID = (Int32)ParamID.Value;
                RespuestaCod = ParamCod.Value.ToString();
                RespuestaMsj = ParamMsj.Value.ToString();
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
                RespuestaID = 0;
            }
            finally
            {
                Log.InfoFormat("Resultado => cod:{0}, msj:{1}, ID:{2}", RespuestaCod, RespuestaMsj, RespuestaID);

            }
        }
        public void SolicitudConsolidadoUpdate(clbeSolicitudConsolidado OSolicitud, ref string RespuestaCod, ref string RespuestaMsj)
        {
            try
            {
                Log.InfoFormat("SIOP.PKG_SIOP_CONCILIACION.CPAGSU_CONSOLID_FPAGO");
                Log.InfoFormat("Parametros => PI_ID:{0}, PI_ESTADO:{1}", OSolicitud.ID, OSolicitud.EstadoID);
                RespuestaCod = string.Empty;
                RespuestaMsj = string.Empty;

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_ESTADO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = OSolicitud.ID;
                arrParam[1].Value = OSolicitud.EstadoID;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSU_CONSOLID_FPAGO";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                IDataParameter ParamCod, ParamMsj;
                ParamCod = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                ParamMsj = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];

                RespuestaCod = ParamCod.Value.ToString();
                RespuestaMsj = ParamMsj.Value.ToString();
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }
            finally
            {
                Log.InfoFormat("Resultado => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);

            }
        }
        public List<clbeSolicitudConsolidado> ListaSolicitudes(string FchSolicitud, ref string RespuestaCod, ref string RespuestaMsj) {
            List<clbeSolicitudConsolidado> LstSolicitud = new List<clbeSolicitudConsolidado>();
            clbeSolicitudConsolidado OSolicitud = null;
            try
            {
                Log.InfoFormat("SIOP.PKG_SIOP_CONCILIACION.CPAGSS_CONSOLID_FPAGO");
                Log.InfoFormat("Parametros => PI_FECHAPAGO:{0}", FchSolicitud);
                RespuestaCod = string.Empty;
                RespuestaMsj = string.Empty;

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = FchSolicitud;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_CONSOLID_FPAGO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader) {
                    while (dr.Read()) {
                        OSolicitud = new clbeSolicitudConsolidado {
                            ID = Convert.ToInt32(dr["CFPN_ID"]),
                            FchReporte = Convert.ToString(dr["CFPD_FECHA_REP"]),
                            Estado = Convert.ToString(dr["CFPN_ESTADO"]),
                            Usuario = Convert.ToString(dr["CFPV_USUARIO"]),
                            FchSolicitud = Convert.ToString(dr["CFPD_FECHA_SOL"])
                        };
                        LstSolicitud.Add(OSolicitud);
                    } dr.Close();
                }

                IDataParameter DataParam1, DataParam2;
                DataParam2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                DataParam1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];

                RespuestaCod = DataParam1.Value.ToString();
                RespuestaMsj = DataParam2.Value.ToString();
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }
            finally {
                Log.InfoFormat("Resultado => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);

            }
            return LstSolicitud;
        }
        public List<clbeConsolidadoConciliacion> ConsolidadoPagos(string FchPago, ref string RespuestaCod, ref string RespuestaMsj)
        {
            List<clbeConsolidadoConciliacion> LstPagos = new List<clbeConsolidadoConciliacion>();
            clbeConsolidadoConciliacion OPagos = null;
            try
            {
                Log.InfoFormat("SIOP.PKG_SIOP_CONCILIACION.CPAGSS_REPORTE_CONSOLID_FPAGO");
                Log.InfoFormat("Parametros => PI_FECHAPAGO:{0}", FchPago);
                RespuestaCod = string.Empty;
                RespuestaMsj = string.Empty;

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = FchPago;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_REPORTE_CONSOLID_FPAGO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        OPagos = new clbeConsolidadoConciliacion
                        {
                            Trama = Convert.ToString(dr["QUERY"])
                        };
                        LstPagos.Add(OPagos);
                    } dr.Close();
                }

                IDataParameter DataParam1, DataParam2;
                DataParam2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                DataParam1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];

                RespuestaCod = DataParam1.Value.ToString();
                RespuestaMsj = DataParam2.Value.ToString();
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }
            finally
            {
                Log.InfoFormat("Resultado => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);

            }
            return LstPagos;
        }


        public ObjetoReporteHojaTrabjo DReporteHojaTrabajo(string vfechaPago, Int32 vEntidad, Int32 vTipoPago, string vMoneda, ref string RespuestaCod, ref string RespuestaMsj)
        {
            ObjetoReporteHojaTrabjo ObjReporteHojaTrabjo = new ObjetoReporteHojaTrabjo();

            try
            {
                Log.InfoFormat("SIOP.PKG_SIOP_CONCILIACION.CPAGSS_HOJA_TRAB_FPAGO");
                Log.InfoFormat("Parametros => PI_FECHAPAGO:{0}, PI_IDENTIDAD:{1}, PI_IDTIPOPAGO:{2}, PI_MONEDA:{3}", vfechaPago,vEntidad,vTipoPago,vMoneda);
                RespuestaCod = string.Empty;
                RespuestaMsj = string.Empty;

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDENTIDAD" ,DbType.Double ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDTIPOPAGO" ,DbType.Double ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_MONEDA" ,DbType.String ,ParameterDirection.Input),
												    new DAABRequest.Parameter("PO_CURSOR_1" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CURSOR_2" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CURSOR_3" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CURSOR_4" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = vfechaPago;
                arrParam[1].Value = vEntidad;
                arrParam[2].Value = vTipoPago;
                arrParam[3].Value = vMoneda;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_HOJA_TRAB_FPAGO";
                obRequest.Parameters.AddRange(arrParam);

                using (DataSet ds = obRequest.Factory.ExecuteDataset(ref obRequest))
                {
                    if (ds != null) {

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            List<cpagt_ht_entidad_rec> lTableCero = new List<cpagt_ht_entidad_rec>();
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                cpagt_ht_entidad_rec Objcpagt = new cpagt_ht_entidad_rec();
                                    Objcpagt.EREHI_ID = dr[0].ToInteger();
                                    Objcpagt.EREHI_ENTIDAD = dr[1].ToInteger();
                                    Objcpagt.EREHV_DES_ENTIDAD = dr[2].ToString();
                                    Objcpagt.EREHI_TIPO_PAGO = dr[3].ToInteger();
                                    Objcpagt.EREHV_DESC_TIPO_PAGO = dr[4].ToString();
                                    if (Funciones.CheckStr(dr[5].ToString()) != "") { Objcpagt.EREHD_FEC_PAGO = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr[5].ToString())); }
                                    Objcpagt.EREHV_DATO_PAGO = dr[6].ToString();
                                    Objcpagt.EREHV_CUSTOMER_ID = dr[7].ToString();
                                    Objcpagt.EREHV_MONEDA = dr[8].ToString();
                                    Objcpagt.EREHN_IMPORTE = dr[9].ToDecimal();
                                    Objcpagt.EREHV_TERMINAL = dr[10].ToString();
                                    Objcpagt.EREHI_ESTADO = dr[11].ToInteger();
                                    Objcpagt.EREHV_DES_ESTADO = dr[12].ToString();
                                    Objcpagt.EREHV_NUM_OPERACION = dr[13].ToString();
                                    Objcpagt.EREHV_COD_SAP = dr[14].ToString();
                                    Objcpagt.EREHV_NUMOPER_TRANSAC = dr[15].ToString();
                                    Objcpagt.EREHV_DNI = dr[16].ToString();
                                    Objcpagt.EREHV_IDENTIFICADOR = dr[17].ToString();
                                    Objcpagt.EREHV_TRACE = dr[18].ToString();
                                    Objcpagt.EREHV_TELEFONO = dr[19].ToString();
                                    Objcpagt.EREHV_COD_RA = dr[20].ToString();
                                    Objcpagt.EREHV_IDEN_SERVICIO = dr[21].ToString();
                                    Objcpagt.EREHI_CODREPROCESO = dr[22].ToInteger();
                                    Objcpagt.EREHV_COD_TRANSACCION = dr[23].ToString();
                                    lTableCero.Add(Objcpagt);                                    
                            }
                            ObjReporteHojaTrabjo.cpagt_ht_entidad_rec1 = lTableCero;
                        }

                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            List<cpagt_ht_entidad_rec> lTableUno = new List<cpagt_ht_entidad_rec>();
                            foreach (DataRow dr in ds.Tables[1].Rows)
                            {
                                    cpagt_ht_entidad_rec objcpagt2 = new cpagt_ht_entidad_rec();
                                    objcpagt2.EREHI_ID = dr[0].ToInteger();
                                    objcpagt2.EREHI_ENTIDAD = dr[1].ToInteger();
                                    objcpagt2.EREHV_DES_ENTIDAD = dr[2].ToString();
                                    objcpagt2.EREHI_TIPO_PAGO = dr[3].ToInteger();
                                    objcpagt2.EREHV_DESC_TIPO_PAGO = dr[4].ToString();
                                    if (Funciones.CheckStr(dr[5].ToString()) != "") { objcpagt2.EREHD_FEC_PAGO = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr[5].ToString())); }
                                    objcpagt2.EREHV_DATO_PAGO = dr[6].ToString();
                                    objcpagt2.EREHV_CUSTOMER_ID = dr[7].ToString();
                                    objcpagt2.EREHV_MONEDA = dr[8].ToString();
                                    objcpagt2.EREHN_IMPORTE = dr[9].ToDecimal();
                                    objcpagt2.EREHV_TERMINAL = dr[10].ToString();
                                    objcpagt2.EREHI_ESTADO = dr[11].ToInteger();
                                    objcpagt2.EREHV_DES_ESTADO = dr[12].ToString();
                                    objcpagt2.EREHV_NUM_OPERACION = dr[13].ToString();
                                    objcpagt2.EREHV_COD_SAP = dr[14].ToString();
                                    objcpagt2.EREHV_NUMOPER_TRANSAC = dr[15].ToString();
                                    objcpagt2.EREHV_DNI = dr[16].ToString();
                                    objcpagt2.EREHV_IDENTIFICADOR = dr[17].ToString();
                                    objcpagt2.EREHV_TRACE = dr[18].ToString();
                                    objcpagt2.EREHV_TELEFONO = dr[19].ToString();
                                    objcpagt2.EREHV_COD_RA = dr[20].ToString();
                                    objcpagt2.EREHV_IDEN_SERVICIO = dr[21].ToString();
                                    objcpagt2.EREHI_CODREPROCESO = dr[22].ToInteger();
                                    objcpagt2.EREHV_COD_TRANSACCION = dr[23].ToString();
                                    lTableUno.Add(objcpagt2);
                            }
                            ObjReporteHojaTrabjo.cpagt_ht_entidad_rec2 = lTableUno;
                        }

                        if (ds.Tables[2].Rows.Count > 0)
                        {
                            List<cpagt_ht_plataforma> lTableDos = new List<cpagt_ht_plataforma>();
                            foreach (DataRow dr in ds.Tables[2].Rows)
                            {
                                cpagt_ht_plataforma objcpagt3  = new cpagt_ht_plataforma();                                
                                    objcpagt3.PLAHI_ID = dr[0].ToInteger();
                                    objcpagt3.PLAHI_ENTIDAD = dr[1].ToInteger();
                                    objcpagt3.PLAHV_DES_ENTIDAD = dr[2].ToString();
                                    objcpagt3.PLAHI_TIPO_PAGO = dr[3].ToInteger();
                                    objcpagt3.PLAHV_DESC_TIPO_PAGO = dr[4].ToString();
                                    objcpagt3.PLAHV_ORIGEN = dr[5].ToString();
                                    if (Funciones.CheckStr(dr[6].ToString()) != "") { objcpagt3.PLAHD_FEC_PAGO = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr[6].ToString())); }
                                    objcpagt3.PLAHV_DATO_PAGO = dr[7].ToString();
                                    objcpagt3.PLAHV_CUSTOMER_ID = dr[8].ToString();
                                    objcpagt3.PLAHV_NOMBRE = dr[9].ToString();
                                    objcpagt3.PLAHV_NUM_OPERACION = dr[10].ToString();
                                    objcpagt3.PLAHV_RECIBO = dr[11].ToString();
                                    objcpagt3.PLAHV_MONEDA = dr[12].ToString();
                                    objcpagt3.PLAHN_IMPORTE = dr[13].ToDecimal();
                                    objcpagt3.PLAHV_ATM = dr[14].ToString();
                                    objcpagt3.PLAHI_ESTADO = dr[15].ToInteger();
                                    objcpagt3.PLAHI_DEC_ESTADO = dr[16].ToString();
                                    objcpagt3.PLAHV_COD_SAP = dr[17].ToString();
                                    objcpagt3.PLAHV_NUM_TRANSACCION = dr[18].ToString();
                                    objcpagt3.PLAHV_DNI = dr[19].ToString();
                                    objcpagt3.PLAHV_IDENTIFICADOR = dr[20].ToString();
                                    objcpagt3.PLAHV_TRACE = dr[21].ToString();
                                    objcpagt3.PLAHV_NUM_SERVICIO = dr[22].ToString();
                                    objcpagt3.PLAHV_NUM_DRAM = dr[23].ToString();
                                    objcpagt3.PLAHV_SERVICIO = dr[24].ToString();
                                    objcpagt3.PLAHI_CODREPROCESO = dr[25].ToInteger();
                                    objcpagt3.PLAHV_COD_TRANSACCION = dr[26].ToString();
                                    lTableDos.Add(objcpagt3);
                            }
                            ObjReporteHojaTrabjo.cpagt_ht_plataforma1 = lTableDos;
                        }

                        if (ds.Tables[3].Rows.Count > 0)
                        {
                            List<cpagt_ht_plataforma> lTableTres = new List<cpagt_ht_plataforma>();
                            foreach (DataRow dr in ds.Tables[3].Rows)
                            {
                                cpagt_ht_plataforma objcpagt4 = new cpagt_ht_plataforma();
                                    objcpagt4.PLAHI_ID = dr[0].ToInteger();
                                    objcpagt4.PLAHI_ENTIDAD = dr[1].ToInteger();
                                    objcpagt4.PLAHV_DES_ENTIDAD = dr[2].ToString();
                                    objcpagt4.PLAHI_TIPO_PAGO = dr[3].ToInteger();
                                    objcpagt4.PLAHV_DESC_TIPO_PAGO = dr[4].ToString();
                                    objcpagt4.PLAHV_ORIGEN = dr[5].ToString();
                                    if (Funciones.CheckStr(dr[6].ToString()) != "") { objcpagt4.PLAHD_FEC_PAGO = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr[6].ToString())); }
                                    objcpagt4.PLAHV_DATO_PAGO = dr[7].ToString();
                                    objcpagt4.PLAHV_CUSTOMER_ID = dr[8].ToString();
                                    objcpagt4.PLAHV_NOMBRE = dr[9].ToString();
                                    objcpagt4.PLAHV_NUM_OPERACION = dr[10].ToString();
                                    objcpagt4.PLAHV_RECIBO = dr[11].ToString();
                                    objcpagt4.PLAHV_MONEDA = dr[12].ToString();
                                    objcpagt4.PLAHN_IMPORTE = dr[13].ToDecimal();
                                    objcpagt4.PLAHV_ATM = dr[14].ToString();
                                    objcpagt4.PLAHI_ESTADO = dr[15].ToInteger();
                                    objcpagt4.PLAHI_DEC_ESTADO = dr[16].ToString();
                                    objcpagt4.PLAHV_COD_SAP = dr[17].ToString();
                                    objcpagt4.PLAHV_NUM_TRANSACCION = dr[18].ToString();
                                    objcpagt4.PLAHV_DNI = dr[19].ToString();
                                    objcpagt4.PLAHV_IDENTIFICADOR = dr[20].ToString();
                                    objcpagt4.PLAHV_TRACE = dr[21].ToString();
                                    objcpagt4.PLAHV_NUM_SERVICIO = dr[22].ToString();
                                    objcpagt4.PLAHV_NUM_DRAM = dr[23].ToString();
                                    objcpagt4.PLAHV_SERVICIO = dr[24].ToString();
                                    objcpagt4.PLAHI_CODREPROCESO = dr[25].ToInteger();
                                    objcpagt4.PLAHV_COD_TRANSACCION = dr[26].ToString();
                                    lTableTres.Add(objcpagt4);
                            }
                            ObjReporteHojaTrabjo.cpagt_ht_plataforma2 = lTableTres;
                        }                        
                    }
                }                

                IDataParameter DataParam1, DataParam2;
                DataParam2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                DataParam1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];

                RespuestaCod = DataParam1.Value.ToString();
                RespuestaMsj = DataParam2.Value.ToString();
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }
            finally
            {
                Log.InfoFormat("Resultado => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);

            }
            return ObjReporteHojaTrabjo;
        }

        public List<clbeEntidad> DlEntidades(ref string RespuestaCod, ref string RespuestaMsj) {

            List<clbeEntidad> lEntidades = new List<clbeEntidad>();
            clbeEntidad objEntidad = null;

            try
            {
                Log.InfoFormat("SIOP.PKG_SIOP_CONCILIACION.CPAGSS_LISTA_ENTIDADREC_FP");
                RespuestaCod = string.Empty;
                RespuestaMsj = string.Empty;

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LISTA_ENTIDADREC_FP";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        objEntidad = new clbeEntidad
                        {
                            pEntidadID = Convert.ToInt32(dr["PARDV_CODBCO_OAC"]),
                            pEntidadDescripcion = Convert.ToString(dr["PARDV_DESCRIPCION"])
                        };
                        lEntidades.Add(objEntidad);
                    } dr.Close();
                }

                IDataParameter DataParam1, DataParam2;
                DataParam2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                DataParam1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];

                RespuestaCod = DataParam1.Value.ToString();
                RespuestaMsj = DataParam2.Value.ToString();
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }
            finally
            {
                Log.InfoFormat("Resultado => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);

            }

            return lEntidades;
        
        }

        public List<clbeTipoPago> DlTipoPagos(string vFechaPago, string iCodEntidad,ref string RespuestaCod, ref string RespuestaMsj)
        {

            List<clbeTipoPago> lTipoPagos = new List<clbeTipoPago>();
            clbeTipoPago objTipoPagos = null;

            try
            {
                Log.InfoFormat("SIOP.PKG_SIOP_CONCILIACION.CPAGSS_TIPAG_EREC_CAJ_FP");
                RespuestaCod = string.Empty;
                RespuestaMsj = string.Empty;

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODOACENTIDAD" ,DbType.Int32,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };

                arrParam[0].Value = vFechaPago;
                arrParam[1].Value = iCodEntidad;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_TIPAG_EREC_CAJ_FP";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        objTipoPagos = new clbeTipoPago
                        {
                            pTipoPagoID = Convert.ToString(dr["ID_TIPOPAGO"]),
                            pTipoPagoDescripcion = Convert.ToString(dr["DES_TIPOPAGO"])
                        };
                        lTipoPagos.Add(objTipoPagos);
                    } dr.Close();
                }

                IDataParameter DataParam1, DataParam2;
                DataParam2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                DataParam1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];

                RespuestaCod = DataParam1.Value.ToString();
                RespuestaMsj = DataParam2.Value.ToString();
            }
            catch (Exception ex)
            {
                RespuestaCod = "-1";
                RespuestaMsj = Convert.ToString(ex.Message);
            }
            finally
            {
                Log.InfoFormat("Resultado => cod:{0}, msj:{1}", RespuestaCod, RespuestaMsj);

            }

            return lTipoPagos;

        }
    }
}
