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
    public class cldalcLogProceso
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcLogProceso));

        public List<clbeLogProceso> consultaLogProceso(clbeLogProceso objLogP, ref int cantRegistros, string pCadenaLog4Net)
        {

            List<clbeLogProceso> result = null;

            if (objLogP == null)
                return result;

            cantRegistros = 0;
            result = new List<clbeLogProceso>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("PI_ID_PROCESO", DbType.Int32, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_DESC_PROCESO", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_EST_PROCESO", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_DESCRIP_LOG", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_TIPO_LOG", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FEC_REG_INI", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FEC_REG_FIN", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_ETAPA", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_SERVICIO", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FUENTE_ERROR", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PO_CURSOR", DbType.Object , ParameterDirection.Output)
                                                    };

                arrParam[0].Value = objLogP.ID_PROCESO;
                arrParam[1].Value = objLogP.DESC_PROC;
                arrParam[2].Value = objLogP.EST_PROC;
                arrParam[3].Value = objLogP.DESC_LOG;
                arrParam[4].Value = objLogP.TIPO_LOG;
                arrParam[5].Value = objLogP.FECHA_REG_INI;
                arrParam[6].Value = objLogP.FECHA_REG_FIN;
                arrParam[7].Value = objLogP.ETAPA;
                arrParam[8].Value = objLogP.SERVICIO;
                arrParam[9].Value = objLogP.FUENTE_ERROR;                


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_FASE2 + ".SP_CONSULTA_LOG_PROCESO";
                obRequest.Parameters.AddRange(arrParam);
                IDataReader dr;

                using (dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oID_PROCESO = dr.GetOrdinal("N_ID_PROCESO");
                    int oDESC_PROC = dr.GetOrdinal("V_DESC_PROC");
                    int oFEC_PROC = dr.GetOrdinal("V_FEC_PROC");
                    int oEST_PROC = dr.GetOrdinal("N_EST_PROC");
                    int oDESC_LOG = dr.GetOrdinal("V_DESC_LOG");
                    int oTIPO_LOG = dr.GetOrdinal("V_TIPO_LOG");
                    int oFECHA_REG = dr.GetOrdinal("D_FECHA_REG");
                    int oETAPA = dr.GetOrdinal("V_ETAPA");
                    int oSERVICIO = dr.GetOrdinal("V_SERVICIO");
                    int oFUENTE_ERROR = dr.GetOrdinal("V_FUENTE_ERROR");

                    int oColCount = dr.FieldCount;
                    object[] oValues = new object[oColCount];

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);
                        result.Add(new clbeLogProceso()
                        {
                            ID_PROCESO = oValues[oID_PROCESO].ToInteger(0),
                            DESC_PROC = oValues[oDESC_PROC].ToString(),
                            FEC_PROC = oValues[oFEC_PROC].ToString(),
                            EST_PROC = oValues[oEST_PROC].ToString(),
                            DESC_LOG = oValues[oDESC_LOG].ToString(),
                            TIPO_LOG = oValues[oTIPO_LOG].ToString(),
                            FECHA_REG = oValues[oFECHA_REG].ToString(),
                            ETAPA = oValues[oETAPA].ToString(),
                            SERVICIO = oValues[oSERVICIO].ToString(),
                            FUENTE_ERROR = oValues[oFUENTE_ERROR].ToString()
                        });
                        cantRegistros++;
                    }
                    dr.Close();
                }
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("[", pCadenaLog4Net, "] Error: ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
        
    }
}
