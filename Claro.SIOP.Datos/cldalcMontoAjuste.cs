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
    public class cldalcMontoAjuste
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcMontoAjuste));

        public List<clbeMontoAjuste> consultarMontoAjuste(ref clbeMontoAjuste rpt)
        {

            List<clbeMontoAjuste> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUSTOMER_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_CLI_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CURSOR" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value =Convert.ToInt32(rpt.AJUSC_CUENTA);
                //arrParam[1].Value = rpt.CLI_ID;

                //cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                //DAABRequest obRequest = obj.CreaRequest();
                //obRequest.CommandType = CommandType.StoredProcedure;
                //obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELECT_MONTO_AJUSTE";
                //obRequest.Parameters.AddRange(arrParam);
                

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = "tim.tim105_reclamos_vigentes";
                obRequest.Parameters.AddRange(arrParam);
                ////obRequest.Factory.ExecuteNonQuery(ref obRequest);
                ////dynamic _p_COD_ERROR = obRequest.Parameters[3];
                ////dynamic _p_MSG_ERROR = obRequest.Parameters[4];

                ////result.msgError = _p_MSG_ERROR.Value;
                ////result.respuesta = 0;


                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    //int _AJUSN_ID = dr.GetOrdinal("AJUSN_ID");
                    int _AJUSN_CUSTOMER_ID = dr.GetOrdinal("CUSTOMER_ID");
                    int _AJUSN_NUM_OHXACT = dr.GetOrdinal("OHXACT");
                    int _AJUSV_NUM_FACTURA = dr.GetOrdinal("FACTURA");
                    int _AJUSN_MON_FACTURA = dr.GetOrdinal("MONTO_FACTURADO");

                    int _AJUSN_SALDO_PEND = dr.GetOrdinal("SALDO");
                    int _AJUSN_MON_RECLAMO = dr.GetOrdinal("MONTO_RECLAMO");
                    int _AJUSN_MON_AJUSTE = dr.GetOrdinal("MONTO_AJUSTE");
                    //int _AJUSV_ESTADO = dr.GetOrdinal("AJUSV_ESTADO");

                    int _AJUSD_FEC_EMISION = dr.GetOrdinal("FECHA_EMISION");
                    int _AJUSD_FEC_VENCIM = dr.GetOrdinal("FECHA_VENCIMIENTO");
                    //int _AJUSD_FEC_AJUSTE = 0;

  
                    result = new List<clbeMontoAjuste>();
                    while (dr.Read())
                    {

                        clbeMontoAjuste entidad = new clbeMontoAjuste();

                        //if (!(dr.IsDBNull(_AJUSN_ID)))
                        //    entidad.AJUSN_ID_FINAN = dr.GetValue(_AJUSN_ID).ToInteger();

                        if (!(dr.IsDBNull(_AJUSN_CUSTOMER_ID)))
                            entidad.AJUSN_ID_FINAN = Convert.ToInt32(dr.GetValue(_AJUSN_CUSTOMER_ID).ToString());

                        if (!(dr.IsDBNull(_AJUSN_NUM_OHXACT)))
                            entidad.AJUSN_NUM_OHXACT = Convert.ToInt32(dr.GetValue(_AJUSN_NUM_OHXACT).ToString());

                        if (!(dr.IsDBNull(_AJUSV_NUM_FACTURA)))
                            entidad.AJUSV_NUM_FACTURA = dr.GetValue(_AJUSV_NUM_FACTURA).ToString();

                        if (!(dr.IsDBNull(_AJUSN_MON_FACTURA)))
                            entidad.AJUSN_MON_FACTURA = dr.GetValue(_AJUSN_MON_FACTURA).ToDecimal();

                        if (!(dr.IsDBNull(_AJUSN_SALDO_PEND)))
                            entidad.AJUSN_SALDO_PEND = dr.GetValue(_AJUSN_SALDO_PEND).ToDecimal();

                        if (!(dr.IsDBNull(_AJUSN_MON_RECLAMO)))
                            entidad.AJUSN_MON_RECLAMO = dr.GetValue(_AJUSN_MON_RECLAMO).ToDecimal();

                        if (!(dr.IsDBNull(_AJUSN_MON_AJUSTE)))
                            entidad.AJUSN_MON_AJUSTE = dr.GetValue(_AJUSN_MON_AJUSTE).ToInteger();

                        //if (!(dr.IsDBNull(_AJUSV_ESTADO)))
                        //    entidad.AJUSV_ESTADO = dr.GetValue(_AJUSV_ESTADO).ToString();


                        if (!(dr.IsDBNull(_AJUSD_FEC_EMISION)))
                            entidad.AJUSD_FEC_EMISION = Convert.ToDateTime(dr.GetValue(_AJUSD_FEC_EMISION).ToString());

                        if (!(dr.IsDBNull(_AJUSD_FEC_VENCIM)))
                            entidad.AJUSD_FEC_VENCIM = Convert.ToDateTime(dr.GetValue(_AJUSD_FEC_VENCIM).ToString());

                        //if (!(dr.IsDBNull(_AJUSD_FEC_AJUSTE)))
                        //    entidad.AJUSD_FEC_AJUSTE = dr.GetValue(_AJUSD_FEC_AJUSTE).ToString();

                        result.Add(entidad);
                    }

                    dr.Close();
                    rpt.respuesta = 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }
        
        public List<clbeMontoAjuste> BusquedaMontoAjuste(ref clbeMontoAjuste rpt)
        {

            List<clbeMontoAjuste> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_AJUSN_ID_FINAN" ,DbType.Int32 ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_CLI_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_RESULT" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.AJUSN_ID_FINAN;
                //arrParam[1].Value = rpt.CLI_ID;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                //obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELECT_MONTO_AJUSTE2";
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELECT_MONTO_AJUSTE";
                obRequest.Parameters.AddRange(arrParam);
                
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _AJUSN_ID = dr.GetOrdinal("AJUSN_ID");
                    int _AJUSN_ID_FINAN = dr.GetOrdinal("AJUSN_ID_FINAN");
                    int _AJUSN_NUM_OHXACT = dr.GetOrdinal("AJUSN_NUM_OHXACT");
                    int _AJUSV_NUM_FACTURA = dr.GetOrdinal("AJUSV_NUM_FACTURA");
                    int _AJUSN_MON_FACTURA = dr.GetOrdinal("AJUSN_MON_FACTURA");

                    int _AJUSN_SALDO_PEND = dr.GetOrdinal("AJUSN_SALDO_PEND");
                    int _AJUSN_MON_RECLAMO = dr.GetOrdinal("AJUSN_MON_RECLAMO");
                    int _AJUSN_MON_AJUSTE = dr.GetOrdinal("AJUSN_MON_AJUSTE");
                    int _AJUSV_ESTADO = dr.GetOrdinal("AJUSV_ESTADO");

                    int _AJUSD_FEC_EMISION = dr.GetOrdinal("AJUSD_FEC_EMISION");
                    int _AJUSD_FEC_VENCIM = dr.GetOrdinal("AJUSD_FEC_VENCIM");
                    int _AJUSD_FEC_AJUSTE = dr.GetOrdinal("AJUSD_FEC_AJUSTE");

  
                    result = new List<clbeMontoAjuste>();
                    while (dr.Read())
                    {

                        clbeMontoAjuste entidad = new clbeMontoAjuste();

                        if (!(dr.IsDBNull(_AJUSN_ID)))
                            entidad.AJUSN_ID_FINAN = dr.GetValue(_AJUSN_ID).ToInteger();

                        if (!(dr.IsDBNull(_AJUSN_ID_FINAN)))
                            entidad.AJUSN_ID_FINAN = Convert.ToInt32(dr.GetValue(_AJUSN_ID_FINAN).ToString());

                        if (!(dr.IsDBNull(_AJUSN_NUM_OHXACT)))
                            entidad.AJUSN_NUM_OHXACT = Convert.ToInt32(dr.GetValue(_AJUSN_NUM_OHXACT).ToString());

                        if (!(dr.IsDBNull(_AJUSV_NUM_FACTURA)))
                            entidad.AJUSV_NUM_FACTURA = dr.GetValue(_AJUSV_NUM_FACTURA).ToString();

                        if (!(dr.IsDBNull(_AJUSN_MON_FACTURA)))
                            entidad.AJUSN_MON_FACTURA = dr.GetValue(_AJUSN_MON_FACTURA).ToDecimal();

                        if (!(dr.IsDBNull(_AJUSN_SALDO_PEND)))
                            entidad.AJUSN_SALDO_PEND = dr.GetValue(_AJUSN_SALDO_PEND).ToDecimal();

                        if (!(dr.IsDBNull(_AJUSN_MON_RECLAMO)))
                            entidad.AJUSN_MON_RECLAMO = dr.GetValue(_AJUSN_MON_RECLAMO).ToDecimal();

                        if (!(dr.IsDBNull(_AJUSN_MON_AJUSTE)))
                            entidad.AJUSN_MON_AJUSTE = dr.GetValue(_AJUSN_MON_AJUSTE).ToDecimal();

                        if (!(dr.IsDBNull(_AJUSV_ESTADO)))
                            entidad.AJUSV_ESTADO = dr.GetValue(_AJUSV_ESTADO).ToString();


                        if (!(dr.IsDBNull(_AJUSD_FEC_EMISION)))
                            entidad.AJUSD_FEC_EMISION = Convert.ToDateTime(dr.GetValue(_AJUSD_FEC_EMISION).ToString());

                        if (!(dr.IsDBNull(_AJUSD_FEC_VENCIM)))
                            entidad.AJUSD_FEC_VENCIM = Convert.ToDateTime(dr.GetValue(_AJUSD_FEC_VENCIM).ToString());

                        if (!(dr.IsDBNull(_AJUSD_FEC_AJUSTE)))
                            entidad.AJUSD_FEC_AJUSTE = dr.GetValue(_AJUSD_FEC_AJUSTE).ToString();

                        result.Add(entidad);
                    }

                    dr.Close();
                    rpt.respuesta = 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }
        
        public clbeMontoAjuste RegistraMontoAjuste(clbeMontoAjuste rpt)
        {
            clbeMontoAjuste result = null;
            if (rpt == null)
                return result;
            result = new clbeMontoAjuste();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_AJUSN_ID_FINAN"       ,DbType.Int32    ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSN_NUM_OHXACT"     ,DbType.Int32    ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSD_FEC_EMISION"    ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSD_FEC_VENCIM"     ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSV_NUM_FACTURA"    ,DbType.String   ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSN_MON_FACTURA"    ,DbType.Decimal  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSN_SALDO_PEND"     ,DbType.Decimal  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSN_MON_RECLAMO"    ,DbType.Decimal  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSN_MON_AJUSTE"     ,DbType.Decimal  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSV_ESTADO"         ,DbType.String   ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_P_RESULT" ,DbType.String ,ParameterDirection.Output),
                                                    //new DAABRequest.Parameter("P_MSGERR" ,DbType.String ,ParameterDirection.Output),
                                                    };

                arrParam[0].Value = rpt.AJUSN_ID_FINAN;
                arrParam[1].Value = rpt.AJUSN_NUM_OHXACT;
                arrParam[2].Value = rpt.AJUSD_FEC_EMISION;
                arrParam[3].Value = rpt.AJUSD_FEC_VENCIM;
                arrParam[4].Value = rpt.AJUSV_NUM_FACTURA;
                arrParam[5].Value = rpt.AJUSN_MON_FACTURA;
                arrParam[6].Value = rpt.AJUSN_SALDO_PEND;
                arrParam[7].Value = rpt.AJUSN_MON_RECLAMO;
                arrParam[8].Value = rpt.AJUSN_MON_AJUSTE;
                arrParam[9].Value = rpt.AJUSV_ESTADO;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_INSERTA_MONTO_AJUSTE";
                
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);


                //dynamic _p_Resultado = obRequest.Parameters[2];
                //result.FIN_ID = _p_Fin_id.Value; //odigo de nuevo financiamiento
                result.respuesta = 0; //Grabo correctamente=0

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeMontoAjuste();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeMontoAjuste ModificaMontoAjuste(clbeMontoAjuste rpt)
        {
            clbeMontoAjuste result = null;
            if (rpt == null)
                return result;
            result = new clbeMontoAjuste();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_AJUSN_ID_FINAN"       ,DbType.Int32    ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSN_NUM_OHXACT"     ,DbType.Int32    ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_AJUSD_FEC_EMISION"    ,DbType.DateTime ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_AJUSD_FEC_VENCIM"     ,DbType.DateTime ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_AJUSV_NUM_FACTURA"    ,DbType.String   ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_AJUSN_MON_FACTURA"    ,DbType.Decimal  ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_AJUSN_SALDO_PEND"     ,DbType.Decimal  ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_AJUSN_MON_RECLAMO"    ,DbType.Decimal  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSN_MON_AJUSTE"     ,DbType.Decimal  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_AJUSV_ESTADO"         ,DbType.String   ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_P_RESULT" ,DbType.String ,ParameterDirection.Output),
                                                    //new DAABRequest.Parameter("P_MSGERR" ,DbType.String ,ParameterDirection.Output),
                                                    };

                arrParam[0].Value = rpt.AJUSN_ID_FINAN;
                arrParam[1].Value = rpt.AJUSN_NUM_OHXACT;
                arrParam[2].Value = rpt.AJUSN_MON_AJUSTE;
                arrParam[3].Value = rpt.AJUSV_ESTADO;

                //arrParam[2].Value = rpt.AJUSD_FEC_EMISION;
                //arrParam[3].Value = rpt.AJUSD_FEC_VENCIM;
                //arrParam[4].Value = rpt.AJUSV_NUM_FACTURA;
                //arrParam[5].Value = rpt.AJUSN_MON_FACTURA;
                //arrParam[6].Value = rpt.AJUSN_SALDO_PEND;
                //arrParam[7].Value = rpt.AJUSN_MON_RECLAMO;
                

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_MONTO_AJUSTE"; 

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);


                //dynamic _p_Resultado = obRequest.Parameters[2];
                //result.FIN_ID = _p_Fin_id.Value; //odigo de nuevo financiamiento
                result.respuesta = 0; //Grabo correctamente=0

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeMontoAjuste();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

    }
}
