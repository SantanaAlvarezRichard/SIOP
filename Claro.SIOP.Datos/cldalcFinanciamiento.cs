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
    public class cldalcFinanciamiento
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcFinanciamiento));

        public clbeFinanciamiento registrarNuevoFinanciamiento(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;
                result = new clbeFinanciamiento();
            try
            {
        DAABRequest.Parameter[] arrParam = {        new DAABRequest.Parameter("P_CLI_ID"      ,DbType.Int32   ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_CUE"     ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_NOM"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_TIP_SER"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CIC_INI"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_CUE_INI" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_MON_FIN_INI" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_COS_FIN_INI" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_PRO_INI" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_DES_INI" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_VAL_CUO_INI" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CIC_ACT"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_CUE_ACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_MON_FIN_ACT" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_COS_FIN_ACT" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_PRO_ACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_DES_ACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_VAL_CUO_ACT" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_CAN_ACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_DOC_REF_ACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_NUM_CLARIFY" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_TIP_DES"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_OBS"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ETA"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_ETA"       ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_PRE"       ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ETA_EST_PRE"   ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_BLO"        ,DbType.Int16,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_AJUS"        ,DbType.Int16,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FEC_ENV_CUO_ACT"        ,DbType.DateTime,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_NRO_LINEA"        ,DbType.Int16 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FIN_ID"           ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_FECHA_BLOQUEO"    ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_FECHA_AJUSTE"     ,DbType.String ,ParameterDirection.Output),
                                                    
                                                    };
        arrParam[0].Value = rpt.CLI_ID;
        arrParam[1].Value = rpt.CLI_CUE;
        arrParam[2].Value = rpt.CLI_NOM;
        arrParam[3].Value = rpt.TIP_SER;
        arrParam[4].Value = rpt.CIC_INI;
        arrParam[5].Value = rpt.EST_CUE_INI;
        arrParam[6].Value = rpt.MON_FIN_INI;
        arrParam[7].Value = rpt.COS_FIN_INI;
        arrParam[8].Value = rpt.CUO_PRO_INI;
        arrParam[9].Value = rpt.CUO_DES_INI;
        arrParam[10].Value = rpt.VAL_CUO_INI;
        arrParam[11].Value = rpt.CIC_ACT;
        arrParam[12].Value = rpt.EST_CUE_ACT;
        arrParam[13].Value = rpt.MON_FIN_ACT;
        arrParam[14].Value = rpt.COS_FIN_ACT;
        arrParam[15].Value = rpt.CUO_PRO_ACT;
        arrParam[16].Value = rpt.CUO_DES_ACT;
        arrParam[17].Value = rpt.VAL_CUO_ACT;
        arrParam[18].Value = rpt.CUO_CAN_ACT;
        arrParam[19].Value = rpt.DOC_REF_ACT;
        arrParam[20].Value = rpt.NUM_CLARIFY;
        arrParam[21].Value = rpt.TIP_DES;
        arrParam[22].Value = rpt.OBS;
        arrParam[23].Value = rpt.ETA;
        arrParam[24].Value = rpt.EST_ETA;
        arrParam[25].Value = rpt.EST_PRE;
        arrParam[26].Value = rpt.ETA_EST_PRE;
        arrParam[27].Value = rpt.EST;
        arrParam[28].Value = rpt.Estado_Blo;
        arrParam[29].Value = rpt.Estado_Aju;
        arrParam[30].Value = rpt.FEC_ENV_CUO_ACT;
      //  arrParam[31].Value = rpt.NroLineaDesactiva;
        
        cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
        DAABRequest obRequest = obj.CreaRequest();
        obRequest.CommandType = CommandType.StoredProcedure;
        obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_INSERTA_FINANCIAMIENTO ";

        obRequest.Parameters.AddRange(arrParam);
        obRequest.Factory.ExecuteNonQuery(ref obRequest);

         dynamic _p_Fin_id = obRequest.Parameters[31];
         result.FIN_ID = _p_Fin_id.Value; //odigo de nuevo financiamiento

         dynamic _p_Fecha_Bloqueo = obRequest.Parameters[32];
         result.Resul_Fecha_blo = _p_Fecha_Bloqueo.Value; //resultado fecha de bloqueo

         dynamic _p_Fecha_Ajuste  = obRequest.Parameters[33];
         result.Resul_Fecha_Aju = _p_Fecha_Ajuste.Value; //resultado fecha de ajuste

         result.respuesta = 0; //Grabo correctamente=0

       }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento actualizaFinanciamiento(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;
            result = new clbeFinanciamiento();
            try

            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_FIN_ID"      ,DbType.Int32   ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_CUE"     ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_NOM"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_CUE_ACT" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CIC_ACT"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_MON_FIN_ACT" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_COS_FIN_ACT" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_PRO_ACT" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_DES_ACT" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_VAL_CUO_ACT" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUO_CAN_ACT" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_DOC_REF_ACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_NUM_CLARIFY" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_TIP_DES"     ,DbType.String ,ParameterDirection.Input),

                                                    //new DAABRequest.Parameter("P_FEC_ENV_AJU"       ,DbType.DateTime ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_FEC_BLO"           ,DbType.String ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_FEC_ULT_MOD"       ,DbType.DateTime ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_FEC_ULT_MOD_PRO"   ,DbType.DateTime ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_FEC_DES"           ,DbType.DateTime ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_FEC_CIE"           ,DbType.DateTime ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("P_OBS"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ETA"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_ETA"       ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_PRE"       ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ETA_EST_PRE"   ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FEC_ENV_CUO_ACT"   ,DbType.DateTime,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("P_EST_BLO"        ,DbType.Int16,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_AJUS"        ,DbType.Int16,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("P_FECHA_BLOQUEO"        ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_FECHA_AJUSTE"        ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_result" ,DbType.Int32 ,ParameterDirection.Output)
                                                                 
                                                     //new DAABRequest.Parameter("P_MSGERR" ,DbType.String ,ParameterDirection.Output),
                                                    };

                arrParam[0].Value = rpt.FIN_ID;
                arrParam[1].Value = rpt.CLI_CUE;
                arrParam[2].Value = rpt.CLI_NOM;
                arrParam[3].Value = rpt.EST_CUE_ACT;
                arrParam[4].Value = rpt.CIC_ACT;
                
                arrParam[5].Value = rpt.MON_FIN_ACT;
                arrParam[6].Value = rpt.COS_FIN_ACT;
                arrParam[7].Value = rpt.CUO_PRO_ACT;
                arrParam[8].Value = rpt.CUO_DES_ACT;
                arrParam[9].Value = rpt.VAL_CUO_ACT;
                arrParam[10].Value = rpt.CUO_CAN_ACT;
                arrParam[11].Value = rpt.DOC_REF_ACT;
                arrParam[12].Value = rpt.NUM_CLARIFY;
                arrParam[13].Value = rpt.TIP_DES;

                //arrParam[14].Value = rpt.FEC_ENV_AJU;
                //arrParam[15].Value = rpt.FEC_BLO;
                //arrParam[16].Value = rpt.FEC_ENV_CUO_REA;
                //arrParam[17].Value = rpt.EST_ENV_CUO;
                //arrParam[19].Value = rpt.FEC_ULT_MOD;
                //arrParam[20].Value = rpt.FEC_ULT_MOD_PRO;
                //arrParam[21].Value = rpt.FEC_DES;
                //arrParam[22].Value = rpt.FEC_CIE;

                arrParam[14].Value = rpt.OBS;
                arrParam[15].Value = rpt.ETA;
                arrParam[16].Value = rpt.EST_ETA;
                arrParam[17].Value = rpt.EST_PRE;
                arrParam[18].Value = rpt.ETA_EST_PRE;
                arrParam[19].Value = rpt.EST;
                arrParam[20].Value = rpt.FEC_ENV_CUO_ACT;
                //FEC_ENV_CUO_REA
                //arrParam[21].Value = rpt.FEC_ENV_CUO_ACT;
                //arrParam[22].Value = rpt.EST_ENV_CUO;

                arrParam[21].Value = rpt.Estado_Blo;
                arrParam[22].Value = rpt.Estado_Aju;


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_FINAN";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);


                dynamic _p_Fecha_Bloqueo = obRequest.Parameters[23];
                result.Resul_Fecha_blo = _p_Fecha_Bloqueo.Value; //resultado fecha de bloqueo

                dynamic _p_Fecha_Ajuste = obRequest.Parameters[24];
                result.Resul_Fecha_Aju = _p_Fecha_Ajuste.Value; //resultado fecha de ajuste

                dynamic _p_resultado = obRequest.Parameters[25];
                result.respuesta = _p_resultado.Value;
                
                //if (result.respuesta != 0)
                //    {
                //    //throw new System.Exception(_p_msg.Value);
                //    //throw new System.Exception(_p_msg.Value);
                //    result.respuesta = 1;
                //    }
                
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento ActualizaEstadoFinanciamiento(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;
            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_FIN_ID"      ,DbType.Int32   ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_CUE"     ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ETA"         ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_ETA"     ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_BLO"     ,DbType.Int16,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_AJUS"    ,DbType.Int16,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FECHA_BLOQUEO"        ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_FECHA_AJUSTE"        ,DbType.String,ParameterDirection.Output),
                                                    //new DAABRequest.Parameter("P_result" ,DbType.Int32 ,ParameterDirection.Output),
                                                    };
                arrParam[0].Value = rpt.FIN_ID;
                arrParam[1].Value = rpt.CLI_CUE;
                arrParam[2].Value = rpt.ETA;
                arrParam[3].Value = rpt.EST_ETA;
                arrParam[4].Value = rpt.Estado_Blo;
                arrParam[5].Value = rpt.Estado_Aju;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_ESTADO_FINAN";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);


                dynamic _p_Fecha_Bloqueo = obRequest.Parameters[6];
                result.Resul_Fecha_blo = _p_Fecha_Bloqueo.Value; //resultado fecha de bloqueo

                dynamic _p_Fecha_Ajuste = obRequest.Parameters[7];
                result.Resul_Fecha_Aju = _p_Fecha_Ajuste.Value; //resultado fecha de ajuste

                //dynamic _p_resultado = obRequest.Parameters[8];
                //result.respuesta = _p_resultado.Value;
                result.respuesta = 0;

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento actualizaEnvioCuotas(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;
            result = new clbeFinanciamiento();
            try

            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_FIN_ID"            ,DbType.Int32  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_CUE"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_ENV_CUO"       ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ETA"               ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_ETA"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_TIP_PRO"          ,DbType.Int16  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FEC_ENV_CUO_ACT"   ,DbType.Date  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_result"            ,DbType.String  ,ParameterDirection.Output),
                                                    };


                arrParam[0].Value = rpt.FIN_ID;
                arrParam[1].Value = rpt.CLI_CUE;
                arrParam[2].Value = rpt.EST_ENV_CUO;

                arrParam[3].Value = rpt.ETA;
                arrParam[4].Value = rpt.EST_ETA;
                arrParam[5].Value = rpt.TIP_PRO;
                arrParam[6].Value = rpt.FEC_ENV_CUO_ACT;


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_ESTADO";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[7];
                result.respuesta = Convert.ToInt32(_p_resultado.Value);
                
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeFinanciamiento> consultarDatosFinanciamientoActivo(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CLI_CUE" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.CLI_CUE;
                arrParam[1].Value = rpt.CLI_ID;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_ACTIVO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _SIOPTN_FIN_ID      = dr.GetOrdinal("SIOPTN_FIN_ID");
                    int _SIOPTV_CLI_CUE     = dr.GetOrdinal("SIOPTV_CLI_CUE");
                    int _SIOPTV_CIC_ACT = dr.GetOrdinal("SIOPTV_CIC_ACT");
                    int _SIOPTN_EST_CUE_ACT = dr.GetOrdinal("SIOPTN_EST_CUE_ACT");
                    int _SIOPTN_MON_FIN_ACT = dr.GetOrdinal("SIOPTN_MON_FIN_ACT");
                    int _SIOPTN_COS_FIN_ACT = dr.GetOrdinal("SIOPTN_COS_FIN_ACT");
                    int _SIOPTN_CUO_PRO_ACT = dr.GetOrdinal("SIOPTN_CUO_PRO_ACT");
                    int _SIOPTN_CUO_DES_ACT = dr.GetOrdinal("SIOPTN_CUO_DES_ACT");
                    int _SIOPTN_VAL_CUO_ACT = dr.GetOrdinal("SIOPTN_VAL_CUO_ACT");
                    int _SIOPTN_CUO_CAN_ACT = dr.GetOrdinal("SIOPTN_CUO_CAN_ACT"); //Cuotas canceladas actualizadas

                    int _SIOPTV_DOC_REF_ACT = dr.GetOrdinal("SIOPTV_DOC_REF_ACT");
                    int _SIOPTV_NUM_CLARIFY = dr.GetOrdinal("SIOPTV_NUM_CLARIFY");
                    int _SIOPTV_TIP_DES     = dr.GetOrdinal("SIOPTV_TIP_DES");
                    int _SIOPTD_FEC_REG     = dr.GetOrdinal("SIOPTD_FEC_REG");

                    int _SIOPTD_FEC_ENV_AJU = dr.GetOrdinal("SIOPTD_FEC_ENV_AJU");
                    int _SIOPTV_FEC_BLO     = dr.GetOrdinal("SIOPTV_FEC_BLO");

                    int _SIOPTV_EST_BLO=dr.GetOrdinal("SIOPTV_EST_BLO");
                    int _SIOPTV_EST_AJU =dr.GetOrdinal("SIOPTV_EST_AJU");
                        

                    //int _SIOPTD_FEC_ENV_CUO_REA = dr.GetOrdinal("SIOPTD_FEC_ENV_CUO_REA");
                    int _SIOPTV_EST_ENV_CUO     = dr.GetOrdinal("SIOPTV_EST_ENV_CUO");
                    int _SIOPTV_FEC_ENV_CUO_ACT = dr.GetOrdinal("SIOPTV_FEC_ENV_CUO_ACT"); 
                    //int _SIOPTD_FEC_ULT_MOD     = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD");
                    //int _SIOPTD_FEC_ULT_MOD_PRO = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD_PRO");
                    //int _SIOPTD_FEC_DES         = dr.GetOrdinal("SIOPTD_FEC_DES");
                    //int _SIOPTD_FEC_CIE         = dr.GetOrdinal("SIOPTD_FEC_CIE");
                     int _SIOPTV_OBS             = dr.GetOrdinal("SIOPTV_OBS");
                     int _SIOPTV_ETA             = dr.GetOrdinal("SIOPTV_ETA");
                     int _SIOPTV_EST_ETA         = dr.GetOrdinal("SIOPTV_EST_ETA");
                     int _SIOPTV_EST_PRE         = dr.GetOrdinal("SIOPTV_EST_PRE");
                     //int _SIOPTV_ETA_EST_PRE     = dr.GetOrdinal("SIOPTV_ETA_EST_PRE");
                    int _SIOPTV_EST             = dr.GetOrdinal("SIOPTV_EST");    

                    result = new List<clbeFinanciamiento>();
                    while (dr.Read())
                    {

                        clbeFinanciamiento entidad = new clbeFinanciamiento();

                        if (!(dr.IsDBNull(_SIOPTN_FIN_ID)))
                            entidad.FIN_ID = dr.GetValue(_SIOPTN_FIN_ID).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_CLI_CUE)))
                            entidad.CLI_CUE = dr.GetValue(_SIOPTV_CLI_CUE).ToString();
                        /*******************************************************************/

                        if (!(dr.IsDBNull(_SIOPTV_CIC_ACT)))
                            entidad.CIC_ACT = dr.GetValue(_SIOPTV_CIC_ACT).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_EST_CUE_ACT)))
                            entidad.EST_CUE_ACT = Convert.ToInt32(dr.GetValue(_SIOPTN_EST_CUE_ACT));

                        if (!(dr.IsDBNull(_SIOPTN_MON_FIN_ACT)))
                            entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MON_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_COS_FIN_ACT)))
                            entidad.COS_FIN_ACT = dr.GetValue(_SIOPTN_COS_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_ACT)))
                            entidad.CUO_PRO_ACT = dr.GetValue(_SIOPTN_CUO_PRO_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_DES_ACT)))
                            entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUO_DES_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_ACT)))
                            entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VAL_CUO_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_CAN_ACT)))
                            entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUO_CAN_ACT).ToInteger();
                        

                         if (!(dr.IsDBNull(_SIOPTV_DOC_REF_ACT)))
                             entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_DOC_REF_ACT).ToString();

                         if (!(dr.IsDBNull(_SIOPTV_NUM_CLARIFY)))
                             entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUM_CLARIFY).ToString();

                         if (!(dr.IsDBNull(_SIOPTV_TIP_DES)))
                             entidad.TIP_DES = dr.GetValue(_SIOPTV_TIP_DES).ToString();

                         if (!(dr.IsDBNull(_SIOPTD_FEC_REG)))
                             entidad.FEC_REG = Convert.ToDateTime( dr.GetValue(_SIOPTD_FEC_REG));

                         if (!(dr.IsDBNull(_SIOPTD_FEC_ENV_AJU)))
                             entidad.FEC_ENV_AJU = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ENV_AJU));

                         if (!(dr.IsDBNull(_SIOPTV_FEC_BLO)))
                             entidad.FEC_BLO = dr.GetValue(_SIOPTV_FEC_BLO).ToString();

                         if (!(dr.IsDBNull(_SIOPTV_FEC_ENV_CUO_ACT)))
                             {
                             //entidad.FEC_ENV_CUO_ACT = dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT).ToString();
                             entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT));
                             }
                         else
                             {
                                 entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime("01/01/1001");
                             }

                         if (!(dr.IsDBNull(_SIOPTV_EST_BLO)))
                             entidad.Val_Blo = dr.GetValue(_SIOPTV_EST_BLO).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_EST_AJU)))
                             entidad.Val_Aju = dr.GetValue(_SIOPTV_EST_AJU).ToString();
 

                         if (!(dr.IsDBNull(_SIOPTV_OBS)))
                             entidad.OBS = dr.GetValue(_SIOPTV_OBS).ToString();

                         if (!(dr.IsDBNull(_SIOPTV_ETA)))
                             entidad.ETA = dr.GetValue(_SIOPTV_ETA).ToString();

                         if (!(dr.IsDBNull(_SIOPTV_EST_ETA)))
                             entidad.EST_ETA = dr.GetValue(_SIOPTV_EST_ETA).ToString();

                         if (!dr.IsDBNull(_SIOPTV_EST_PRE))
                             entidad.EST_PRE = dr.GetValue(_SIOPTV_EST_PRE).ToString();

                         if (!dr.IsDBNull(_SIOPTV_EST_ENV_CUO))
                             entidad.EST_ENV_CUO = dr.GetValue(_SIOPTV_EST_ENV_CUO).ToString();

                         if (!(dr.IsDBNull(_SIOPTV_EST)))
                             entidad.EST = dr.GetValue(_SIOPTV_EST).ToString();
                         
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

        public List<clbeFinanciamiento> consultarDatosFinanciamientoInactivo(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CLI_CUE" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.CLI_CUE;
                arrParam[1].Value = rpt.CLI_ID;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_INACTIVO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _SIOPTN_FIN_ID = dr.GetOrdinal("SIOPTN_FIN_ID");
                    int _SIOPTV_CLI_CUE = dr.GetOrdinal("SIOPTV_CLI_CUE");

                    //int _SIOPTV_CIC_INI = dr.GetOrdinal("SIOPTV_CIC_INI");
                    //int _SIOPTN_EST_CUE_INI = dr.GetOrdinal("SIOPTN_EST_CUE_INI");
                    //int _SIOPTN_MON_FIN_INI = dr.GetOrdinal("SIOPTN_MON_FIN_INI");
                    //int _SIOPTN_COS_FIN_INI = dr.GetOrdinal("SIOPTN_COS_FIN_INI");
                    //int _SIOPTN_CUO_PRO_INI = dr.GetOrdinal("SIOPTN_CUO_PRO_INI");
                    //int _SIOPTN_CUO_DES_INI = dr.GetOrdinal("SIOPTN_CUO_DES_INI");
                    //int _SIOPTN_VAL_CUO_INI = dr.GetOrdinal("SIOPTN_VAL_CUO_INI");

                    int _SIOPTV_CIC_ACT = dr.GetOrdinal("SIOPTV_CIC_ACT");
                    int _SIOPTN_EST_CUE_ACT = dr.GetOrdinal("SIOPTN_EST_CUE_ACT");
                    int _SIOPTN_MON_FIN_ACT = dr.GetOrdinal("SIOPTN_MON_FIN_ACT");
                    int _SIOPTN_COS_FIN_ACT = dr.GetOrdinal("SIOPTN_COS_FIN_ACT");
                    int _SIOPTN_CUO_PRO_ACT = dr.GetOrdinal("SIOPTN_CUO_PRO_ACT");
                    int _SIOPTN_CUO_DES_ACT = dr.GetOrdinal("SIOPTN_CUO_DES_ACT");
                    int _SIOPTN_VAL_CUO_ACT = dr.GetOrdinal("SIOPTN_VAL_CUO_ACT");
                    int _SIOPTN_CUO_CAN_ACT = dr.GetOrdinal("SIOPTN_CUO_CAN_ACT"); //Cuotas canceladas actualizadas

                    int _SIOPTV_DOC_REF_ACT = dr.GetOrdinal("SIOPTV_DOC_REF_ACT");
                    int _SIOPTV_NUM_CLARIFY = dr.GetOrdinal("SIOPTV_NUM_CLARIFY");
                    int _SIOPTV_TIP_DES = dr.GetOrdinal("SIOPTV_TIP_DES");
                    int _SIOPTD_FEC_REG = dr.GetOrdinal("SIOPTD_FEC_REG");

                    int _SIOPTD_FEC_ENV_AJU = dr.GetOrdinal("SIOPTD_FEC_ENV_AJU");
                    int _SIOPTV_FEC_BLO     = dr.GetOrdinal("SIOPTV_FEC_BLO");
                    //int _SIOPTD_FEC_ENV_CUO_REA = dr.GetOrdinal("SIOPTD_FEC_ENV_CUO_REA");
                    //int _SIOPTV_EST_ENV_CUO     = dr.GetOrdinal("SIOPTV_EST_ENV_CUO");
                    int _SIOPTV_FEC_ENV_CUO_ACT = dr.GetOrdinal("SIOPTV_FEC_ENV_CUO_ACT");
                    //int _SIOPTD_FEC_ULT_MOD     = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD");
                    //int _SIOPTD_FEC_ULT_MOD_PRO = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD_PRO");
                    //int _SIOPTD_FEC_DES         = dr.GetOrdinal("SIOPTD_FEC_DES");
                    //int _SIOPTD_FEC_CIE         = dr.GetOrdinal("SIOPTD_FEC_CIE");

                    int _SIOPTV_OBS = dr.GetOrdinal("SIOPTV_OBS");
                    int _SIOPTV_ETA = dr.GetOrdinal("SIOPTV_ETA");
                    int _SIOPTV_EST_ETA = dr.GetOrdinal("SIOPTV_EST_ETA");
                    int _SIOPTV_EST_PRE = dr.GetOrdinal("SIOPTV_EST_PRE");
                    //int _SIOPTV_ETA_EST_PRE     = dr.GetOrdinal("SIOPTV_ETA_EST_PRE");
                    int _SIOPTV_EST = dr.GetOrdinal("SIOPTV_EST");

                    result = new List<clbeFinanciamiento>();
                    while (dr.Read())
                    {

                        clbeFinanciamiento entidad = new clbeFinanciamiento();

                        if (!(dr.IsDBNull(_SIOPTN_FIN_ID)))
                            entidad.FIN_ID = dr.GetValue(_SIOPTN_FIN_ID).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_CLI_CUE)))
                            entidad.CLI_CUE = dr.GetValue(_SIOPTV_CLI_CUE).ToString();
                        /*******************************************************************/

                        if (!(dr.IsDBNull(_SIOPTV_CIC_ACT)))
                            entidad.CIC_ACT = dr.GetValue(_SIOPTV_CIC_ACT).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_EST_CUE_ACT)))
                            entidad.EST_CUE_ACT = dr.GetValue(_SIOPTN_EST_CUE_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_MON_FIN_ACT)))
                            entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MON_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_COS_FIN_ACT)))
                            entidad.COS_FIN_ACT = dr.GetValue(_SIOPTN_COS_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_ACT)))
                            entidad.CUO_PRO_ACT = dr.GetValue(_SIOPTN_CUO_PRO_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_DES_ACT)))
                            entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUO_DES_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_ACT)))
                            entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VAL_CUO_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_CAN_ACT)))
                            entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUO_CAN_ACT).ToInteger();


                        if (!(dr.IsDBNull(_SIOPTV_DOC_REF_ACT)))
                            entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_DOC_REF_ACT).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_NUM_CLARIFY)))
                            entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUM_CLARIFY).ToString();


                        if (!(dr.IsDBNull(_SIOPTD_FEC_REG)))
                            entidad.FEC_REG = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_REG));

                        if (!(dr.IsDBNull(_SIOPTV_FEC_ENV_CUO_ACT)))
                            entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT));


                        if (!(dr.IsDBNull(_SIOPTD_FEC_ENV_AJU)))
                            entidad.FEC_ENV_AJU = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ENV_AJU));

                        if (!(dr.IsDBNull(_SIOPTV_FEC_BLO)))
                            //entidad. = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_BLO));
                              entidad.FEC_BLO = dr.GetValue(_SIOPTV_FEC_BLO).ToString();


                        if (!(dr.IsDBNull(_SIOPTV_OBS)))
                            entidad.OBS = dr.GetValue(_SIOPTV_OBS).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_ETA)))
                            entidad.ETA = dr.GetValue(_SIOPTV_ETA).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_EST_ETA)))
                            entidad.EST_ETA = dr.GetValue(_SIOPTV_EST_ETA).ToString();

                        if (!dr.IsDBNull(_SIOPTV_EST_PRE))
                            entidad.EST_PRE = dr.GetValue(_SIOPTV_EST_PRE).ToString();

                        //if (!(dr.IsDBNull(_SIOPTV_ETA_EST_PRE)))
                        //    entidad.ETA_EST_PRE = dr.GetValue(_SIOPTV_ETA_EST_PRE).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_EST)))
                            entidad.EST = dr.GetValue(_SIOPTV_EST).ToString();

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


        public List<clbeFinanciamiento> consultarDatosFinanciamientoDesconectado(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CLI_CUE" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.CLI_CUE;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_DESCON";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _SIOPTN_FIN_ID = dr.GetOrdinal("SIOPTN_FIN_ID");
                    
                    int _SIOPTV_CLI_CUE = dr.GetOrdinal("SIOPTV_CLI_CUE");
                    int _SIOPTV_CIC_ACT = dr.GetOrdinal("SIOPTV_CIC_ACT");
                    int _SIOPTN_EST_CUE_ACT = dr.GetOrdinal("SIOPTN_EST_CUE_ACT");
                    int _SIOPTN_MON_FIN_ACT = dr.GetOrdinal("SIOPTN_MON_FIN_ACT");
                    int _SIOPTN_COS_FIN_ACT = dr.GetOrdinal("SIOPTN_COS_FIN_ACT");
                    int _SIOPTN_CUO_PRO_ACT = dr.GetOrdinal("SIOPTN_CUO_PRO_ACT");
                    int _SIOPTN_CUO_DES_ACT = dr.GetOrdinal("SIOPTN_CUO_DES_ACT");
                    int _SIOPTN_VAL_CUO_ACT = dr.GetOrdinal("SIOPTN_VAL_CUO_ACT");
                    int _SIOPTN_CUO_CAN_ACT = dr.GetOrdinal("SIOPTN_CUO_CAN_ACT"); //Cuotas canceladas actualizadas

                  

                    int _SIOPTV_DOC_REF_ACT = dr.GetOrdinal("SIOPTV_DOC_REF_ACT");
                    int _SIOPTV_NUM_CLARIFY = dr.GetOrdinal("SIOPTV_NUM_CLARIFY");
                    int _SIOPTV_TIP_DES = dr.GetOrdinal("SIOPTV_TIP_DES");
                    int _SIOPTD_FEC_REG = dr.GetOrdinal("SIOPTD_FEC_REG");

                    int _SIOPTV_OBS = dr.GetOrdinal("SIOPTV_OBS");
                    int _SIOPTV_ETA = dr.GetOrdinal("SIOPTV_ETA");
                    int _SIOPTV_EST_ETA = dr.GetOrdinal("SIOPTV_EST_ETA");
                    int _SIOPTV_EST_PRE = dr.GetOrdinal("SIOPTV_EST_PRE");
                    int _SIOPTV_EST = dr.GetOrdinal("SIOPTV_EST");

                    int _SIOPTV_CIC_INI = dr.GetOrdinal("SIOPTV_CIC_INI");
                    int _SIOPTN_EST_CUE_INI = dr.GetOrdinal("SIOPTN_EST_CUE_INI");
                    int _SIOPTV_CLI_NOM = dr.GetOrdinal("SIOPTV_CLI_NOM");


                    int _SIOPTN_CLI_ID = dr.GetOrdinal("SIOPTN_CLI_ID");
                    int _SIOPTD_FEC_ENV_AJU = dr.GetOrdinal("SIOPTD_FEC_ENV_AJU");
                    int _SIOPTV_FEC_BLO = dr.GetOrdinal("SIOPTV_FEC_BLO");

                    int _SIOPTV_FEC_ENV_CUO_ACT = dr.GetOrdinal("SIOPTV_FEC_ENV_CUO_ACT");

                    int _SIOPTV_EST_BLO = dr.GetOrdinal("SIOPTV_EST_BLO");
                    int _SIOPTV_EST_AJU = dr.GetOrdinal("SIOPTV_EST_AJU");
                    
     

                    result = new List<clbeFinanciamiento>();
                    while (dr.Read())
                    {

                        clbeFinanciamiento entidad = new clbeFinanciamiento();

                        if (!(dr.IsDBNull(_SIOPTN_FIN_ID)))
                            entidad.FIN_ID = dr.GetValue(_SIOPTN_FIN_ID).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_CLI_CUE)))
                            entidad.CLI_CUE = dr.GetValue(_SIOPTV_CLI_CUE).ToString();
                        /*******************************************************************/

                        if (!(dr.IsDBNull(_SIOPTV_CIC_ACT)))
                            entidad.CIC_ACT = dr.GetValue(_SIOPTV_CIC_ACT).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_EST_CUE_ACT)))
                            entidad.EST_CUE_ACT = dr.GetValue(_SIOPTN_EST_CUE_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_MON_FIN_ACT)))
                            entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MON_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_COS_FIN_ACT)))
                            entidad.COS_FIN_ACT = dr.GetValue(_SIOPTN_COS_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_ACT)))
                            entidad.CUO_PRO_ACT = dr.GetValue(_SIOPTN_CUO_PRO_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_DES_ACT)))
                            entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUO_DES_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_ACT)))
                            entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VAL_CUO_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_CAN_ACT)))
                            entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUO_CAN_ACT).ToInteger();


                        if (!(dr.IsDBNull(_SIOPTV_DOC_REF_ACT)))
                            entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_DOC_REF_ACT).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_NUM_CLARIFY)))
                            entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUM_CLARIFY).ToString();


                        if (!(dr.IsDBNull(_SIOPTD_FEC_REG)))
                            entidad.FEC_REG = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_REG));

                        if (!(dr.IsDBNull(_SIOPTV_OBS)))
                            entidad.OBS = dr.GetValue(_SIOPTV_OBS).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_ETA)))
                            entidad.ETA = dr.GetValue(_SIOPTV_ETA).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_EST_ETA)))
                            entidad.EST_ETA = dr.GetValue(_SIOPTV_EST_ETA).ToString();

                        if (!dr.IsDBNull(_SIOPTV_EST_PRE))
                            entidad.EST_PRE = dr.GetValue(_SIOPTV_EST_PRE).ToString();
                        
                        if (!(dr.IsDBNull(_SIOPTV_EST)))
                            entidad.EST = dr.GetValue(_SIOPTV_EST).ToString();


                        if (!(dr.IsDBNull(_SIOPTV_CIC_INI)))
                            entidad.CIC_INI = dr.GetValue(_SIOPTV_CIC_INI).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_EST_CUE_INI)))
                        //entidad.EST_CUE_INI = dr.GetValue(_SIOPTN_EST_CUE_INI).ToString();
                        entidad.EST_CUE_INI = Convert.ToInt32(_SIOPTN_EST_CUE_INI);
                       
                        if (!(dr.IsDBNull(_SIOPTV_CLI_NOM)))
                            entidad.CLI_NOM = dr.GetValue(_SIOPTV_CLI_NOM).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_CLI_ID)))
                            //entidad.CLI_ID = Convert.ToInt32(_SIOPTN_CLI_ID);
                            entidad.CLI_ID = Convert.ToInt32(dr.GetValue(_SIOPTN_CLI_ID).ToString());


                        if (!(dr.IsDBNull(_SIOPTD_FEC_ENV_AJU)))
                            //entidad.FEC_ENV_AJU = Convert.ToDateTime(_SIOPTD_FEC_ENV_AJU);
                            entidad.FEC_ENV_AJU = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ENV_AJU).ToString());

                        if (!(dr.IsDBNull(_SIOPTV_FEC_BLO)))
                            entidad.FEC_BLO = dr.GetValue(_SIOPTV_FEC_BLO).ToString();


                        if (!(dr.IsDBNull(_SIOPTV_FEC_ENV_CUO_ACT)))
                        {
                            //entidad.FEC_ENV_CUO_ACT = dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT).ToString();
                            entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT));
                        }
                        else
                        {
                            entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime("01/01/1001");
                        }

                        if (!(dr.IsDBNull(_SIOPTV_EST_BLO)))
                            entidad.Val_Blo = dr.GetValue(_SIOPTV_EST_BLO).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_EST_AJU)))
                            entidad.Val_Aju = dr.GetValue(_SIOPTV_EST_AJU).ToString();


                        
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


        public List<clbeFinanciamiento> consultarDatosFinanciamientoEstados(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_ETA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST_ETAPA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_EST" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_TIP_DES" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FECHA_INI" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FECHA_FIN" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CLI_CUE" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.ETA;
                arrParam[1].Value = rpt.EST_ETA;
                arrParam[2].Value = rpt.EST;
                arrParam[3].Value = rpt.TIP_DES;
                arrParam[4].Value = rpt.FECHA_INI;
                arrParam[5].Value = rpt.FECHA_FIN;
                arrParam[6].Value = rpt.CLI_CUE;


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_ESTADOS";
                //obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_ESTADOS_BAC";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _SIOPTN_FIN_ID = dr.GetOrdinal("SIOPTN_FIN_ID");
                    int _SIOPTV_CLI_CUE = dr.GetOrdinal("SIOPTV_CLI_CUE");
                    int _SIOPTN_CLI_ID = dr.GetOrdinal("SIOPTN_CLI_ID");
                    int _SIOPTV_CIC_ACT = dr.GetOrdinal("SIOPTV_CIC_ACT");

                    int _SIOPTN_EST_CUE_ACT = dr.GetOrdinal("SIOPTN_EST_CUE_ACT");
                    int _SIOPTN_MON_FIN_ACT = dr.GetOrdinal("SIOPTN_MON_FIN_ACT");
                    int _SIOPTN_COS_FIN_ACT = dr.GetOrdinal("SIOPTN_COS_FIN_ACT");
                    int _SIOPTN_CUO_PRO_ACT = dr.GetOrdinal("SIOPTN_CUO_PRO_ACT");
                    int _SIOPTN_CUO_DES_ACT = dr.GetOrdinal("SIOPTN_CUO_DES_ACT");
                    int _SIOPTN_VAL_CUO_ACT = dr.GetOrdinal("SIOPTN_VAL_CUO_ACT");
                    int _SIOPTN_CUO_CAN_ACT = dr.GetOrdinal("SIOPTN_CUO_CAN_ACT"); //Cuotas canceladas actualizadas
                    int _SIOPTV_CLI_NOM = dr.GetOrdinal("SIOPTV_CLI_NOM");

                    int _SIOPTV_DOC_REF_ACT = dr.GetOrdinal("SIOPTV_DOC_REF_ACT");
                    int _SIOPTV_NUM_CLARIFY = dr.GetOrdinal("SIOPTV_NUM_CLARIFY");
                    int _SIOPTV_TIP_DES = dr.GetOrdinal("SIOPTV_TIP_DES");
                    int _SIOPTD_FEC_REG = dr.GetOrdinal("SIOPTD_FEC_REG");

                    int _SIOPTV_EST_ENV_CUO = dr.GetOrdinal("SIOPTV_EST_ENV_CUO");
                    int _SIOPTV_FEC_ENV_CUO_ACT = dr.GetOrdinal("SIOPTV_FEC_ENV_CUO_ACT");
                    int _SIOPTD_FEC_ULT_MOD = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD");

                    int _SIOPTV_OBS = dr.GetOrdinal("SIOPTV_OBS");
                    int _SIOPTV_ETA = dr.GetOrdinal("SIOPTV_ETA");
                    int _SIOPTV_EST_ETA = dr.GetOrdinal("SIOPTV_EST_ETA");
                    int _SIOPTV_EST_PRE = dr.GetOrdinal("SIOPTV_EST_PRE");
                    int _SIOPTV_EST = dr.GetOrdinal("SIOPTV_EST");

                    int _SIOPTV_TIP_SER = dr.GetOrdinal("SIOPTV_TIP_SER");
                    int _SIOPTV_CIC_INI = dr.GetOrdinal("SIOPTV_CIC_INI");
                    int _SIOPTN_EST_CUE_INI = dr.GetOrdinal("SIOPTN_EST_CUE_INI");
                    int _SIOPTN_MON_FIN_INI = dr.GetOrdinal("SIOPTN_MON_FIN_INI");
                    int _SIOPTN_COS_FIN_INI = dr.GetOrdinal("SIOPTN_COS_FIN_INI");
                    int _SIOPTN_CUO_PRO_INI = dr.GetOrdinal("SIOPTN_CUO_PRO_INI");
                    int _SIOPTN_CUO_DES_INI = dr.GetOrdinal("SIOPTN_CUO_DES_INI");
                    int _SIOPTN_VAL_CUO_INI = dr.GetOrdinal("SIOPTN_VAL_CUO_INI");
                    int _SIOPTD_FEC_ENV_AJU = dr.GetOrdinal("SIOPTD_FEC_ENV_AJU");
                    int _SIOPTV_FEC_BLO = dr.GetOrdinal("SIOPTV_FEC_BLO");
                    int _SIOPTD_FEC_ENV_CUO_REA = dr.GetOrdinal("SIOPTD_FEC_ENV_CUO_REA");
                    int _SIOPTD_FEC_ULT_MOD_PRO = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD_PRO");
                    int _SIOPTV_EST_BLO = dr.GetOrdinal("SIOPTV_EST_BLO");
                    int _SIOPTV_EST_AJU = dr.GetOrdinal("SIOPTV_EST_AJU");

                    result = new List<clbeFinanciamiento>();
                    while (dr.Read())
                    {

                        clbeFinanciamiento entidad = new clbeFinanciamiento();

                        if (!(dr.IsDBNull(_SIOPTN_FIN_ID)))
                            entidad.FIN_ID = dr.GetValue(_SIOPTN_FIN_ID).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_CLI_CUE)))
                            entidad.CLI_CUE = dr.GetValue(_SIOPTV_CLI_CUE).ToString();
                        /*******************************************************************/

                        if (!(dr.IsDBNull(_SIOPTN_CLI_ID)))
                            entidad.CLI_ID = dr.GetValue(_SIOPTN_CLI_ID).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTV_CIC_ACT)))
                            entidad.CIC_ACT = dr.GetValue(_SIOPTV_CIC_ACT).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_EST_CUE_ACT)))
                            entidad.EST_CUE_ACT = Convert.ToInt32(dr.GetValue(_SIOPTN_EST_CUE_ACT));

                        if (!(dr.IsDBNull(_SIOPTV_CLI_NOM)))
                            entidad.CLI_NOM = dr.GetValue(_SIOPTV_CLI_NOM).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_MON_FIN_ACT)))
                            entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MON_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_COS_FIN_ACT)))
                            entidad.COS_FIN_ACT = dr.GetValue(_SIOPTN_COS_FIN_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_ACT)))
                            entidad.CUO_PRO_ACT = dr.GetValue(_SIOPTN_CUO_PRO_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_DES_ACT)))
                            entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUO_DES_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_ACT)))
                            entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VAL_CUO_ACT).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_CAN_ACT)))
                            entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUO_CAN_ACT).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTV_DOC_REF_ACT)))
                            entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_DOC_REF_ACT).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_NUM_CLARIFY)))
                            entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUM_CLARIFY).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_TIP_DES)))
                            entidad.TIP_DES = dr.GetValue(_SIOPTV_TIP_DES).ToString();

                        if (!(dr.IsDBNull(_SIOPTD_FEC_REG)))
                            entidad.FEC_REG = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_REG));

                        if (!(dr.IsDBNull(_SIOPTD_FEC_ULT_MOD)))
                            entidad.FEC_ULT_MOD = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ULT_MOD));

                        if (!(dr.IsDBNull(_SIOPTV_FEC_ENV_CUO_ACT)))
                            entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT));

                        if (!(dr.IsDBNull(_SIOPTV_OBS)))
                            entidad.OBS = dr.GetValue(_SIOPTV_OBS).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_ETA)))
                            entidad.ETA = dr.GetValue(_SIOPTV_ETA).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_EST_ETA)))
                            entidad.EST_ETA = dr.GetValue(_SIOPTV_EST_ETA).ToString();

                        if (!dr.IsDBNull(_SIOPTV_EST_PRE))
                            entidad.EST_PRE = dr.GetValue(_SIOPTV_EST_PRE).ToString();

                        if (!dr.IsDBNull(_SIOPTV_EST_ENV_CUO))
                            entidad.EST_ENV_CUO = dr.GetValue(_SIOPTV_EST_ENV_CUO).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_EST)))
                            entidad.EST = dr.GetValue(_SIOPTV_EST).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_TIP_SER)))
                            entidad.TIP_SER = dr.GetValue(_SIOPTV_TIP_SER).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_CIC_INI)))
                            entidad.CIC_INI = dr.GetValue(_SIOPTV_CIC_INI).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_EST_CUE_INI)))
                            entidad.EST_CUE_INI = dr.GetValue(_SIOPTN_EST_CUE_INI).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_MON_FIN_INI)))
                            entidad.MON_FIN_INI = dr.GetValue(_SIOPTN_MON_FIN_INI).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_COS_FIN_INI)))
                            entidad.COS_FIN_INI = dr.GetValue(_SIOPTN_COS_FIN_INI).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_INI)))
                            entidad.CUO_PRO_INI = dr.GetValue(_SIOPTN_CUO_PRO_INI).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_CUO_DES_INI)))
                            entidad.CUO_DES_INI = dr.GetValue(_SIOPTN_CUO_DES_INI).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_INI)))
                            entidad.VAL_CUO_INI = dr.GetValue(_SIOPTN_VAL_CUO_INI).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTD_FEC_ENV_AJU)))
                            entidad.FEC_ENV_AJU = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ENV_AJU));

                        if (!(dr.IsDBNull(_SIOPTV_FEC_BLO)))
                            entidad.FEC_BLO = dr.GetValue(_SIOPTV_FEC_BLO).ToString();

                        if (!(dr.IsDBNull(_SIOPTD_FEC_ENV_CUO_REA)))
                            entidad.FEC_ENV_CUO_REA = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ENV_CUO_REA));

                        if (!(dr.IsDBNull(_SIOPTD_FEC_ULT_MOD_PRO)))
                            entidad.FEC_ULT_MOD_PRO = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ULT_MOD_PRO));

                        if (!(dr.IsDBNull(_SIOPTV_EST_BLO)))
                            entidad.Estado_Blo = dr.GetValue(_SIOPTV_EST_BLO).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTV_EST_AJU)))
                            entidad.Estado_Aju = dr.GetValue(_SIOPTV_EST_AJU).ToInteger();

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

        //public List<clbeFinanciamiento> consultarDatosFinanciamientoEstados(ref clbeFinanciamiento rpt)
        //{

        //    List<clbeFinanciamiento> result = null;
        //    if (rpt == null)
        //        return result;

        //    try
        //    {
        //        DAABRequest.Parameter[] arrParam = {
        //                                            new DAABRequest.Parameter("P_ETA" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_EST_ETAPA" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_EST" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_TIP_DES" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_FECHA_INI" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_FECHA_FIN" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_CLI_CUE" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
        //                                           };
        //        arrParam[0].Value = rpt.ETA;
        //        arrParam[1].Value = rpt.EST_ETA;
        //        arrParam[2].Value = rpt.EST;
        //        arrParam[3].Value = rpt.TIP_DES;
        //        arrParam[4].Value = rpt.FECHA_INI ;
        //        arrParam[5].Value = rpt.FECHA_FIN;
        //        arrParam[6].Value = rpt.CLI_CUE;
                
        //        cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
        //        DAABRequest obRequest = obj.CreaRequest();
        //        obRequest.CommandType = CommandType.StoredProcedure;
        //        //obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_ESTADOS";
        //        obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_ESTADOS_BAC";

        //        obRequest.Parameters.AddRange(arrParam);

        //        using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
        //        {
        //            int _SIOPTN_FIN_ID = dr.GetOrdinal("SIOPTN_FIN_ID");
        //            int _SIOPTV_CLI_CUE = dr.GetOrdinal("SIOPTV_CLI_CUE");
        //            int _SIOPTN_CLI_ID = dr.GetOrdinal("SIOPTN_CLI_ID");
        //            int _SIOPTV_CIC_ACT = dr.GetOrdinal("SIOPTV_CIC_ACT");

        //            int _SIOPTN_EST_CUE_ACT = dr.GetOrdinal("SIOPTN_EST_CUE_ACT");
        //            int _SIOPTN_MON_FIN_ACT = dr.GetOrdinal("SIOPTN_MON_FIN_ACT");
        //            int _SIOPTN_COS_FIN_ACT = dr.GetOrdinal("SIOPTN_COS_FIN_ACT");
        //            int _SIOPTN_CUO_PRO_ACT = dr.GetOrdinal("SIOPTN_CUO_PRO_ACT");
        //            int _SIOPTN_CUO_DES_ACT = dr.GetOrdinal("SIOPTN_CUO_DES_ACT");
        //            int _SIOPTN_VAL_CUO_ACT = dr.GetOrdinal("SIOPTN_VAL_CUO_ACT");
        //            int _SIOPTN_CUO_CAN_ACT = dr.GetOrdinal("SIOPTN_CUO_CAN_ACT"); //Cuotas canceladas actualizadas
        //            int _SIOPTV_CLI_NOM = dr.GetOrdinal("SIOPTV_CLI_NOM"); 

        //            int _SIOPTV_DOC_REF_ACT = dr.GetOrdinal("SIOPTV_DOC_REF_ACT");
        //            int _SIOPTV_NUM_CLARIFY = dr.GetOrdinal("SIOPTV_NUM_CLARIFY");
        //            int _SIOPTV_TIP_DES = dr.GetOrdinal("SIOPTV_TIP_DES");
        //            int _SIOPTD_FEC_REG = dr.GetOrdinal("SIOPTD_FEC_REG");

        //            int _SIOPTV_EST_ENV_CUO = dr.GetOrdinal("SIOPTV_EST_ENV_CUO");
        //            int _SIOPTV_FEC_ENV_CUO_ACT = dr.GetOrdinal("SIOPTV_FEC_ENV_CUO_ACT");
        //            int _SIOPTD_FEC_ULT_MOD     = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD"); 
                    
        //            int _SIOPTV_OBS = dr.GetOrdinal("SIOPTV_OBS");
        //            int _SIOPTV_ETA = dr.GetOrdinal("SIOPTV_ETA");
        //            int _SIOPTV_EST_ETA = dr.GetOrdinal("SIOPTV_EST_ETA");
        //            int _SIOPTV_EST_PRE = dr.GetOrdinal("SIOPTV_EST_PRE");
        //            int _SIOPTV_EST = dr.GetOrdinal("SIOPTV_EST");

        //            int _SIOPTV_TIP_SER = dr.GetOrdinal("SIOPTV_TIP_SER");
        //            int _SIOPTV_CIC_INI = dr.GetOrdinal("SIOPTV_CIC_INI");
        //            int _SIOPTN_EST_CUE_INI = dr.GetOrdinal("SIOPTN_EST_CUE_INI");
        //            int _SIOPTN_MON_FIN_INI = dr.GetOrdinal("SIOPTN_MON_FIN_INI");
        //            int _SIOPTN_COS_FIN_INI = dr.GetOrdinal("SIOPTN_COS_FIN_INI");
        //            int _SIOPTN_CUO_PRO_INI = dr.GetOrdinal("SIOPTN_CUO_PRO_INI");
        //            int _SIOPTN_CUO_DES_INI = dr.GetOrdinal("SIOPTN_CUO_DES_INI");
        //            int _SIOPTN_VAL_CUO_INI = dr.GetOrdinal("SIOPTN_VAL_CUO_INI");
        //            int _SIOPTD_FEC_ENV_AJU = dr.GetOrdinal("SIOPTD_FEC_ENV_AJU");
        //            int _SIOPTV_FEC_BLO = dr.GetOrdinal("SIOPTV_FEC_BLO");
        //            int _SIOPTD_FEC_ENV_CUO_REA = dr.GetOrdinal("SIOPTD_FEC_ENV_CUO_REA");
        //            int _SIOPTD_FEC_ULT_MOD_PRO = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD_PRO");
        //            int _SIOPTV_EST_BLO = dr.GetOrdinal("SIOPTV_EST_BLO");
        //            int _SIOPTV_EST_AJU = dr.GetOrdinal("SIOPTV_EST_AJU");

        //            result = new List<clbeFinanciamiento>();
        //            while (dr.Read())
        //            {

        //                clbeFinanciamiento entidad = new clbeFinanciamiento();

        //                if (!(dr.IsDBNull(_SIOPTN_FIN_ID)))
        //                    entidad.FIN_ID = dr.GetValue(_SIOPTN_FIN_ID).ToInteger();
        //                /*******************************************************************/
        //                if (!(dr.IsDBNull(_SIOPTV_CLI_CUE)))
        //                    entidad.CLI_CUE = dr.GetValue(_SIOPTV_CLI_CUE).ToString();
        //                /*******************************************************************/

        //                if (!(dr.IsDBNull(_SIOPTN_CLI_ID)))
        //                    entidad.CLI_ID = dr.GetValue(_SIOPTN_CLI_ID).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTV_CIC_ACT)))
        //                    entidad.CIC_ACT = dr.GetValue(_SIOPTV_CIC_ACT).ToString();

        //                if (!(dr.IsDBNull(_SIOPTN_EST_CUE_ACT)))
        //                    entidad.EST_CUE_ACT = Convert.ToInt32(dr.GetValue(_SIOPTN_EST_CUE_ACT));

        //                if (!(dr.IsDBNull(_SIOPTV_CLI_NOM)))
        //                    entidad.CLI_NOM = dr.GetValue(_SIOPTV_CLI_NOM).ToString();

        //                if (!(dr.IsDBNull(_SIOPTN_MON_FIN_ACT)))
        //                    entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MON_FIN_ACT).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_COS_FIN_ACT)))
        //                    entidad.COS_FIN_ACT = dr.GetValue(_SIOPTN_COS_FIN_ACT).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_ACT)))
        //                    entidad.CUO_PRO_ACT = dr.GetValue(_SIOPTN_CUO_PRO_ACT).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_DES_ACT)))
        //                    entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUO_DES_ACT).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_ACT)))
        //                    entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VAL_CUO_ACT).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_CAN_ACT)))
        //                    entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUO_CAN_ACT).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTV_DOC_REF_ACT)))
        //                    entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_DOC_REF_ACT).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_NUM_CLARIFY)))
        //                    entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUM_CLARIFY).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_TIP_DES)))
        //                    entidad.TIP_DES = dr.GetValue(_SIOPTV_TIP_DES).ToString();

        //                if (!(dr.IsDBNull(_SIOPTD_FEC_REG)))
        //                    entidad.FEC_REG = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_REG));

        //                if (!(dr.IsDBNull(_SIOPTD_FEC_ULT_MOD)))
        //                    entidad.FEC_ULT_MOD = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ULT_MOD));

        //                if (!(dr.IsDBNull(_SIOPTV_FEC_ENV_CUO_ACT)))
        //                    entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT));

        //                if (!(dr.IsDBNull(_SIOPTV_OBS)))
        //                    entidad.OBS = dr.GetValue(_SIOPTV_OBS).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_ETA)))
        //                    entidad.ETA = dr.GetValue(_SIOPTV_ETA).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_EST_ETA)))
        //                    entidad.EST_ETA = dr.GetValue(_SIOPTV_EST_ETA).ToString();

        //                if (!dr.IsDBNull(_SIOPTV_EST_PRE))
        //                    entidad.EST_PRE = dr.GetValue(_SIOPTV_EST_PRE).ToString();

        //                if (!dr.IsDBNull(_SIOPTV_EST_ENV_CUO))
        //                    entidad.EST_ENV_CUO = dr.GetValue(_SIOPTV_EST_ENV_CUO).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_EST)))
        //                    entidad.EST = dr.GetValue(_SIOPTV_EST).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_TIP_SER)))
        //                    entidad.TIP_SER = dr.GetValue(_SIOPTV_TIP_SER).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_CIC_INI)))
        //                    entidad.CIC_INI = dr.GetValue(_SIOPTV_CIC_INI).ToString();

        //                if (!(dr.IsDBNull(_SIOPTN_EST_CUE_INI)))
        //                    entidad.EST_CUE_INI = dr.GetValue(_SIOPTN_EST_CUE_INI).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTN_MON_FIN_INI)))
        //                    entidad.MON_FIN_INI = dr.GetValue(_SIOPTN_MON_FIN_INI).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_COS_FIN_INI)))
        //                    entidad.COS_FIN_INI = dr.GetValue(_SIOPTN_COS_FIN_INI).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_INI)))
        //                    entidad.CUO_PRO_INI = dr.GetValue(_SIOPTN_CUO_PRO_INI).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_DES_INI)))
        //                    entidad.CUO_DES_INI = dr.GetValue(_SIOPTN_CUO_DES_INI).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_INI)))
        //                    entidad.VAL_CUO_INI = dr.GetValue(_SIOPTN_VAL_CUO_INI).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTD_FEC_ENV_AJU)))
        //                    entidad.FEC_ENV_AJU = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ENV_AJU));

        //                if (!(dr.IsDBNull(_SIOPTV_FEC_BLO)))
        //                    entidad.FEC_BLO = dr.GetValue(_SIOPTV_FEC_BLO).ToString();

        //                if (!(dr.IsDBNull(_SIOPTD_FEC_ENV_CUO_REA)))
        //                    entidad.FEC_ENV_CUO_REA = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ENV_CUO_REA));

        //                if (!(dr.IsDBNull(_SIOPTD_FEC_ULT_MOD_PRO)))
        //                    entidad.FEC_ULT_MOD_PRO = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ULT_MOD_PRO));

        //                if (!(dr.IsDBNull(_SIOPTV_EST_BLO)))
        //                    entidad.Estado_Blo = dr.GetValue(_SIOPTV_EST_BLO).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTV_EST_AJU)))
        //                    entidad.Estado_Aju = dr.GetValue(_SIOPTV_EST_AJU).ToInteger();

        //                result.Add(entidad);
        //            }

        //            dr.Close();
        //            rpt.respuesta = 0;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
        //        rpt.respuesta = 1;
        //        rpt.msgError = ex.Message.ToString();
        //    }

        //    return result;
        //}


        //public List<clbeFinanciamiento> consultarDatosFinanciamientoEstados_BACKUP (ref clbeFinanciamiento rpt)
        //{

        //    List<clbeFinanciamiento> result = null;
        //    if (rpt == null)
        //        return result;

        //    try
        //    {
        //        DAABRequest.Parameter[] arrParam = {
        //                                            new DAABRequest.Parameter("P_ETA" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_EST_ETAPA" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_EST" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_TIP_DES" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_FECHA_INI" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_FECHA_FIN" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_CLI_CUE" ,DbType.String ,ParameterDirection.Input),
        //                                            new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
        //                                           };
        //        arrParam[0].Value = rpt.ETA;
        //        arrParam[1].Value = rpt.EST_ETA;
        //        arrParam[2].Value = rpt.EST;
        //        arrParam[3].Value = rpt.TIP_DES;
        //        arrParam[4].Value = rpt.FECHA_INI;
        //        arrParam[5].Value = rpt.FECHA_FIN;
        //        arrParam[6].Value = rpt.CLI_CUE;


        //        cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
        //        DAABRequest obRequest = obj.CreaRequest();
        //        obRequest.CommandType = CommandType.StoredProcedure;
        //        obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_ESTADOS";
        //        //obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_ESTADOS_BAC";

        //        obRequest.Parameters.AddRange(arrParam);

        //        using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
        //        {
        //            int _SIOPTN_FIN_ID = dr.GetOrdinal("SIOPTN_FIN_ID");
        //            int _SIOPTV_CLI_CUE = dr.GetOrdinal("SIOPTV_CLI_CUE");
        //            int _SIOPTN_CLI_ID = dr.GetOrdinal("SIOPTN_CLI_ID");

        //            //if (dr.GetOrdinal("SIOPTV_CIC_ACT")==0)
        //            //        {
        //            //            int _SIOPTV_CIC_ACT1 = dr.GetOrdinal("SIOPTV_CIC_ACT");
        //            //        };


        //            int _SIOPTV_CIC_ACT = dr.GetOrdinal("SIOPTV_CIC_ACT");

        //            int _SIOPTN_EST_CUE_ACT = dr.GetOrdinal("SIOPTN_EST_CUE_ACT");
        //            int _SIOPTN_MON_FIN_ACT = dr.GetOrdinal("SIOPTN_MON_FIN_ACT");
        //            int _SIOPTN_COS_FIN_ACT = dr.GetOrdinal("SIOPTN_COS_FIN_ACT");
        //            int _SIOPTN_CUO_PRO_ACT = dr.GetOrdinal("SIOPTN_CUO_PRO_ACT");
        //            int _SIOPTN_CUO_DES_ACT = dr.GetOrdinal("SIOPTN_CUO_DES_ACT");
        //            int _SIOPTN_VAL_CUO_ACT = dr.GetOrdinal("SIOPTN_VAL_CUO_ACT");
        //            int _SIOPTN_CUO_CAN_ACT = dr.GetOrdinal("SIOPTN_CUO_CAN_ACT"); //Cuotas canceladas actualizadas
        //            int _SIOPTV_CLI_NOM = dr.GetOrdinal("SIOPTV_CLI_NOM");


        //            int _SIOPTV_DOC_REF_ACT = dr.GetOrdinal("SIOPTV_DOC_REF_ACT");
        //            int _SIOPTV_NUM_CLARIFY = dr.GetOrdinal("SIOPTV_NUM_CLARIFY");
        //            int _SIOPTV_TIP_DES = dr.GetOrdinal("SIOPTV_TIP_DES");
        //            int _SIOPTD_FEC_REG = dr.GetOrdinal("SIOPTD_FEC_REG");

        //            //int _SIOPTD_FEC_ENV_AJU = dr.GetOrdinal("SIOPTD_FEC_ENV_AJU");
        //            //int _SIOPTV_FEC_BLO     = dr.GetOrdinal("SIOPTV_FEC_BLO");
        //            //int _SIOPTD_FEC_ENV_CUO_REA = dr.GetOrdinal("SIOPTD_FEC_ENV_CUO_REA");
        //            int _SIOPTV_EST_ENV_CUO = dr.GetOrdinal("SIOPTV_EST_ENV_CUO");
        //            int _SIOPTV_FEC_ENV_CUO_ACT = dr.GetOrdinal("SIOPTV_FEC_ENV_CUO_ACT");
        //            int _SIOPTD_FEC_ULT_MOD = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD");
        //            //int _SIOPTD_FEC_ULT_MOD_PRO = dr.GetOrdinal("SIOPTD_FEC_ULT_MOD_PRO");
        //            //int _SIOPTD_FEC_DES         = dr.GetOrdinal("SIOPTD_FEC_DES");
        //            //int _SIOPTD_FEC_CIE         = dr.GetOrdinal("SIOPTD_FEC_CIE");
        //            int _SIOPTV_OBS = dr.GetOrdinal("SIOPTV_OBS");
        //            int _SIOPTV_ETA = dr.GetOrdinal("SIOPTV_ETA");
        //            int _SIOPTV_EST_ETA = dr.GetOrdinal("SIOPTV_EST_ETA");
        //            int _SIOPTV_EST_PRE = dr.GetOrdinal("SIOPTV_EST_PRE");
        //            //int _SIOPTV_ETA_EST_PRE     = dr.GetOrdinal("SIOPTV_ETA_EST_PRE");
        //            int _SIOPTV_EST = dr.GetOrdinal("SIOPTV_EST");

        //            result = new List<clbeFinanciamiento>();
        //            while (dr.Read())
        //            {

        //                clbeFinanciamiento entidad = new clbeFinanciamiento();

        //                if (!(dr.IsDBNull(_SIOPTN_FIN_ID)))
        //                    entidad.FIN_ID = dr.GetValue(_SIOPTN_FIN_ID).ToInteger();
        //                /*******************************************************************/
        //                if (!(dr.IsDBNull(_SIOPTV_CLI_CUE)))
        //                    entidad.CLI_CUE = dr.GetValue(_SIOPTV_CLI_CUE).ToString();
        //                /*******************************************************************/

        //                if (!(dr.IsDBNull(_SIOPTN_CLI_ID)))
        //                    entidad.CLI_ID = dr.GetValue(_SIOPTN_CLI_ID).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTV_CIC_ACT)))
        //                    entidad.CIC_ACT = dr.GetValue(_SIOPTV_CIC_ACT).ToString();

        //                if (!(dr.IsDBNull(_SIOPTN_EST_CUE_ACT)))
        //                    entidad.EST_CUE_ACT = Convert.ToInt32(dr.GetValue(_SIOPTN_EST_CUE_ACT));

        //                if (!(dr.IsDBNull(_SIOPTV_CLI_NOM)))
        //                    entidad.CLI_NOM = dr.GetValue(_SIOPTV_CLI_NOM).ToString();


        //                if (!(dr.IsDBNull(_SIOPTN_MON_FIN_ACT)))
        //                    entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MON_FIN_ACT).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_COS_FIN_ACT)))
        //                    entidad.COS_FIN_ACT = dr.GetValue(_SIOPTN_COS_FIN_ACT).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_ACT)))
        //                    entidad.CUO_PRO_ACT = dr.GetValue(_SIOPTN_CUO_PRO_ACT).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_DES_ACT)))
        //                    entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUO_DES_ACT).ToInteger();

        //                if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_ACT)))
        //                    entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VAL_CUO_ACT).ToDecimal();

        //                if (!(dr.IsDBNull(_SIOPTN_CUO_CAN_ACT)))
        //                    entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUO_CAN_ACT).ToInteger();


        //                if (!(dr.IsDBNull(_SIOPTV_DOC_REF_ACT)))
        //                    entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_DOC_REF_ACT).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_NUM_CLARIFY)))
        //                    entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUM_CLARIFY).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_TIP_DES)))
        //                    entidad.TIP_DES = dr.GetValue(_SIOPTV_TIP_DES).ToString();

        //                if (!(dr.IsDBNull(_SIOPTD_FEC_REG)))
        //                    entidad.FEC_REG = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_REG));

        //                if (!(dr.IsDBNull(_SIOPTD_FEC_ULT_MOD)))
        //                    entidad.FEC_ULT_MOD = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_ULT_MOD));


        //                if (!(dr.IsDBNull(_SIOPTV_FEC_ENV_CUO_ACT)))
        //                    entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT));

        //                if (!(dr.IsDBNull(_SIOPTV_OBS)))
        //                    entidad.OBS = dr.GetValue(_SIOPTV_OBS).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_ETA)))
        //                    entidad.ETA = dr.GetValue(_SIOPTV_ETA).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_EST_ETA)))
        //                    entidad.EST_ETA = dr.GetValue(_SIOPTV_EST_ETA).ToString();

        //                if (!dr.IsDBNull(_SIOPTV_EST_PRE))
        //                    entidad.EST_PRE = dr.GetValue(_SIOPTV_EST_PRE).ToString();

        //                if (!dr.IsDBNull(_SIOPTV_EST_ENV_CUO))
        //                    entidad.EST_ENV_CUO = dr.GetValue(_SIOPTV_EST_ENV_CUO).ToString();

        //                if (!(dr.IsDBNull(_SIOPTV_EST)))
        //                    entidad.EST = dr.GetValue(_SIOPTV_EST).ToString();

        //                result.Add(entidad);
        //            }

        //            dr.Close();
        //            rpt.respuesta = 0;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
        //        rpt.respuesta = 1;
        //        rpt.msgError = ex.Message.ToString();
        //    }

        //    return result;
        //}

        public List<clbeFinanciamiento> consultarDatosFinanciamientoCompara(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                    new DAABRequest.Parameter("P_CLI_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_CLI_CUE" ,DbType.String ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_CLI_NOM" ,DbType.String ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_CLI_EST_CUE_ACT" ,DbType.Int32 ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("P_CLI_CIC_ACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_result" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.CLI_ID;
                //arrParam[0].Value = rpt.CLI_CUE;
                //arrParam[2].Value = rpt.CLI_NOM;
                //arrParam[4].Value = rpt.EST_CUE_ACT;
                //arrParam[5].Value = rpt.CIC_ACT;
                //arrParam[1].Value = rpt.respuesta;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_COMPARA";
                obRequest.Parameters.AddRange(arrParam);
                //obRequest.Factory.ExecuteNonQuery(ref obRequest);
                //dynamic _p_result = obRequest.Parameters[1];
                //result = _p_result.Value;
                //result.respuesta = 0;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    //Cabecra de financiamiento
                    int _SIOPTV_CLI_CUE     = dr.GetOrdinal("SIOPTV_CLI_CUE");
                    int _SIOPTV_CLI_NOM     = dr.GetOrdinal("SIOPTV_CLI_NOM");
                    int _SIOPTN_EST_CUE_ACT = dr.GetOrdinal("SIOPTN_EST_CUE_ACT");
                    int _SIOPTV_CIC_ACT     = dr.GetOrdinal("SIOPTV_CIC_ACT");


                    //Detalle de financiamiento
                    int _SIOPTN_MON_FIN_ACT = dr.GetOrdinal("SIOPTN_MON_FIN_ACT");  //Monto financiado 
                    int _SIOPTN_CUO_PRO_ACT = dr.GetOrdinal("SIOPTN_CUO_PRO_ACT");  //Total de cuotas
                    int _SIOPTN_VAL_CUO_ACT = dr.GetOrdinal("SIOPTN_VAL_CUO_ACT");  //Valor de la cuota
                    int _SIOPTN_CUO_DES_ACT = dr.GetOrdinal("SIOPTN_CUO_DES_ACT");  //Nro de cuotas de desbloqueo
                    int _SIOPTN_CUO_CAN_ACT = dr.GetOrdinal("SIOPTN_CUO_CAN_ACT");  //Nro de cuotas pagadas
                    int _SIOPTV_FEC_ENV_CUO_ACT = dr.GetOrdinal("SIOPTV_FEC_ENV_CUO_ACT"); //Fecha OCC
                    int _SIOPTN_COS_FIN_ACT = dr.GetOrdinal("SIOPTN_COS_FIN_ACT");  //Costo de financiamiento
                    int _SIOPTV_DOC_REF_ACT = dr.GetOrdinal("SIOPTV_DOC_REF_ACT");  //Nro. de referencia
                    int _SIOPTV_NUM_CLARIFY = dr.GetOrdinal("SIOPTV_NUM_CLARIFY");  //Nro. Caso CLARIFY
                    int _SIOPTV_ETA = dr.GetOrdinal("SIOPTV_ETA");                  //Etapa
                    int _SIOPTV_EST_ETA = dr.GetOrdinal("SIOPTV_EST_ETA");          //Estado de etapa
                    int _SIOPTV_EST = dr.GetOrdinal("SIOPTV_EST");                  //Estado de financiamiento

                    result = new List<clbeFinanciamiento>();

                    while (dr.Read())
                    {
                        clbeFinanciamiento entidad = new clbeFinanciamiento();

                        if (!(dr.IsDBNull(_SIOPTV_CLI_CUE)))
                            entidad.CLI_CUE = dr.GetValue(_SIOPTV_CLI_CUE).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_CLI_NOM)))
                            entidad.CLI_NOM = dr.GetValue(_SIOPTV_CLI_NOM).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTN_EST_CUE_ACT))) 
                            entidad.EST_CUE_ACT = dr.GetValue(_SIOPTN_EST_CUE_ACT).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_CIC_ACT)))
                            entidad.CIC_ACT = dr.GetValue(_SIOPTV_CIC_ACT).ToString();
                        /*******************************************************************/



                        if (!(dr.IsDBNull(_SIOPTN_MON_FIN_ACT)))
                            entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MON_FIN_ACT).ToDecimal();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTN_CUO_PRO_ACT)))
                            entidad.CUO_PRO_ACT = dr.GetValue(_SIOPTN_CUO_PRO_ACT).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTN_VAL_CUO_ACT)))
                            entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VAL_CUO_ACT).ToDecimal();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTN_CUO_DES_ACT)))
                            entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUO_DES_ACT).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTN_CUO_CAN_ACT)))
                            entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUO_CAN_ACT).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_FEC_ENV_CUO_ACT)))
                            //entidad.FEC_ENV_CUO_ACT = dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT).ToString();
                            entidad.FEC_ENV_CUO_ACT = Convert.ToDateTime(dr.GetValue(_SIOPTV_FEC_ENV_CUO_ACT));

                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTN_COS_FIN_ACT)))
                            entidad.COS_FIN_ACT = dr.GetValue(_SIOPTN_COS_FIN_ACT).ToDecimal();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_DOC_REF_ACT)))
                            entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_DOC_REF_ACT).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_NUM_CLARIFY)))
                            entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUM_CLARIFY).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_ETA)))
                            entidad.ETA = dr.GetValue(_SIOPTV_ETA).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_EST_ETA)))
                            entidad.EST_ETA = dr.GetValue(_SIOPTV_EST_ETA).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_EST)))
                            entidad.EST = dr.GetValue(_SIOPTV_EST).ToString();
                        /*******************************************************************/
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



        public clbeFinanciamiento consultarCuentasIncompletasBloqueo(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_customer_id" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_username" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_resultado" ,DbType.Int32 ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_estado" ,DbType.String ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_cod_rpta" ,DbType.String ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_msg_rpta" ,DbType.String ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.CLI_ID;
                arrParam[1].Value = rpt.usuario;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_GEVENUE_BLOQUEO + ".sp_cuenta_incompleta";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_result = obRequest.Parameters[2];
                result.respuesta = _p_result.Value;
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
            }

            return result;
        }


        public clbeFinanciamiento consultarEstadoBloqueo(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_customer_id" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_tickler_code" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_username" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_OACSN_ACCION_COBRID",DbType.Int32,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_resultado" ,DbType.Int32 ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_estado" ,DbType.String ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_cod_rpta" ,DbType.String ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_msg_rpta" ,DbType.String ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.CLI_ID;
                arrParam[1].Value = rpt.TICKLER;
                arrParam[2].Value = rpt.usuario;
                arrParam[3].Value = 0;


                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_GEVENUE_BLOQUEO + ".sp_cuenta_bloqueo";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_result = obRequest.Parameters[4];
                 result.respuesta = _p_result.Value;
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.respuesta = -2; result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento consultarEstadoDesBloqueo(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_customer_id" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_tickler_code" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_username" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_OACSN_ACCION_COBRID",DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_resultado" ,DbType.Int32 ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_estado" ,DbType.String ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_cod_rpta" ,DbType.String ,ParameterDirection.Output),
													new DAABRequest.Parameter("p_msg_rpta" ,DbType.String ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.CLI_ID;
                arrParam[1].Value = rpt.TICKLER;
                arrParam[2].Value = rpt.usuario;
                arrParam[3].Value = 0;
                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_GEVENUE_BLOQUEO + ".sp_cuenta_desbloqueo"; 
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_result = obRequest.Parameters[4];
                result.respuesta = _p_result.Value;
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.respuesta = -2; result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento consultarEnvioCuotasOCC(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_CodCli" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_CodOCC" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_FecVig" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_NumCuo" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Monto" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Coment" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_Result" ,DbType.Int32 ,ParameterDirection.Output)
												   };

                arrParam[0].Value = rpt.CLI_ID;
                arrParam[1].Value = rpt.COD_OCC;//numeros contables (84,1143)
                arrParam[2].Value = rpt.FEC_ENV_CUO_ACT2;
                arrParam[3].Value = rpt.OPC_ESTADO; //numeros internos (0,4)
                arrParam[4].Value = rpt.MON_FIN_INI2;
                arrParam[5].Value = rpt.OBS;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_OCC_MASIVOS + ".sp_insert_occ";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_result = obRequest.Parameters[6];
                result.respuesta = _p_result.Value;
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento consultarCuentaCliente(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CLI_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.CLI_ID.ToInteger();

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_CUENTA";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_Codigo_Cliente = obRequest.Parameters[1];

                result.CLI_CUE = _p_Codigo_Cliente.Value;
                result.respuesta = 0;

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento Obtener_Par_NroCuenta(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output)
                                                   };
                //arrParam[0].Value = rpt.CLI_ID.ToInteger();

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_PAR_CUENTA";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_Numero_Cuenta = obRequest.Parameters[0];
                result.NUM_CTA = _p_Numero_Cuenta.Value;
                result.respuesta = 0;
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
                result.respuesta = 1;

            }

            return result;
        }

        public clbeFinanciamiento Consulta_Existe_Monto(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_AJUSN_ID_FINAN" ,DbType.Int32 ,ParameterDirection.Input), 
                                                    new DAABRequest.Parameter("P_RESULT",DbType.Int32 ,ParameterDirection.Output) 
                                                   };
                arrParam[0].Value = rpt.FIN_ID;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELECT_EXISTE_MONTO";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_Id_Finan = obRequest.Parameters[1];
                //result.FIN_ID = _p_Id_Finan.Value;
                result.respuesta = _p_Id_Finan.Value;
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
                result.respuesta = 1;

            }

            return result;
        }

        public clbeFinanciamiento Obtiene_Par_Tipo_OCC(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_OCC",DbType.Int16 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.TIP_PRO.ToInteger();

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_FINAN_PAR_OCC";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_Numero_OCC = obRequest.Parameters[1];
                result.COD_OCC = _p_Numero_OCC.Value;
                result.respuesta = 0;
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
                result.respuesta = 1;

            }

            return result;
        }


        public clbeFinanciamiento Obtiene_CuotasPagadas(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_customer_id" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_fecha" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_num_fac_pag"  ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("p_cod_err" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("p_desc_err" ,DbType.String, 5000, ParameterDirection.Output)
                                                   };

                arrParam[0].Value = rpt.CLI_ID;
                arrParam[1].Value = rpt.FEC_REG;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = "TIM.sp_obt_nrofact_pag";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_Tot_CuotasPagadas = obRequest.Parameters[2]; 
                dynamic _p_COD_ERROR = obRequest.Parameters[3];
                dynamic _p_MSG_ERROR = obRequest.Parameters[4];

                result.CUO_CAN_ACT = _p_Tot_CuotasPagadas.Value;
                result.Codmsg = Convert.ToString(_p_COD_ERROR.Value);
                result.msgError = _p_MSG_ERROR.Value;
                result.respuesta = 0;

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
                result.respuesta = 1;

            }

            return result;
        }

        public clbeFinanciamiento Consulta_Existe_Lineas(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            result = new clbeFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUSTOMER_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_COD_ERR" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_DES_ERR" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_RESULTADO" ,DbType.Int32 ,ParameterDirection.Output),
												   };

                arrParam[0].Value = rpt.CLI_ID;
                
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO +".SIOPT_SELECT_ESTADO_LINEA";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                dynamic _p_COD_ERR = obRequest.Parameters[1];
                dynamic _p_result = obRequest.Parameters[3];
                

                result.respuesta = _p_result.Value;
                result.Codmsg = Convert.ToString(_p_COD_ERR.Value);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento(); result.msgError = ex.Message.ToString();
            }

            return result;
        }





    }
}



