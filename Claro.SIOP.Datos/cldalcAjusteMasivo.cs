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
using Claro.SIOP.Configuracion;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcAjusteMasivo
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcAjusteMasivo));


        public clbeAjusteMasivo ingresarAjusteMasivoxCuota(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                                new DAABRequest.Parameter("P_CADENA" ,DbType.String , 5000, ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_RESULTADO" ,DbType.Int32,ParameterDirection.Output),
                                                                new DAABRequest.Parameter("P_MSGERR" ,DbType.String, 5000, ParameterDirection.Output)
                                                               };

                int i;

                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;

                arrParam[0].Value = rpt.Cadena;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SAP + ".SP_CUOTA_REGWEB";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[1];
                dynamic _p_msgerr = obRequest.Parameters[2];

                result.respuesta = _p_resultado.Value;
                result.MsgError = _p_msgerr.Value;
            }

            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.MsgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeAjusteMasivo ingresarAjusteMasivoxNotaCredito(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                                new DAABRequest.Parameter("P_CADENA" ,DbType.String ,5000 ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_RESULTADO" ,DbType.Int32,ParameterDirection.Output),
                                                                new DAABRequest.Parameter("P_MSGERR" ,DbType.String, 5000, ParameterDirection.Output)
                                                               };

                int i;

                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;

                arrParam[0].Value = rpt.Cadena;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SAP + ".SP_NC_REGWEB";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[1];
                dynamic _p_msgerr = obRequest.Parameters[2];

                result.respuesta = _p_resultado.Value;
                result.MsgError = _p_msgerr.Value;
            }

            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.MsgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeAjusteMasivo ingresarAjusteMasivoxAnulacionCuota(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                                new DAABRequest.Parameter("P_CADENA" ,DbType.String ,5000,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_USUARIO" ,DbType.String ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_RESULTADO" ,DbType.Int32,ParameterDirection.Output),
                                                                new DAABRequest.Parameter("P_MSGERR" ,DbType.String, 5000, ParameterDirection.Output)
                                                               };

                int i;

                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;

                arrParam[0].Value = rpt.Cadena;
                arrParam[1].Value = rpt.Usuario;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SAP + ".SP_ANULACION_CUOTA_NC_SAP";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[2];
                dynamic _p_msgerr = obRequest.Parameters[3];

                result.respuesta = _p_resultado.Value;
                result.MsgError = _p_msgerr.Value;
            }

            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.MsgError = ex.Message.ToString();
            }

            return result;
        }
        
        public clbeAjusteMasivo delete_rechazos(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_CodProc" ,DbType.String ,ParameterDirection.Input)
                                                    };

                int i;

                for (i = 0; i < arrParam.Length; i++)
                    arrParam[i].Value = DBNull.Value;

                //arrParam[0].Value = "111127|197925338|PEN|110|01/12/2011|20504142486|2900000008|352288007709640|PSN3200012|01-006-0016906|VENTA||||||||"; //rpt.CadenaCuota;
                arrParam[0].Value = rpt.CodProd;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_AJUSTE + ".sp_delete_rechazos";
                obRequest.Parameters.AddRange(arrParam);

               
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

            }

            catch (Exception EX)
            {
                //log.Info(String.Format(String.Concat("[Cadena: ", rpt.Cadena, " Usuario: ", rpt.Usuario, "] - AjusteMasivoAnulacionCuota Error: ", EX)));
                 result = null;                
            }
            return result;
        }

        public clbeAjusteMasivo get_codcli(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_cuenta" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_codcli" ,DbType.Int32  ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.sCuenta;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_AJUSTE + ".sp_get_codcli";
                obRequest.Parameters.AddRange(arrParam);
                
                obRequest.Factory.ExecuteReader(ref obRequest);
                dynamic _V_CODCLI = obRequest.Parameters[1];
                result.CodCli = _V_CODCLI.Value;
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Existe linea Error: ", ex)));
                result = null;
            }
            return result;
        }

        public clbeAjusteMasivo get_numdoc(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_codcli" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_nroref" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_numdoc" ,DbType.Int32 ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.CodCli;
                arrParam[1].Value = rpt.NroRef;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_AJUSTE + ".sp_get_numdoc";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteReader(ref obRequest);
                dynamic _V_NUMDOC = obRequest.Parameters[2];
                result.NumDoc = _V_NUMDOC.Value;
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Existe linea Error: ", ex)));
                result = null;
            }
            return result;
        }

        public clbeAjusteMasivo insert_ajuste(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_CodCli" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecRegis" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_NroRefer" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecRefer" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Comentar" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CtaCtble" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CodDoc" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Cantidad" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Result" ,DbType.Int32 ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.CodCli;
                arrParam[1].Value = rpt.FecRegis;
                arrParam[2].Value = rpt.NroRef;
                arrParam[3].Value = rpt.FecRefer;
                arrParam[4].Value = rpt.Comentar;
                arrParam[5].Value = rpt.CtaCtble;
                arrParam[6].Value = rpt.NumDoc;
                arrParam[7].Value = rpt.Cantidad;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_AJUSTE + ".sp_insert_ajuste";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteReader(ref obRequest);
                dynamic _RESULT = obRequest.Parameters[8];
                result.respuesta = _RESULT.Value;
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Existe linea Error: ", ex)));
                result = null;
            }
            return result;
        }

        public clbeAjusteMasivo insert_ajuste_msg(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_CodCli" ,DbType.Int32 ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("p_FecRegis" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecRegis2" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_NroRefer" ,DbType.String ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("p_FecRefer" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecRefer2" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Comentar" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CtaCtble" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CodDoc" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Cantidad" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Result" ,DbType.Int32 ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.CodCli;
                //arrParam[1].Value = rpt.FecRegis;
                arrParam[1].Value = rpt.FecRegis2;
                arrParam[2].Value = rpt.NroRef;
                //arrParam[3].Value = rpt.FecRefer;
                arrParam[3].Value = rpt.FecRefer2;
                arrParam[4].Value = rpt.Comentar;
                arrParam[5].Value = rpt.CtaCtble;
                arrParam[6].Value = rpt.NumDoc;
                arrParam[7].Value = rpt.Cantidad;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                //obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_ERRORES + ".sp_insert_ajuste";
                obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_ERRORES + ".PAGO_X_AJUSTE";

                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteReader(ref obRequest);
                dynamic _RESULT = obRequest.Parameters[8];
                result.respuesta = _RESULT.Value;
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Existe linea Error: ", ex)));
                result = null;
            }
            return result;
        }

        public clbeAjusteMasivo insert_ajuste_msg_fin(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_CodCli" ,DbType.Int32 ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("p_FecRegis" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecRegis2" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_NroRefer" ,DbType.String ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("p_FecRefer" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecRefer2" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Comentar" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CtaCtble" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CodDoc" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Cantidad" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Result" ,DbType.Int32 ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.CodCli;
                //arrParam[1].Value = rpt.FecRegis;
                arrParam[1].Value = rpt.FecRegis2;
                arrParam[2].Value = rpt.NroRef;
                //arrParam[3].Value = rpt.FecRefer;
                arrParam[3].Value = rpt.FecRefer2;
                arrParam[4].Value = rpt.Comentar;
                arrParam[5].Value = rpt.CtaCtble;
                arrParam[6].Value = rpt.NumDoc;
                arrParam[7].Value = rpt.Cantidad;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_ERRORES + ".sp_insert_ajuste";
                //obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_ERRORES + ".PAGO_X_AJUSTE";

                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteReader(ref obRequest);
                dynamic _RESULT = obRequest.Parameters[8];
                result.respuesta = _RESULT.Value;
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Existe linea Error: ", ex)));
                result = null;
            }
            return result;
        }

        public clbeAjusteMasivo insert_rechazos(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_CodProc" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Correlativo" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Registro" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_MsgError" ,DbType.String ,ParameterDirection.Input),
                                                    };
                arrParam[0].Value = rpt.CodProd;
                arrParam[1].Value = rpt.Correlativo;
                arrParam[2].Value = rpt.RegistroRech;
                arrParam[3].Value = rpt.msgRechazo;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_AJUSTE_MASIVO_AJUSTE + ".sp_insert_rechazos";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteReader(ref obRequest);
            }
            catch (Exception ex)
            {
                //log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Existe linea Error: ", ex)));
                result = null;
            }
            return result;
        }

    }
}
