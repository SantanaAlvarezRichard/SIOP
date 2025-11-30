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
    public class cldalcParametro
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcParametro));
        private static readonly ILog objlog4net = LogManager.GetLogger(typeof(cldalcParametro));

        public List<clbeParametro> consultarParametros(ref clbeParametro rpt)
        {

            List<clbeParametro> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_COD_PARAMETRO" ,DbType.Int16 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_COMENTARIO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.COD_PARAMETRO_DET;
                arrParam[1].Value = rpt.DES_COMENTARIO;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LISTA_FINAN_PAR";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    result = new List<clbeParametro>();
                    while (dr.Read())
                    {

                        clbeParametro entidad = new clbeParametro();

                        if (!(dr.IsDBNull(0)))
                            entidad.COD_PARAMETRO_DET = Funciones.CheckInt(dr[0]);
                        
                        if (!(dr.IsDBNull(1)))
                            entidad.DES_PARAMETRO_DET = Funciones.CheckStr(dr[1]);

                        if (!(dr.IsDBNull(2)))
                            entidad.VALOR = Funciones.CheckStr(dr[2]);
                        
                        result.Add(entidad);
                    }

                    dr.Close();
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

        public List<clbeParametro> consultarParametroEstado(ref clbeParametro rpt)
        {

            List<clbeParametro> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_NOM_CRITERIO" ,DbType.String ,50 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.VALOR;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_SELEC_ESTADO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _COD_PARAMETRO_DET = dr.GetOrdinal("COD_PARAMETRO_DET");
                    int _DES_PARAMETRO_DET = dr.GetOrdinal("DES_PARAMETRO_DET");

                    result = new List<clbeParametro>();
                    while (dr.Read())
                    {

                        clbeParametro entidad = new clbeParametro();

                        if (!(dr.IsDBNull(_COD_PARAMETRO_DET)))
                            entidad.COD_PARAMETRO_DET = dr.GetValue(_COD_PARAMETRO_DET).ToInteger();

                        if (!(dr.IsDBNull(_DES_PARAMETRO_DET)))
                            entidad.DES_PARAMETRO_DET = dr.GetValue(_DES_PARAMETRO_DET).ToString();
                                                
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
		
		public clbeParamFinanciamiento actualizaParamFinanciamiento(clbeParamFinanciamiento rpt)
        {
            clbeParamFinanciamiento result = null;
            if (rpt == null)
                return result;
            result = new clbeParamFinanciamiento();
            try
            {
        
                
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_IDPARAMFINANCIAMIENTO",DbType.Int16,ParameterDirection.Input), 												                                                      
                                                    new DAABRequest.Parameter("P_DES_PARAMETRO",DbType.String,ParameterDirection.Input), 		
                                                    new DAABRequest.Parameter("P_VAL_PARAMETRO",DbType.String,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ESTADO",DbType.Int32,ParameterDirection.Input)
                                                    };
                arrParam[0].Value = rpt.IdParamFinanciamiento;
                arrParam[1].Value = rpt.Des_parametro;
                arrParam[2].Value = rpt.Val_parametro;
                arrParam[3].Value = int.Parse(rpt.Estado.ToString());

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_PARAM_FINAN"; //(" + rpt.IdReglasFinanciamiento + ",'" + rpt.Servicios + "','" + rpt.Tipo_cli + "'," + rpt.Monto_min_finan + "," + rpt.Max_cuotas + "," + rpt.Cuota_min_inicial + "," + rpt.Costo_finan + ",'" + rpt.Regla + "','" + rpt.Usuario + "')";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0; //Grabo correctamente=0
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeParamFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }

        public clbeParamFinanciamiento registrarParamFinanciamiento(clbeParamFinanciamiento rpt)
        {
            clbeParamFinanciamiento result = null;
            if (rpt == null)
                return result;
            result = new clbeParamFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {                                                     												                                                      
                                                    new DAABRequest.Parameter("P_DES_PARAMETRO",DbType.String,ParameterDirection.Input), 		
                                                    new DAABRequest.Parameter("P_VAL_PARAMETRO",DbType.String,ParameterDirection.Input)                                                  
                                                    };
                arrParam[0].Value = rpt.Des_parametro;
                arrParam[1].Value = rpt.Val_parametro;
                
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_INSERTA_PARAM_FINAN"; 

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0; //Grabo correctamente=0
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeParamFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }

        /********************************************************************'
                 ‘ Método      : EliminarReglasFinanciamiento
                 ' Propósito   : Eliminar datos en la tabla BIPT_REGLASFINANCIAMIENTO
                 ' Entradas    : vIdRegla
                 ' Se asume    : N/A
                 ' Efectos     : N/A
                 ' Retorno     : lIntCod, lStrMsg
                 ' Notas       : N/A
                 ' Autor       : (CosapiSoft) - Percy Chavez Cordova
                 ' Fecha/Hora de Creación : 11/01/2013- 12:p0 am
                 ' Modificado  : N/A
                 ' Fecha/Hora  : N/A
       '********************************************************************/
        public void EliminarParamFinanciamiento(Int32 vIdRegla, ref Int32 lIntCod, ref String lStrMsg)
        {
            lIntCod = 0;
            lStrMsg = "";
            int i = 0;

            DAABRequest.Parameter[] lArrParam = {	
												    new DAABRequest.Parameter("P_PARAM",DbType.Int32,ParameterDirection.Input)
												};
            for (i = 0; i < lArrParam.Length; i++)
                lArrParam[i].Value = DBNull.Value;
            i = 0; if (vIdRegla > 0) lArrParam[i].Value = vIdRegla;
            DAABRequest obRequest = null;
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_BORRA_PARAM_FINAN(" + lArrParam[0].Value + ")";

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                lIntCod = Int32.Parse(((IDbDataParameter)obRequest.Parameters[1]).Value.ToString());
                lStrMsg = ((IDbDataParameter)obRequest.Parameters[2]).Value.ToString();
            }
            catch (Exception e)
            {
                lIntCod = -1;
                lStrMsg = e.ToString();
                objlog4net.Error(new StringBuilder("[DatosParametro:EliminarParametro()] Eliminar datos en la tabla BIPT_Parametro: ")
               .Append(" Exception: ").Append(lStrMsg).ToString());
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

        }

        public List<clbeParamFinanciamiento> consultarParam(ref clbeParamFinanciamiento rpt)
        {
            List<clbeParamFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_LISTA_PARAM_OAC";
                obRequest.Parameters.AddRange(arrParam);
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _COD_PARAMETRO = dr.GetOrdinal("COD_PARAMETRO");
                    int _DES_PARAMETRO = dr.GetOrdinal("DES_PARAMETRO");
                    int _VAL_PARAMETRO = dr.GetOrdinal("VAL_PARAMETRO");
                    int _ESTADO_PARAMETRO = dr.GetOrdinal("ESTADO");
                    result = new List<clbeParamFinanciamiento>();
                    while (dr.Read())
                    {
                        clbeParamFinanciamiento entidad = new clbeParamFinanciamiento();
                        if (!(dr.IsDBNull(_COD_PARAMETRO)))
                            entidad.Cod_parametro = dr.GetValue(_COD_PARAMETRO).ToInteger();
                        if (!(dr.IsDBNull(_DES_PARAMETRO)))
                            entidad.Des_parametro = dr.GetValue(_DES_PARAMETRO).ToString();
                        if (!(dr.IsDBNull(_VAL_PARAMETRO)))
                            entidad.Val_parametro = dr.GetValue(_VAL_PARAMETRO).ToString();
                        if (!(dr.IsDBNull(_ESTADO_PARAMETRO)))
                        {
                            if (dr.GetValue(_ESTADO_PARAMETRO).ToString().Equals("1"))
                            {
                                entidad.Estado = "A";
                            }
                            else
                            {
                                entidad.Estado = "I";
                            }
   
                        }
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

        //SISREC
        public List<clbeParametro> consultaPaginaModulo(string p_clave_pagina)
        {

            List<clbeParametro> result = null;
            if (p_clave_pagina == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_PAGINA_CLAVE" ,DbType.String ,50 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PO_RESULTADO" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = p_clave_pagina;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_PARAMETROS + ".SP_GET_CONF_MODULO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _NOMBRE_MODULO = dr.GetOrdinal("NOMBRE_MODULO");
                    int _URL_MODULO = dr.GetOrdinal("URL_MODULO");
                    
                    result = new List<clbeParametro>();
                    while (dr.Read())
                    {

                        clbeParametro entidad = new clbeParametro();

                        if (!(dr.IsDBNull(_NOMBRE_MODULO)))
                            entidad.nombre_modulo = dr.GetValue(_NOMBRE_MODULO).ToString();

                        if (!(dr.IsDBNull(_URL_MODULO)))
                            entidad.url_modulo = dr.GetValue(_URL_MODULO).ToString();

                        result.Add(entidad);
                    }

                    dr.Close();
                    
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message.ToString());                
            }

            return result;
        }

    }
}
