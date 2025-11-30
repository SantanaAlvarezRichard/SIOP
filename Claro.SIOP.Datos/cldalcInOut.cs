using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using System.Collections;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using log4net;
using System.Configuration;

namespace Claro.SIOP.Datos
{
    public class cldalcInOut
    {
        private OracleConnection con;
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcInOut));
        private static string verificarCadenaConexion(string pc_cadConexion)
        {
            char[] delimit = new char[] { ';' };
            string newcad = pc_cadConexion.Trim();
            int Posicion;
            pc_cadConexion = string.Empty;
            foreach (string substr in newcad.Split(delimit))
            {
                Posicion = 0;
                Posicion = substr.IndexOf("Pooling");
                if (Posicion == -1 && !(string.IsNullOrEmpty(substr)))
                {
                    pc_cadConexion = string.Concat(pc_cadConexion, substr, ";");
                }
            }
            pc_cadConexion = pc_cadConexion.Trim();
            return pc_cadConexion;
        }

        //-------- GB 05-2014
        public List<clbeInOut> consultarInOut(int tipo, string tipofuente, int idfuente, int idservicio, int idFiltro, int idFiltroEstado, DateTime fecini, DateTime fecfin, string _idATM)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_tipo", DbType.Int16, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_tipofuente", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_idfuente", DbType.Int16, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_idservicio", DbType.Int16, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_filtro", DbType.Int16, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_filtroestado", DbType.Int16, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_fec_ini", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_fec_fin", DbType.Date, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("p_idATM", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = tipo;
                arrParam[1].Value = tipofuente;
                arrParam[2].Value = idfuente;
                arrParam[3].Value = idservicio;
                arrParam[4].Value = idFiltro;
                arrParam[5].Value = idFiltroEstado;
                arrParam[6].Value = fecini;
                arrParam[7].Value = fecfin;
                arrParam[8].Value = _idATM;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_LISTA_INOUT";
                obRequest.Parameters.AddRange(arrParam);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.IdCor = Funciones.CheckDecimal(dr["IDCOR"]);
                        item.IdDoc = Funciones.CheckDecimal(dr["IDDOC"]);
                        item.CodCli = Funciones.CheckStr(dr["CODCLI"]);
                        item.NomCli = Funciones.CheckStr(dr["NOMCLI"]);
                        item.DescMoneda = Funciones.CheckStr(dr["MONEDA"]);
                        item.Monto = Funciones.CheckDecimal(dr["MONTO"]);
                        item.MontoStr = String.Format("{0:0.00}", Funciones.CheckDecimal(dr["MONTO"]));
                        item.FecPago = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dr["FECPAGO"].ToString()));
                        item.CodFuente = Funciones.CheckInt(dr["CODFUENTE"]);
                        item.NomFuente = Funciones.CheckStr(dr["NOMFUENTE"]);
                        item.DescServicio = Funciones.CheckStr(dr["DESCSERV"]);
                        item.bdDest = Funciones.CheckInt(dr["BD"]);
                        item.NroOpe = Funciones.CheckStr(dr["NROOPE"]);
                        item.Recibo = Funciones.CheckStr(dr["RECIBO"]);
                        item.CodBan = Funciones.CheckStr(dr["CODBAN"]);
                        item.resultado = Funciones.CheckInt(dr["RESULTADO"]);
                        item.MsgError = Funciones.CheckStr(dr["MSGERR"]);
                        item.CodAgencia = Funciones.CheckStr(dr["AGENCIASAP"]);
                        item.Estado = Funciones.CheckInt(dr["ESTADO"]);
                        item.EstadoDesc = Funciones.CheckStr(dr["ESTADO_DESC"]);
                        item.pCodAplicacion = Funciones.CheckStr(dr["WS_CODAPLICACION"]);
                        item.pExtorno = Funciones.CheckStr(dr["WS_EXTORNO"]);
                        item.pCodBanco = Funciones.CheckStr(dr["WS_CODBANCO"]);
                        item.pCodReenvia = Funciones.CheckStr(dr["WS_CODREENVIA"]);
                        item.pCodMoneda = Funciones.CheckStr(dr["WS_CODMONEDA"]);
                        item.pTipoIdentific = Funciones.CheckStr(dr["WS_TIPOIDENTIF"]);
                        item.pDatoIdentific = Funciones.CheckStr(dr["WS_DATOIDENTIF"]);
                        item.pFechaHora = Funciones.CheckStr(dr["WS_FECHAHORA"]);
                        item.pNroOperacion = Funciones.CheckStr(dr["WS_NROOPERACION"]);
                        item.pMedioPago = Funciones.CheckStr(dr["WSI_MEDIOPAGO"]);
                        item.pPagoTotal = Funciones.CheckDecimal(dr["WSI_PAGOTOTAL"]);
                        item.pTipoServicio = Funciones.CheckStr(dr["WS_TIPOSERVICIO"]);
                        item.pNroDocs = Funciones.CheckDecimal(dr["WSI_NRODOCS"]);
                        item.pMontoPagado = Funciones.CheckDecimal(dr["WSI_MONTOPAGADO"]);
                        item.pNumeroDoc = Funciones.CheckStr(dr["WSI_NUMERODOC"]);
                        item.pImportePago = Funciones.CheckDecimal(dr["WSA_IMPORTEPAGO"]);
                        item.pFechaHoraOrig = Funciones.CheckDate(dr["wsa_fechahoraorig"]);
                        item.pCodTipoServicio = Funciones.CheckStr(dr["WS_TIPOSERVICIO"]);
                        item.pNroOperCobOrig = Funciones.CheckStr(dr["WSA_NROOPECOBORIG"]);
                        item.Observaciones = Funciones.CheckStr(dr["OBSERVACIONES"]);
                        item.Motanu = Funciones.CheckStr(dr["MOTIVO_ANULACION"]);
                        item.pIdATM = Funciones.CheckStr(dr["ID_ATM"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result =   null;
            }
            return result;
        }
          
        public clbeInOut obtenerDatosAnularSAP(decimal nroDoc)
        {
            clbeInOut result = null;
            if (nroDoc == null)
                return result;
            result = new clbeInOut();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                     new DAABRequest.Parameter("p_nrodoc", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_coderror", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_deserror", DbType.String,1000, ParameterDirection.Output)
                                                     };
                arrParam[0].Value = Convert.ToString(nroDoc);
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_OBTIENE_DATOS_SAP";
                obRequest.Parameters.AddRange(arrParam);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        result.IdDoc = Funciones.CheckDecimal(dr["NRODOCUMENTO"]);
                        result.Ejercicio = Funciones.CheckStr(dr["EJERCICIO"]);
                        result.Periodo = Funciones.CheckStr(dr["PERIODO"]);
                        result.FecCont = Funciones.CheckStr(dr["FECCONT"]);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }
            return result;
        }
        
        public List<clbeInOut> consultarMotivos(int fteDest)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_fte_dest", DbType.Int16, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = Convert.ToString(fteDest);
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_LISTA_MOTIVOS";
                obRequest.Parameters.AddRange(arrParam);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.Motanu = Funciones.CheckStr(dr["IDMotivo"]);
                        item.DesMotanu = Funciones.CheckStr(dr["Descripcion"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public void ActualizaEstado(decimal idcorrelativo, string usermod, int motivo, int codresp, string desresp, string observ, string motanulacion, ref int coderr, ref string deterr)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                     new DAABRequest.Parameter("p_idcor", DbType.Double, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_usermod", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_motivo", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_codres", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_desres", DbType.String,1000, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_observ", DbType.String,500, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_motivodesc", DbType.String,500, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String,1000, ParameterDirection.Output)
                                                     };

                int i;
                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = idcorrelativo;
                arrParam[1].Value = usermod;
                arrParam[2].Value = motivo;
                arrParam[3].Value = codresp;
                arrParam[4].Value = desresp;
                arrParam[5].Value = observ;
                arrParam[6].Value = motanulacion;
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_ACTUALIZA_ESTADO_IO";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_resultado = obRequest.Parameters[7];
                dynamic _p_msgerr = obRequest.Parameters[8];
                coderr = _p_resultado.Value;
                deterr = _p_msgerr.Value;
            }
            catch (Exception ex)
            {
                coderr = 1;
                deterr = ex.Message.ToString();
            }
        }

        public List<clbeInOut> reporteTPI(DateTime fecini, DateTime fecfin, int tipobusqueda)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("P_Tipo_Busqueda", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("P_fechainicio", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("P_fechafin", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("CUR_TPI", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = Convert.ToString(tipobusqueda);
                arrParam[1].Value = Convert.ToString(fecini);
                arrParam[2].Value = Convert.ToString(fecfin);
                
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_REPORTE_TPI";
                obRequest.Parameters.AddRange(arrParam);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.IdCor = Funciones.CheckInt(dr["IDCON"]);
                        item.SerSut = Funciones.CheckStr(dr["SERIE_RECIBO_GENERAL"]);
                        item.NroDocumento = Funciones.CheckStr(dr["CORRELATIVO_RECIBO_GENERAL"]);
                        item.Recibo = Funciones.CheckStr(dr["RECIBO_HRE"]);
                        item.xFechaEmision = Funciones.CheckStr(dr["FECHA_EMISION"]);
                        item.Monto = Funciones.CheckDecimal(dr["IMPORTE_DE_PAGO"]);
                        item.FecPago = Funciones.CheckStr(dr["FECHA_PAGO"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeInOut> reporteAuditoria(DateTime fecini, DateTime fecfin, String user, Int16 filtro)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("v_fechainicio", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("v_fechafin", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("v_userid", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("v_filtro", DbType.Int16, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("CUR_AUDIT", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = Convert.ToString(fecini);
                arrParam[1].Value = Convert.ToString(fecfin);
                arrParam[2].Value = Convert.ToString(user);
                arrParam[3].Value = Convert.ToString(filtro);
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_LISTA_HISTORICO_INOUT";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.Usuanu = Funciones.CheckStr(dr["Usuario"]);
                        item.EstadoDesc = Funciones.CheckStr(dr["Estado"]);
                        item.CodCli = Funciones.CheckStr(dr["Codigo_Cliente"]);
                        item.Celular = Funciones.CheckStr(dr["Numero_Celular"]);
                        item.Monto = Funciones.CheckDecimal(dr["Monto"]);
                        item.NomCli = Funciones.CheckStr(dr["Cliente"]);
                        item.DescServicio = Funciones.CheckStr(dr["Servicio"]);
                        item.FecPago = Funciones.CheckStr(dr["Fecha"]);
                        item.NomFuente = Funciones.CheckStr(dr["Canal_Recaudo"]);
                        item.MsgError = Funciones.CheckStr(dr["Observaciones"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
        
        public clbeInOut PagoLDI(clbeInOut rpt)
        {
            clbeInOut result = null;
            if (rpt == null)
                return result;
            result = new clbeInOut();
            result = rpt;
            String fecorig = null;
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                     new DAABRequest.Parameter("p_tipo", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_NroOperacion", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_customerid", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_custcode", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_nrofactura", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_codbanco", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_nroreferencia", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_referencia", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_fechapago", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_monto", DbType.Double, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_cod_mediopago", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_nroopeorig", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_fecpagoorig", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_usrcrea", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_feccrea", DbType.Date, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String,1000, ParameterDirection.Output)
                                                     };
                int i;
                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;

                arrParam[0].Value = rpt.CodTipoFuente;
                arrParam[1].Value = rpt.pNroOperacion;
                arrParam[2].Value = rpt.CodCli;
                arrParam[3].Value = rpt.CtaBan;
                arrParam[4].Value = rpt.NroDocumento;
                arrParam[5].Value = rpt.CodBan;
                arrParam[6].Value = rpt.pNroReferencia;
                arrParam[7].Value = rpt.Observaciones;
                arrParam[8].Value = rpt.FecPago;
                arrParam[9].Value = rpt.Monto;
                arrParam[10].Value = rpt.pMedioPago;
                arrParam[11].Value = rpt.pNroOperCobOrig;
                arrParam[12].Value = rpt.pFechaHoraOrig;
                arrParam[13].Value = rpt.Usuanu;
                arrParam[14].Value = rpt.fecConc;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_LDI_CLIENTES + ".SP_PAGOS_LDI";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_resultado = obRequest.Parameters[15];
                dynamic _p_msgerr = obRequest.Parameters[16];
                result.resultado = _p_resultado.Value;
                result.MsgError = _p_msgerr.Value;
            }

            catch (Exception ex)
            {
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }
            return result;
        }

        

        public String consultarSecuencial(String tipo)
        {
            String secuencial = null;
            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_tipo", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("v_secuencial", DbType.String, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = tipo;
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_LDI_CLIENTES + ".SP_OBTIENE_SQ";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_resultado = obRequest.Parameters[1];
                secuencial = _p_resultado.Value;

            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                secuencial = null;
            }
            return secuencial;
        }

        public int obtenerFlagOAC()
        { 
            int FlagOAC = 0;
            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("v_FLAGOAC", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_codError", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("v_desError", DbType.String, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_LDI_CLIENTES + ".SP_OBTENER_FLAG_OAC";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_Flag = obRequest.Parameters[0];
                dynamic _p_coderror = obRequest.Parameters[1];
                dynamic _p_deserror = obRequest.Parameters[2];
                FlagOAC = _p_Flag.Value;

            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                FlagOAC = 0;
            }
            return FlagOAC;
        }



        // GB - MARZO 2014 ****************************************
        public List<clbeInOut> ListarAtmActivos()
        {
            List<clbeInOut> listado = new List<clbeInOut>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                cldalcSIOPDatos objSIOPDatos = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = objSIOPDatos.CreaRequest();
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + "." + "SIOPSI_SELECT_ATM";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut ss = new clbeInOut();
                        ss.pIdATM  = Funciones.CheckStr(dr[0]);
                        ss.pDescripATM = Funciones.CheckStr(dr[1]);
                        listado.Add(ss);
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

        //--

        // @GV: 10/12/2014
        public List<clbeInOut> reporteSaldosAFavor(int tipoBusq, String fecIni, String fecFin, string entidad, 
            string idMoneda, string codOrigen,string idnPago, int estado, string estdoc)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("K_TIPO_BUSQUEDA", DbType.Int16,1, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_FEC_INI", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_FEC_FIN", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_ENTIDAD", DbType.String,4000, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_MONEDA", DbType.String,3, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_ORIGEN", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_IDN_PAGO_BASE", DbType.String,30, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_ESTADO", DbType.Int16,1, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_ESTDOC", DbType.String,250, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;

                arrParam[0].Value = tipoBusq;
                arrParam[1].Value = fecIni;
                arrParam[2].Value = fecFin;
                arrParam[3].Value = entidad;
                arrParam[4].Value = idMoneda;
                arrParam[5].Value = codOrigen;
                arrParam[6].Value = idnPago;
                arrParam[7].Value = estado;
                arrParam[8].Value = estdoc;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPORTES + ".SIOPSS_REP_SALDOS_FAVOR";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.RSFID = Funciones.CheckStr(dr["RSAL_ID"]);
                        item.RSFFecRegitro = Funciones.CheckStr(dr["RSAL_FEC_REGISTRO"]);
                        item.RSFFecPagoIni = Funciones.CheckStr(dr["RSAL_FEC_PAG_INI"]);
                        item.RSFFecPagoFin = Funciones.CheckStr(dr["RSAL_FEC_PAG_FIN"]);
                        item.RSFFecRegPagoIni = Funciones.CheckStr(dr["RSAL_FEC_REG_PAG_INI"]);
                        item.RSFFecRegPagoFin = Funciones.CheckStr(dr["RSAL_FEC_REG_PAG_FIN"]);
                        item.RSFUsuario= Funciones.CheckStr(dr["RSAL_USUARIO"]);
                        item.RSFEntidad= Funciones.CheckStr(dr["RSAL_ENTIDAD"]);
                        item.RSFMoneda = Funciones.CheckStr(dr["RSAL_MONEDA"]);
                        item.RSFOrigen = Funciones.CheckStr(dr["RSAL_ORIGEN"]);
                        item.RSFIdnPago = Funciones.CheckStr(dr["RSAL_IDN_PAGO"]);
                        item.RSFEstDocDesc = Funciones.CheckStr(dr["RSAL_EST_DOC"]);
                        item.RSFEstado = Funciones.CheckStr(dr["RSAL_ESTADO"]);                        
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        //@GV 10/12/2014
        public void InsertarSaldosAFavor(String fecPagIni, String fecPagFin, String fecRegPagIni,
            String fecRegPagFin, string usuario, string entidad, string idMoneda, string codOrigen,
            string idnPago, int estado,string estdoc, string entidadDesc, string idMonedaDesc, string codOrigenDesc,
            string estdocDesc, ref int idReg, ref int coderr, ref string deterr)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                     new DAABRequest.Parameter("K_FEC_PAG_INI", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_FEC_PAG_FIN", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_FEC_REG_PAG_INI", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_FEC_REG_PAG_FIN", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_USUARIO", DbType.String,20, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_ENTIDAD", DbType.String,4000, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_MONEDA", DbType.String,3, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_ORIGEN", DbType.String,150, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_IDN_PAGO_BASE", DbType.String,30, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_ESTADO", DbType.Int16,1, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_EST_DOC", DbType.String,30, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_DESC_ENTIDAD", DbType.String,4000, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_DESC_MONEDA", DbType.String,250, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_DESC_ORIGEN", DbType.String,250, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("K_DESC_EST_DOC", DbType.String,250, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("K_REG_ID", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)
                                                     };

                int i;
                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = fecPagIni;
                arrParam[1].Value = fecPagFin;
                arrParam[2].Value = fecRegPagIni;
                arrParam[3].Value = fecRegPagFin;
                arrParam[4].Value = usuario;
                arrParam[5].Value = entidad;
                arrParam[6].Value = idMoneda;
                arrParam[7].Value = codOrigen;
                arrParam[8].Value = idnPago;
                arrParam[9].Value = estado;
                arrParam[10].Value = estdoc;
                arrParam[11].Value = entidadDesc;
                arrParam[12].Value = idMonedaDesc;
                arrParam[13].Value = codOrigenDesc;
                arrParam[14].Value = estdocDesc;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPORTES + ".SIOPSI_REP_SALDOS_FAVOR";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_id = obRequest.Parameters[15];
                dynamic _p_resultado = obRequest.Parameters[16];
                dynamic _p_msgerr = obRequest.Parameters[17];
                idReg = _p_id.Value;
                coderr = _p_resultado.Value;
                deterr = _p_msgerr.Value;
            }
            catch (Exception ex)
            {
                coderr = 1;
                deterr = ex.Message.ToString();
            }
        }


        // @GV: 11/12/2014
        public List<clbeInOut> listarOrigenFacturador()
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                
                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.CSP_SIOP_REPORTES_PKG + ".SIOPSS_COMBO_ORIGEN_FACTURADOR";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.OrgFacID = Funciones.CheckStr(dr["ORIGEN_FAC_NOMBRE"]);
                        item.OrgFacNombre = Funciones.CheckStr(dr["ORIGEN_FAC_NOMBRE"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        //@GV 18/12/2014

        public List<clbeInOut> listarEstadoDocumento()
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("K_FILTROESTDOC", DbType.String,10, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = ConfigurationManager.AppSettings["FiltroESTDOC"]; 

                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.CSP_SIOP_REPORTES_PKG + ".SIOPSS_COMBO_ESTADO_DOCUMENTO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.EstDocID = Funciones.CheckStr(dr["ESTDOC_ID"]);
                        item.EstDocNombre = Funciones.CheckStr(dr["ESTDOC_NOMBRE"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        //@HH 26/01/2015

        public void EliminarSaldosAFavor(int idRegConsulta, String flagActivo,
            ref int coderr, ref string deterr)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                     new DAABRequest.Parameter("K_REG_ID", DbType.Int32, ParameterDirection.Input),                                                    
                                                     new DAABRequest.Parameter("K_FLAG_ACTIVO", DbType.String,1, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)
                                                     };

                int i;
                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = idRegConsulta;
                arrParam[1].Value = flagActivo;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPORTES + ".SIOPSD_REP_SALDOS_FAVOR";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[2];
                dynamic _p_msgerr = obRequest.Parameters[3];
                
                coderr = _p_resultado.Value;
                deterr = _p_msgerr.Value;
            }
            catch (Exception ex)
            {
                coderr = 1;
                deterr = ex.Message.ToString();
            }
        }

        // @GV: 15/12/2014
        public List<clbeInOut> ListaEntidades()
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;

                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.CSP_SIOP_REPORTES_PKG + ".SIOPSS_COMBO_ENTIDADES";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.EntidadId = Funciones.CheckStr(dr["CODIGO_ENTIDAD"]);
                        item.EntidadNombre = Funciones.CheckStr(dr["DESCRIPCION"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }


        // @GV: 15/12/2014
        public List<clbeInOut> ListaMoneda()
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                
                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.CSP_SIOP_REPORTES_PKG + ".SIOPSS_COMBO_MONEDAS";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.MonendaId = Funciones.CheckStr(dr["CODIGO"]);
                        item.MonendaNombre = Funciones.CheckStr(dr["NOMBRE"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }


        // @GV: 08/01/2015
        public List<clbeInOut> ListaEstados()
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                     new DAABRequest.Parameter("K_COD_PARAMETRO", DbType.String,50, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_COD_ERROR", DbType.Int16, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("K_DESC_ERROR", DbType.String,1000, ParameterDirection.Output)};

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;
                arrParam[0].Value = "ECRSF";

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_REPORTES + ".SIOPSS_CONSULTA_TBL_PARAM";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeInOut item = new clbeInOut();
                        item.Estado = Funciones.CheckInt(dr["VALOR"]);
                        item.EstadoDesc = Funciones.CheckStr(dr["DES_PARAMETRO_DET"]);
                        result.Add(item);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
 
    }
}
