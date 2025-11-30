using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using System.Data.OracleClient;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcActualizacionFecha
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcActualizacionFecha));

        public void borrarTemporal(string pCadenaLog4Net)
        {
            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_FACTURA + ".SP_BORRAR_TMP_FACT_ACT_FECHAS";  
           
            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - borrarTemporal() Error: ", ex)));
                throw ex;
            }
            finally
            {
                obRequest.Factory.Dispose();
            }
        }

        public void borrarTemporalSGA(string pCadenaLog4Net, ref string mensaje, ref Int32 codigo)
        {
            cldalcSGADatos obj = new cldalcSGADatos(cldalcSGA.BD_SGA);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSGA.PQ_PE_SOPORTE_BIL + ".p_trunca_fec_cambio_fecha";

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - borrarTemporalSGA() Error: ", ex)));
                throw ex;
            }
            finally
            {
                obRequest.Factory.Dispose();
            }
        }

        public void ProcesoCargaTablaBSCS(ref  clbeActualizacionFecha item, string pCadenaLog4Net)
        {
            
            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_documento", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_fec_emi", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_cus_id", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_fec_amp", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_usuario", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_ip_equipo", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_ip_servidor", DbType.String, ParameterDirection.Input),
				};

            int i;

            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;
            
            i = 0; if (!item.Documento.Equals(string.Empty)) arrParam[i].Value = item.Documento;
            i++; if (!item.FechaEmision.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.FechaEmision);
            i++; if (!item.CustomerId.Equals(string.Empty)) arrParam[i].Value = Convert.ToInt64(item.CustomerId);
            i++; if (!item.FechaAmpliacion.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.FechaAmpliacion);
            i++; if (!item.Login.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.Login);
            i++; if (!item.IPEquipo.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.IPEquipo);
            i++; if (!item.IPServidor.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.IPServidor);
            
            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_FACTURA + ".SP_INS_FACT_ACT_FECHAS";  //cambiar por el nombre del prodedure
            obRequest.Parameters.AddRange(arrParam);

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaBSCS() Error: ", ex)));
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();
            }
        }

        public void ProcesoCargaTablaSGA(ref  clbeActualizacionFecha item, string pCadenaLog4Net)
        {

            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("as_numdoc", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("as_fecemi_ant", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("as_codcli", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("as_fecven_nue", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("as_usuario", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("as_ip_equipo", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("as_ip_servidor", DbType.String, ParameterDirection.Input),
				};

            int i;

            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            i = 0; if (!item.Documento.Equals(string.Empty)) arrParam[i].Value = item.Documento;
            i++; if (!item.FechaEmision.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.FechaEmision);
            i++; if (!item.CustomerId.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.CustomerId);
            i++; if (!item.FechaAmpliacion.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.FechaAmpliacion);
            i++; if (!item.Login.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.Login);
            i++; if (!item.IPEquipo.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.IPEquipo);
            i++; if (!item.IPServidor.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.IPServidor);

            cldalcSGADatos obj = new cldalcSGADatos(cldalcSGA.BD_SGA);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSGA.PQ_PE_SOPORTE_BIL + ".p_ins_fac_cambio_fecven";  //cambiar por el nombre del prodedure
            obRequest.Parameters.AddRange(arrParam);
            
            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaSGA() Error: ", ex)));
                throw ex;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();
            }


        }

        public List<clbeActualizacionFecha> ActualizarFechas(string pCadenaLog4Net)
        {

            List<clbeActualizacionFecha> LEntidad = new List<clbeActualizacionFecha>();

            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_cod_result" ,DbType.String ,ParameterDirection.Output),
                                                   new DAABRequest.Parameter("p_desc_result" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_cursor" ,DbType.Object,ParameterDirection.Output)};

            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS_FACTURA + ".SP_ACT_FECHA_VENC_FACT";
            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaBSCS() Error:")));


            try
            {
                //obRequest.Factory.ExecuteNonQuery(ref obRequest);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeActualizacionFecha item = new clbeActualizacionFecha();
                        item.Documento = Funciones.CheckStr(dr["COD_FACT"]);
                        item.FechaEmision = Funciones.CheckStr(dr["FEC_FAC_ORI"]);
                        item.CustomerId = Funciones.CheckStr(dr["CUSTOMER_ID"]);
                        item.FechaAmpliacion = Funciones.CheckStr(dr["FEC_FAC_DES"]);
                        item.ExistBSCS = Funciones.CheckStr(dr["EXIST_BSCS"]);
                        item.ExistGVNUE = Funciones.CheckStr(dr["EXIST_GVENUE"]);
                        item.FechaIns = Funciones.CheckDate(dr["FECHA_INS"]);
                        item.Estado_Desc = Funciones.CheckStr(dr["EST_DESC"]) + " / Error en BSCS";
                        LEntidad.Add(item);
                    }
                    
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaBSCS() Error:", ex)));
                throw ex;
                LEntidad = null;
            }

            return LEntidad;
        }

        public List<clbeActualizacionFecha> ActualizarFechasSGA(string pCadenaLog4Net)
        {

            List<clbeActualizacionFecha> LEntidad = new List<clbeActualizacionFecha>();

            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("on_resultado" ,DbType.String ,ParameterDirection.Output),
                                                   new DAABRequest.Parameter("os_mensaje" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("oc_error" ,DbType.Object,ParameterDirection.Output)};

            cldalcSGADatos obj = new cldalcSGADatos(cldalcSGA.BD_SGA);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSGA.PQ_PE_SOPORTE_BIL + ".p_procesa_Cambio_fecha";
            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaSGA() Error:")));
            
            try
            {
                //obRequest.Factory.ExecuteNonQuery(ref obRequest);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {

                        clbeActualizacionFecha item = new clbeActualizacionFecha();
                        item.Documento = Funciones.CheckStr(dr["COD_FACT"]);
                        item.FechaEmision = Funciones.CheckStr(dr["FEC_FAC_ORI"]);
                        item.CustomerId = Funciones.CheckStr(dr["CUSTOMER_ID"]);
                        item.FechaAmpliacion = Funciones.CheckStr(dr["FEC_FAC_DES"]);
                        item.Estado_Desc = Funciones.CheckStr(dr["EST_DESC"]);
                        LEntidad.Add(item);
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoCargaTablaSGA() Error:", ex)));
                throw ex;
                LEntidad = null;
            }

            return LEntidad;
        }



        /*JCORTEZ 25/02/2013 Se actualiza la fecha de vencimiento en OAC*/

       // public void ActualizarFechasOAC(ref  clbeActualizacionFecha item, string pCadenaLog4Net)
        public List<clbeActualizacionFecha> ActualizarFechasOAC(ref  clbeActualizacionFecha item, string pCadenaLog4Net)
        {

            List<clbeActualizacionFecha> LEntidad = new List<clbeActualizacionFecha>();

            
            //JVasquez
            DAABRequest.Parameter[] arrParam = {
                                                new DAABRequest.Parameter("pv_origen", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("pv_tipo_doc", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("pv_numero_documento", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("pd_due_date", DbType.Date, ParameterDirection.Input),
                                                new DAABRequest.Parameter("xv_status" ,DbType.String,10,ParameterDirection.Output),
                                                new DAABRequest.Parameter("xv_message" ,DbType.String,2000,ParameterDirection.Output),

                };

            int i;

            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            i = 0;
            if (!item.Origen_Doc.Equals(string.Empty)) arrParam[i].Value = item.Origen_Doc;
            i++; if (!item.Tipo_Doc.Equals(string.Empty)) arrParam[i].Value = item.Tipo_Doc;
            i++; if (!item.Documento.Equals(string.Empty)) arrParam[i].Value = item.Documento;
            /*i++; if (!item.FechaAmpliacion.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.FechaAmpliacion);*/
            i++; if (!item.FechaAmpliacion.Trim().Equals(string.Empty)) arrParam[i].Value = item.FechaAmpliacion.Substring(6, 2) + "/" + item.FechaAmpliacion.Substring(4, 2) + "/" + item.FechaAmpliacion.Substring(0, 4);
            i++; if (!item.Estatus.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.Estatus);
            i++; if (!item.Message.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.Message);

            /*cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);*/
            cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcOAC.TS_OAC_CL_DOCUMENTOS_PKG + ".pr_actualiza_duedate";  //cambiar por el nombre del prodedure
            obRequest.Parameters.AddRange(arrParam);

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ActualizarFechasOAC() Error: ", ex)));
                throw ex;
                LEntidad = null;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                //clbeActualizacionFecha items = new clbeActualizacionFecha();
                //items.Estatus = Funciones.CheckStr(parSalida1);
                item.Estado_Desc = parSalida2.Value + " / Error en OAC";

                if (parSalida1.Value.Equals("1")) /*codigo de error*/
                LEntidad.Add(item);

            }

            return LEntidad;

        }

        public string GetDateTimeAsOACformat(String FechaActu)
        {
            string sYYYYMMDD, sDay, sMonth, sYear, a;


            sYear = FechaActu.Substring(0, 4);
            sMonth = FechaActu.Substring(4, 2);
            sDay = FechaActu.Substring(6, 2);

            sYYYYMMDD = sDay +
                sMonth +
                sYear;

            return (sYYYYMMDD);
        }

        public void ConsultarEstadoRegistro(string pCadenaLog4Net, int idregistro, ref Int32 estado, ref Int32 codigo, ref string mensaje)
        {
            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_IDREGISTRO" ,DbType.Int32 ,ParameterDirection.Input),
                                               new DAABRequest.Parameter("P_ESTADO" ,DbType.Int32 ,ParameterDirection.Output),
											   new DAABRequest.Parameter("P_CODERROR" ,DbType.String,ParameterDirection.Output),
                                               new DAABRequest.Parameter("P_DESERROR" ,DbType.String,ParameterDirection.Output)};

            int i;

            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            i = 0; arrParam[i].Value = idregistro;
            
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONSULTAS + ".SP_CONSULTA_ESTADO_REGISTRO";

            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ConsultarEstadoRegistro() Error:")));

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ConsultarEstadoRegistro() Error: ", ex)));
            }
            finally
            {
                IDataParameter parCodError, parDesError, parEstado;
                parDesError = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parCodError = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                parEstado = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 3];

                estado = Funciones.CheckInt(parEstado.Value);
                codigo = Funciones.CheckInt(parCodError.Value);
                mensaje = Funciones.CheckStr(parDesError.Value);

                obRequest.Factory.Dispose();
            }
        }
       
        public void ActualizaEstadoRegistro(string pCadenaLog4Net, int idregistro, ref Int32 estado, ref Int32 codigo, ref string mensaje)
        {
            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_IDREGISTRO" ,DbType.Int32 ,ParameterDirection.Input),
                                               new DAABRequest.Parameter("P_ESTADO" ,DbType.Int32 ,ParameterDirection.Input),
											   new DAABRequest.Parameter("P_CODERROR" ,DbType.String,ParameterDirection.Output),
                                               new DAABRequest.Parameter("P_DESERROR" ,DbType.String,ParameterDirection.Output)};

            int i;

            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            i = 0; arrParam[i].Value = idregistro;
            i++; arrParam[i].Value = Convert.ToInt32(estado);

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_CONSULTAS + ".SP_MODIFICA_ESTADO_REGISTRO";

            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ActualizaEstadoRegistro() Error:")));

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ConsultarEstadoRegistro() Error: ", ex)));
            }
            finally
            {
                IDataParameter parCodError, parDesError;
                parDesError = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parCodError = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                                
                codigo = Funciones.CheckInt(parCodError.Value);
                mensaje = Funciones.CheckStr(parDesError.Value);

                obRequest.Factory.Dispose();
            }
        }
        
    }
}
