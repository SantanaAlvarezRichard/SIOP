using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Claro.SIOP.DAAB;
using Claro.SIOP.Entidades;
using Oracle.DataAccess;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcReglasFinanciamiento
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcReglasFinanciamiento));
        private static readonly ILog objlog4net = LogManager.GetLogger(typeof(cldalcReglasFinanciamiento));

        //si va
        public clbeReglasFinanciamiento registrarReglasFinanciamiento(clbeReglasFinanciamiento rpt)
        {
            clbeReglasFinanciamiento result = null;
            if (rpt == null)
                return result;
            result = new clbeReglasFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = { 
                                                    new DAABRequest.Parameter("P_SERVICIOS",DbType.String,25,ParameterDirection.Input), 												   
													new DAABRequest.Parameter("P_TIPO_CLI",DbType.String,25,ParameterDirection.Input),
						                            new DAABRequest.Parameter("P_MONTO_MIN_FINAN",DbType.Int16,ParameterDirection.Input), 											
													new DAABRequest.Parameter("P_MAX_CUOTAS",DbType.Int16,ParameterDirection.Input), 											
													new DAABRequest.Parameter("P_CUOTA_MIN_INICIAL",DbType.Int16,ParameterDirection.Input), 											
                                                    new DAABRequest.Parameter("P_REGLA",DbType.String,1,ParameterDirection.Input), 												   
                                                    new DAABRequest.Parameter("P_USUARIO",DbType.String,20,ParameterDirection.Input)
                                                    };

                arrParam[0].Value = rpt.Servicios;
                arrParam[1].Value = rpt.Tipo_cli;
                arrParam[2].Value = rpt.Monto_min_finan;
                arrParam[3].Value = rpt.Max_cuotas;
                arrParam[4].Value = rpt.Cuota_min_inicial;
                arrParam[5].Value = rpt.Regla;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_INSERTA_REGLASFIN"; 
                
                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0; 
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
               objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }
        
        //si va
        public clbeReglasFinanciamiento actualizaReglasFinanciamiento(clbeReglasFinanciamiento rpt)
        {
            clbeReglasFinanciamiento result = null;
            if (rpt == null)
                return result;
            result = new clbeReglasFinanciamiento();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_IDREGLASFINANCIAMIENTO",DbType.Int16,ParameterDirection.Input), 												    
                                                    new DAABRequest.Parameter("P_SERVICIOS",DbType.String,25,ParameterDirection.Input), 												   
													new DAABRequest.Parameter("P_TIPO_CLI",DbType.String,25,ParameterDirection.Input),
						                            new DAABRequest.Parameter("P_MONTO_MIN_FINAN",DbType.Int16,ParameterDirection.Input),
 											        new DAABRequest.Parameter("P_MONTO_MAX_FINAN",DbType.Int16,ParameterDirection.Input),
													new DAABRequest.Parameter("P_MAX_CUOTAS",DbType.Int16,ParameterDirection.Input), 											
													new DAABRequest.Parameter("P_CUOTA_MIN_INICIAL",DbType.Int16,ParameterDirection.Input), 											
                                                    new DAABRequest.Parameter("P_REGLA",DbType.String,1,ParameterDirection.Input),
 												    new DAABRequest.Parameter("P_ESTADO_FINAN",DbType.String,25,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_USUARIO",DbType.String,20,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ESTADO",DbType.String,1,ParameterDirection.Input)
                                                   };

                arrParam[0].Value = rpt.IdReglasFinanciamiento;
                arrParam[1].Value = rpt.Servicios;
                arrParam[2].Value = rpt.Tipo_cli;
                arrParam[3].Value = rpt.Monto_min_finan;
                arrParam[4].Value = rpt.Monto_max_finan;
                arrParam[5].Value = rpt.Max_cuotas;
                arrParam[6].Value = rpt.Cuota_min_inicial;
                arrParam[7].Value = rpt.Regla;
                arrParam[8].Value = rpt.Estado_servicios_deseado;
                arrParam[9].Value = rpt.Usuario;
                arrParam[10].Value = rpt.Estado;
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_REGLASFIN"; 

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0; 
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }

        //si va
        public void ActualizarReglasFinanciamiento(Int32 vIdRegla, string vServicios, string vTipo_Cli, Int32 vMonto_Min_Finan, Int32 vMax_Cuotas, Int32 vCuota_Min_Inicial, Int32 vCosto_Finan, string vRegla, string vUsuario, ref Int32 lIntCod, ref String lStrMsg)
        {
            lIntCod = 0;
            lStrMsg = "";
            int i = 0;

            clbeReglasFinanciamiento result = null;

            result = new clbeReglasFinanciamiento();

            DAABRequest.Parameter[] lArrParam = {	
												    new DAABRequest.Parameter("KI_ID_REGLASFINANCIAMIENTO",DbType.Int32,ParameterDirection.Input),
													new DAABRequest.Parameter("KI_SERVICIOS",DbType.String,50,ParameterDirection.Input), 												   
													new DAABRequest.Parameter("KI_TIPO_CLI",DbType.String,50,ParameterDirection.Input),
						                            new DAABRequest.Parameter("KI_MONTO_MIN_FINAN",DbType.Int32,ParameterDirection.Input), 											
													new DAABRequest.Parameter("KI_MAX_CUOTAS",DbType.Int32,ParameterDirection.Input), 											
													new DAABRequest.Parameter("KI_CUOTA_MIN_INICIAL",DbType.Int32,ParameterDirection.Input), 											
                                                    new DAABRequest.Parameter("KI_COSTO_FINAN",DbType.Int32,ParameterDirection.Input), 											
                                                    new DAABRequest.Parameter("KI_REGLA",DbType.String,1,ParameterDirection.Input), 												   
                                                    new DAABRequest.Parameter("KI_USUARIO",DbType.String,20,ParameterDirection.Input),													
													new DAABRequest.Parameter("KO_CODRESP",DbType.Int32,ParameterDirection.Output),							   
													new DAABRequest.Parameter("KO_MSJRESP",DbType.String,200,ParameterDirection.Output)
												};

            for (i = 0; i < lArrParam.Length; i++)
                lArrParam[i].Value = DBNull.Value;

            i = 0; if (vIdRegla > 0) lArrParam[i].Value = vIdRegla;
            ++i; if (vServicios != "") lArrParam[i].Value = vServicios;
            ++i; if (vTipo_Cli != "") lArrParam[i].Value = vTipo_Cli;
            ++i; if (vMonto_Min_Finan >= 0) lArrParam[i].Value = vMonto_Min_Finan;
            ++i; if (vMax_Cuotas >= 0) lArrParam[i].Value = vMax_Cuotas;
            ++i; if (vCuota_Min_Inicial >= 0) lArrParam[i].Value = vCuota_Min_Inicial;
            ++i; if (vCosto_Finan >= 0) lArrParam[i].Value = vCosto_Finan;
            ++i; if (vRegla != "") lArrParam[i].Value = vRegla;
            ++i; if (vUsuario != "") lArrParam[i].Value = vUsuario;
            /////''''''''''''''''''
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;  
            obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA(" + vIdRegla + ",'" + vServicios + "','" + vTipo_Cli + "'," + vMonto_Min_Finan + "," + vMax_Cuotas + "," + vCuota_Min_Inicial + "," + vCosto_Finan + ",'" + vRegla + "','" + vUsuario + "')";
            obRequest.Factory.ExecuteNonQuery(ref obRequest);
            result.respuesta = 0;
            /////''''''''''''''''''
            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                lIntCod = Int32.Parse(((IDbDataParameter)obRequest.Parameters[5]).Value.ToString());
                lStrMsg = ((IDbDataParameter)obRequest.Parameters[6]).Value.ToString();
            }
            catch (Exception e)
            {
                lIntCod = -1;
                lStrMsg = e.ToString();
                objlog4net.Error(new StringBuilder("[DatosReglasFinanciamiento:ActualizarReglasFinanciamiento()] Actualizar datos en la tabla BIPT_REGLASFINANCIAMIENTO: ")
               .Append(" Exception: ").Append(lStrMsg).ToString());
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

        }

        //si va
        public void EliminarReglasFinanciamiento(Int32 vIdRegla, ref Int32 lIntCod, ref String lStrMsg)
        {
            lIntCod = 0;
            lStrMsg = "";
            int i = 0;

            DAABRequest.Parameter[] lArrParam = {	
												    new DAABRequest.Parameter("KI_ID_REGLASFINANCIAMIENTO",DbType.Int32,ParameterDirection.Input),																																					
													new DAABRequest.Parameter("KO_CODRESP",DbType.Int32,ParameterDirection.Output),							   
													new DAABRequest.Parameter("KO_MSJRESP",DbType.String,200,ParameterDirection.Output)
												};
            for (i = 0; i < lArrParam.Length; i++)
                lArrParam[i].Value = DBNull.Value;
            i = 0; if (vIdRegla > 0) lArrParam[i].Value = vIdRegla;
            DAABRequest obRequest = null;
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_BORRA_REGLASFIN(" + lArrParam[0].Value + ")"; 

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

            }
            catch (Exception e)
            {
                lIntCod = -1;
                lStrMsg = e.ToString();
                objlog4net.Error(new StringBuilder("[DatosReglasFinanciamiento:EliminarReglasFinanciamiento()] Eliminar datos en la tabla BIPT_REGLASFINANCIAMIENTO: ")
               .Append(" Exception: ").Append(lStrMsg).ToString());
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

        }
        
        //si va
        public List<clbeReglasFinanciamiento> consultarReglas(ref clbeReglasFinanciamiento rpt)
        {
            List<clbeReglasFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_ESTADO" ,DbType.String ,ParameterDirection.Input),                                                 
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.Estado;               

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_LISTA_REGLASFIN";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _IDREGLASFINANCIAMIENTO = dr.GetOrdinal("IDREGLASFINANCIAMIENTO");
                    int _SERVICIOS = dr.GetOrdinal("SERVICIOS");
                    int _ESTADO_SERVICIOS_DESEADO = dr.GetOrdinal("ESTADO_SERVICIOS_DESEADO");
                    int _MONTO_MIN_FINAN = dr.GetOrdinal("MONTO_MIN_FINAN");
                    int _MONTO_MAX_FINAN = dr.GetOrdinal("MONTO_MAX_FINAN");
                    int _MAX_CUOTAS = dr.GetOrdinal("MAX_CUOTAS");
                    int _CUOTA_MIN_INICIAL = dr.GetOrdinal("CUOTA_MIN_INICIAL");
                    int _REGLA = dr.GetOrdinal("REGLA");
                    int _ESTADO = dr.GetOrdinal("ESTADO");
                    result = new List<clbeReglasFinanciamiento>();
                    while (dr.Read())
                    {
                        clbeReglasFinanciamiento entidad = new clbeReglasFinanciamiento();
                        if (!(dr.IsDBNull(_IDREGLASFINANCIAMIENTO)))
                            entidad.IdReglasFinanciamiento = dr.GetValue(_IDREGLASFINANCIAMIENTO).ToInteger();
                        if (!(dr.IsDBNull(_SERVICIOS)))
                            entidad.Servicios = dr.GetValue(_SERVICIOS).ToString();
                        if (!(dr.IsDBNull(_ESTADO_SERVICIOS_DESEADO)))
                            entidad.Estado_servicios_deseado = dr.GetValue(_ESTADO_SERVICIOS_DESEADO).ToString();
                        if (!(dr.IsDBNull(_MONTO_MIN_FINAN)))
                            entidad.Monto_min_finan = Convert.ToDouble(dr.GetValue(_MONTO_MIN_FINAN));
                        if (!(dr.IsDBNull(_MONTO_MAX_FINAN)))
                            entidad.Monto_max_finan = Convert.ToDouble(dr.GetValue(_MONTO_MAX_FINAN));
                        if (!(dr.IsDBNull(_MAX_CUOTAS)))
                            entidad.Max_cuotas = Convert.ToInt32(dr.GetValue(_MAX_CUOTAS));
                        if (!(dr.IsDBNull(_CUOTA_MIN_INICIAL)))
                            entidad.Cuota_min_inicial = dr.GetValue(_CUOTA_MIN_INICIAL).ToInteger();
                     
                        if (!(dr.IsDBNull(_REGLA)))
                            entidad.Regla = dr.GetValue(_REGLA).ToString();

                        if (!(dr.IsDBNull(_ESTADO)))
                            entidad.Estado = dr.GetValue(_ESTADO).ToString();
                   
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
        
    }

}
 

    


