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
    public class cldalcPagosDoblesMasivo
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcOperador));

        public List<clbePagosDobles> consultarPagosDobles(string FechaInicio,string FechaFinal,string Cod_App,string User_App )
        {
            List<clbePagosDobles> lstPagosDobles = new List<clbePagosDobles>();
            IDataReader dr = null;
            string codRespuesta = string.Empty;
            string msgRespuesta = string.Empty;
          
              
                
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("pc_query", DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("pv_fech_inicio" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pv_fech_fin" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pv_cod_app" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pv_usuario_app" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("xv_status", DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("xv_message", DbType.String,ParameterDirection.Output)
                                                   };
                
             
                
                arrParam[1].Value = FechaInicio;
                arrParam[2].Value = FechaFinal;
                arrParam[3].Value = Cod_App;
                arrParam[4].Value = User_App;

                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_OAC_PAG_DOBL + ".pr_ts_pago_doble_masivo";

                obRequest.Parameters.AddRange(arrParam);

                try
                {
             
                    dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                    codRespuesta = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[5]).Value);
                    msgRespuesta = Funciones.CheckStr(((IDataParameter)obRequest.Parameters[6]).Value);

                    log.Info(String.Format(String.Concat("[consultarPagosDobles] - cldalcPagosDoblesMasivo - codRespuesta: ", codRespuesta)));
                    log.Info(String.Format(String.Concat("[consultarPagosDobles] - cldalcPagosDoblesMasivo - msgRespuesta: ", msgRespuesta)));


                    while (dr.Read())
                    {
                        var pago = new clbePagosDobles
                        {
                            Cuenta = Funciones.CheckStr(dr["CUENTA"]),
                            FechaUltimoPago = Funciones.CheckStr(dr["FECHA"]).FormatDateToDDMMYYYY(),
                            ImporteSoles = Funciones.CheckStr(dr["SOLES"]),
                            ImporteDolares = Funciones.CheckStr(dr["DOLARES"]),
                        };
                        lstPagosDobles.Add(pago);
                    }
               
            }

            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[consultarPagosDobles] - cldalcPagosDoblesMasivo Error: ", ex.Message)));
                lstPagosDobles = null;
            }
            finally
            {
                if (dr != null && dr.IsClosed == false) dr.Close();
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

            return lstPagosDobles;
        }

    }
}
