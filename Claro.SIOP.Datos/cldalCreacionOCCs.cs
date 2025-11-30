using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using System.Data;
using log4net;
using Claro.SIOP.Entidades.CreacionOCCs;
using Claro.SIOP.Common;
namespace Claro.SIOP.Datos
{
    public class cldalCreacionOCCs
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcOCC));
        public clbeCreacionOCCCab InsertaCabecera(ref clbeCreacionOCCCab rpt, ref string mensaje)
        {
            clbeCreacionOCCCab result = null;
            if (rpt == null)
                return null;

            result = new clbeCreacionOCCCab();

            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("k_occcn_tipo_proceso",DbType.Int32  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occcv_cod_occ",DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occcv_usuario",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occcn_count_registros",DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occcn_estado",DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occcv_nombre_archivo",DbType.String ,ParameterDirection.Input),                                                   
                                                    new DAABRequest.Parameter("K_COD_ERROR",DbType.Int16  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("K_MSG_ERROR",DbType.String  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("k_occcn_id",DbType.Int64  ,ParameterDirection.Output)
                                                    };


                arrParam[0].Value = rpt.tipoproceso;
                arrParam[1].Value = rpt.tipo_occ;
                arrParam[2].Value = rpt.usuario;
                arrParam[3].Value = rpt.nro_registros;
                arrParam[4].Value = rpt.estado;
                arrParam[5].Value = rpt.nombre_archivo;


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CREACION_OCC + ".sp_insertar_ctrl_creacion_cab";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[8];
                dynamic _mensaje = obRequest.Parameters[6];
                result.idproceso = Convert.ToInt32(_p_resultado.Value);
                rpt.idproceso = Convert.ToInt32(_p_resultado.Value);
                mensaje = Convert.ToString(_mensaje.Value);
            }
            catch (Exception ex)
            {
                mensaje = "-1";
                log.Error(ex.Message.ToString());
                result = null;
            }
            return result;
        }
        public clbeCreacionOCCDet InsertaDetalle(clbeCreacionOCCDet rpt, int idProceso, ref string mensaje)
        {
            clbeCreacionOCCDet result = null;
            if (rpt == null)
                return null;

            result = new clbeCreacionOCCDet();

            try
            {


                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("k_occcn_id",DbType.Int32  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdv_trama",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdv_cuenta",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdn_occ_bscs7",DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdn_occ_bscs9",DbType.Int32 ,ParameterDirection.Input),                                                    
                                                    new DAABRequest.Parameter("k_occdd_fecha_carga",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdn_periodo",DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdn_monto",DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdv_comentario",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdn_estado",DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdv_origen",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdv_usuario_registro",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("k_occdv_usuario_actualizacion",DbType.String ,ParameterDirection.Input),                                                    
                                                    new DAABRequest.Parameter("K_COD_ERROR",DbType.Int16  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("K_MSG_ERROR",DbType.String  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("k_occcn_id_det",DbType.Int64  ,ParameterDirection.Output)
                                                    };


                arrParam[0].Value = rpt.occcn_id;
                arrParam[1].Value = rpt.trama;
                arrParam[2].Value = rpt.cuenta;
                arrParam[3].Value = rpt.cod_bscs7;
                arrParam[4].Value = rpt.cod_bscs9;
                arrParam[5].Value = rpt.fecha_carga;
                arrParam[6].Value = rpt.periodo;
                arrParam[7].Value = rpt.monto;
                arrParam[8].Value = rpt.comentario;
                arrParam[9].Value = rpt.estado;
                arrParam[10].Value = "";
                arrParam[11].Value = rpt.usuario_registro;
                arrParam[12].Value = "";
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CREACION_OCC + ".sp_insertar_ctrl_creacion_det";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[15];
                result.id_detalle = Convert.ToInt32(_p_resultado.Value);
                dynamic _mensaje = obRequest.Parameters[13];
                mensaje = Convert.ToString(_mensaje.Value);
            }
            catch (Exception ex)
            {
                mensaje = "-1";
                log.Error(ex.Message.ToString());
                result = null;
            }
            return result;
        }
        public int InsertarOCC(ref clbeCreacionOCCDet rpt, ref string mensaje)
        {
            int result = 0;
            if (rpt == null)
                return 0;


            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_CodCli",DbType.Int32  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CodOCC",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecVig",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_NumCuo",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Monto",DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Coment",DbType.String ,ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_Result",DbType.Int32  ,ParameterDirection.Output)                                                    
                                                    };

                string montoDecimal = Convert.ToString(rpt.monto);
                //montoDecimal=montoDecimal.Replace(".", ",");
                arrParam[0].Value = Convert.ToInt32(rpt.custumerId);
                arrParam[1].Value = Convert.ToString(rpt.cod_bscs7);
                arrParam[2].Value =Convert.ToString(rpt.fecha_carga);
                arrParam[3].Value = Convert.ToString(rpt.periodo);
                arrParam[4].Value = montoDecimal;
                arrParam[5].Value = Convert.ToString(rpt.comentario);

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_OCC_MASIVOS + ".sp_insert_occ";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[6];
                //dynamic _mensaje = obRequest.Parameters[5];
                result = Convert.ToInt32(_p_resultado.Value);
                //rpt.idproceso = Convert.ToInt32(_p_resultado.Value);
                mensaje = Convert.ToString(result);
            }
            catch (Exception ex)
            {
                mensaje = "-1";
                log.Error(ex.Message.ToString());
                result = 0;
            }
            return result;
        }
        public List<clbeCreacionOCCDet> get_occs(int idproceso)
        {
            List<clbeCreacionOCCDet> List = new List<clbeCreacionOCCDet>();
            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("k_occcn_id",DbType.Int32  ,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("K_CURSOR", DbType.Object, ParameterDirection.Output),
                                                       new DAABRequest.Parameter("K_COD_ERROR",DbType.String  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("K_MSG_ERROR",DbType.String  ,ParameterDirection.Output)
                                                    
                                                    };
                arrParam[0].Value = idproceso;


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CREACION_OCC + ".sp_obtener_occs";

                obRequest.Parameters.AddRange(arrParam);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oocccn_id = dr.GetOrdinal("occcn_id");
                    int ooccdn_id = dr.GetOrdinal("occdn_id");
                    int ooccdv_trama = dr.GetOrdinal("occdv_trama");
                    int ooccdv_cuenta = dr.GetOrdinal("occdv_cuenta");
                    int ooccdn_occ_bscs7 = dr.GetOrdinal("occdn_occ_bscs7");
                    int ooccdn_occ_bscs9 = dr.GetOrdinal("occdn_occ_bscs9");
                    int ooccdd_fecha_carga = dr.GetOrdinal("occdd_fecha_carga");
                    int ooccdn_periodo = dr.GetOrdinal("occdn_periodo");
                    int ooccdn_monto = dr.GetOrdinal("occdn_monto");
                    int ooccdv_comentario = dr.GetOrdinal("occdv_comentario");
                    int ooccdn_estado = dr.GetOrdinal("occdn_estado");
                    int ooccdv_origen = dr.GetOrdinal("occdv_origen");
                    int ooccdv_usuario_registro = dr.GetOrdinal("occdv_usuario_registro");
                    int oocccv_cod_occ = dr.GetOrdinal("occcv_cod_occ");
                    int oocccv_estado_des = dr.GetOrdinal("ESTADO_DES");
                    int oocccv_observacion = dr.GetOrdinal("OCCDV_OBSERVACION");
                    int ooColCount = dr.FieldCount;

                    object[] oValues = new object[ooColCount];
                    

                    while (dr.Read())
                    {
                        clbeCreacionOCCDet oclbeOCC = new clbeCreacionOCCDet();
                        dr.GetValues(oValues);
                        oclbeOCC.occcn_id = Convert.ToInt32(oValues[oocccn_id].ToString());
                        oclbeOCC.id_detalle = Convert.ToInt32(oValues[ooccdn_id].ToString());
                        oclbeOCC.trama = oValues[ooccdv_trama].ToString();
                        oclbeOCC.cuenta = oValues[ooccdv_cuenta].ToString();
                        oclbeOCC.cod_bscs7 = Convert.ToInt32(oValues[ooccdn_occ_bscs7].ToString());
                        oclbeOCC.cod_bscs9 = Convert.ToInt32(oValues[ooccdn_occ_bscs9].ToString());
                        oclbeOCC.fecha_carga = oValues[ooccdd_fecha_carga].ToString();
                        oclbeOCC.periodo = Convert.ToInt32(oValues[ooccdn_periodo].ToString());
                        oclbeOCC.monto = Convert.ToDecimal(oValues[ooccdn_monto].ToString());
                        oclbeOCC.comentario = oValues[ooccdv_comentario].ToString();
                        oclbeOCC.estado = Convert.ToInt32(oValues[ooccdn_estado].ToString());
                        oclbeOCC.origen = oValues[ooccdv_origen].ToString();
                        oclbeOCC.usuario_registro = oValues[ooccdv_usuario_registro].ToString();
                        oclbeOCC.cod_occ = oValues[oocccv_cod_occ].ToString();
                        oclbeOCC.estadoDes = oValues[oocccv_estado_des].ToString();
                        oclbeOCC.observacion = oValues[oocccv_observacion].ToString();
                        List.Add(oclbeOCC);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {

                log.Error(ex.Message.ToString());
                List = null;
            }
            return List;
        }
        public int get_CodCli(string cuenta)
        {
            int result = 0;
            if (cuenta == null)
                return 0;
            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_cuenta",DbType.String  ,ParameterDirection.Input),                                                   
                                                     new DAABRequest.Parameter("p_codcli",DbType.Int32  ,ParameterDirection.Output)
                                                    
                                                    };


                arrParam[0].Value = cuenta;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_OCC_MASIVOS + ".sp_get_codcli";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[1];
                result = _p_resultado.Value;
            }
            catch (Exception ex)
            {

                log.Error(ex.Message.ToString());
                result = 0;
            }
            return result;
        }

        public int insert_rechazos(string occ, int iNumRej, string trama, string sDesRech)
        {
            int result = 0;
            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_CodProc",DbType.String  ,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("p_Correlativo",DbType.Int32  ,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("p_Registro",DbType.String  ,ParameterDirection.Input),
                                                     new DAABRequest.Parameter("p_MsgError",DbType.String  ,ParameterDirection.Input)
                                                    
                                                    };
                arrParam[0].Value = occ;
                arrParam[1].Value = iNumRej;
                arrParam[2].Value = trama;
                arrParam[3].Value = sDesRech;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_OCC_MASIVOS + ".sp_insert_rechazos";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);
                result = 1;
            }
            catch (Exception ex)
            {

                log.Error(ex.Message.ToString());
                result = 0;
            }
            return result;
        }

        public int delete_rechazos(string occ)
        {
            int result = 0;
            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_CodProc",DbType.String  ,ParameterDirection.Input)                                        
                                                    
                                                    };
                arrParam[0].Value = occ;


                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_OCC_MASIVOS + ".sp_delete_rechazos";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);
                result = 1;
            }
            catch (Exception ex)
            {

                log.Error(ex.Message.ToString());
                result = 0;
            }
            return result;
        }

        public int update_estado_occ(int id_detalle, int estado, string sDesRech, string usuario_registro, string origen)
        {
            int result = -1;
            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("K_OCCDN_ID",DbType.Int32  ,ParameterDirection.Input),                                        
                                                    new DAABRequest.Parameter("K_ESTADO",DbType.Int32  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("K_OBSERVACION",DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("K_USUARIO",DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("K_ORIGEN",DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("K_COD_ERROR",DbType.String  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("K_MSG_ERROR",DbType.String  ,ParameterDirection.Output)
                                                    };
                arrParam[0].Value = id_detalle;
                arrParam[1].Value = estado;
                arrParam[2].Value = sDesRech;
                arrParam[3].Value = usuario_registro;
                arrParam[4].Value = origen;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CREACION_OCC + ".sp_actualizar_estado_occs";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[5];
                result = Convert.ToInt32(_p_resultado.Value);
                
            }
            catch (Exception ex)
            {

                log.Error(ex.Message.ToString());
                result = -1;
            }
            return result;
        }

        public List<clbeCreacionOCCCab> ObtenerProcesosOCCs(int? idProceso, string tipoOcc, DateTime? fechaDesde, DateTime? fechaHasta, ref string codError, ref string mensaje)
        {
            List<clbeCreacionOCCCab> result = null;

            result = new List<clbeCreacionOCCCab>();

            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("K_OCCCN_ID",DbType.Int32  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("K_OCC",DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("K_FECHA_DESDE",DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("K_FECHA_HASTA",DbType.DateTime ,ParameterDirection.Input),                                                                                                   
                                                    new DAABRequest.Parameter("K_CURSOR",DbType.Object  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("K_COD_ERROR",DbType.String  ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("K_MSG_ERROR",DbType.String  ,ParameterDirection.Output)
                                                    };

                for (int i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;


                if (idProceso != null)
                {
                    arrParam[0].Value = idProceso;
                }


                if (tipoOcc != "0")
                {
                    arrParam[1].Value = tipoOcc;
                }

                if (fechaDesde != null)
                {
                    arrParam[2].Value = fechaDesde;
                }

                if (fechaHasta != null)
                {
                    arrParam[3].Value = fechaHasta;
                }

                      
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CREACION_OCC + ".SP_OBTENER_PROCESOS_OCCS";

                obRequest.Parameters.AddRange(arrParam);
                
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeCreacionOCCCab proceso = new clbeCreacionOCCCab
                        {
                            idproceso = Funciones.CheckInt(dr["PROCESO_ID"]),
                            tipo_occ = Funciones.CheckStr(dr["TIPO_OCC"]),
                            fechaProceso = Funciones.CheckDate(dr["FECHA"]),
                            nombre_archivo = Funciones.CheckStr(dr["ARCHIVO"]),
                            nro_registros = Funciones.CheckInt(dr["NUM_REGISTROS"]),
                            registrosOk = Funciones.CheckInt(dr["NUM_REGISTROS_OK"]),
                            registrosError = Funciones.CheckInt(dr["NUM_REGISTROS_ERROR"]),
                            estado = Funciones.CheckStr(dr["ESTADO"]),
                            usuario = Funciones.CheckStr(dr["USUARIO"])

                        };
                       
                        result.Add(proceso);
                    }

                    if (dr != null) dr.Close();
                }

                dynamic _p_cod_error = obRequest.Parameters[5];
                codError = Convert.ToString(_p_cod_error.Value);

                dynamic _mensaje = obRequest.Parameters[6];
                mensaje = Convert.ToString(_mensaje.Value);
            }
            catch (Exception ex)
            {
                codError = "-1";
                mensaje = ex.Message.ToString();
                log.Error(ex.Message.ToString());
                result = null;
            }
            return result;
        }
        
    
    }
}
