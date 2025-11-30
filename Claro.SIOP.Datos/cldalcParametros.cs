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
    public class cldalcParametros
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcLogProceso));

        public List<clbeParametroDet> listaParametros(clbeParametro objParm, string pCadenaLog4Net)
        {
            List<clbeParametroDet> result = null;

            if (objParm == null) 
            {
                return result;
            }

            result = new List<clbeParametroDet>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_COD_PARAMETRO", DbType.Int32, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PO_CURSOR", DbType.Object , ParameterDirection.Output)
                                                    };

                arrParam[0].Value = objParm.COD_PARAMETRO;
               
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_PARAMETROS + ".SP_LISTA_PARAMETROS_DET";
                obRequest.Parameters.AddRange(arrParam);
                IDataReader dr;

                using (dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oCodParametro = dr.GetOrdinal("COD_PARAMETRO_DET");
                    int oDescParametro = dr.GetOrdinal("DES_PARAMETRO_DET");

                    int oColCount = dr.FieldCount;
                    object[] oValues = new object[oColCount];

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);
                        result.Add(new clbeParametroDet()
                        {
                            COD_PARAMETRO = oValues[oCodParametro].ToInteger(0),
                            DES_PARAMETRO_DET = oValues[oDescParametro].ToString()
                        });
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

        //INICIATIVA-556
        public List<clbeParametroDet> listaParametrosOCC(clbeParametro objParm, string pCadenaLog4Net)
        {
            List<clbeParametroDet> result = null;

            if (objParm == null)
            {
                return result;
            }

            result = new List<clbeParametroDet>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_VAL_PARAMETRO", DbType.String, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PO_CURSOR", DbType.Object , ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR", DbType.String , ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_DESERROR", DbType.String , ParameterDirection.Output)
                                                    };
                
                arrParam[0].Value = objParm.DES_PARAMETRO_DET;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.pkg_siop_faaa + ".sp_lista_parametros_det_val";
                obRequest.Parameters.AddRange(arrParam);
                IDataReader dr;

                using (dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oValor = dr.GetOrdinal("VALOR");
                    int oCodParametro = dr.GetOrdinal("COD_PARAMETRO_DET");
                    int oDescParametro = dr.GetOrdinal("DES_PARAMETRO_DET");

                    int oColCount = dr.FieldCount;
                    object[] oValues = new object[oColCount];

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);
                        result.Add(new clbeParametroDet()
                        {
                            VALOR = oValues[oValor].ToString(),
                            COD_PARAMETRO = oValues[oCodParametro].ToInteger(0),
                            DES_PARAMETRO_DET = oValues[oDescParametro].ToString()
                        });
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
