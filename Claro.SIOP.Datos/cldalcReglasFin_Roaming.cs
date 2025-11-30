using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using Claro.SIOP.DAAB;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcReglasFin_Roaming
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcReglasFin_Roaming));
        private static readonly ILog objlog4net = LogManager.GetLogger(typeof(cldalcReglasFin_Roaming));

          
        //si va 
        public clbeReglasFin_Roaming registrarReglasFin_Roaming(clbeReglasFin_Roaming rpt)
        {
            clbeReglasFin_Roaming result = null;
            if (rpt == null)
                return result;
            result = new clbeReglasFin_Roaming();
            try
            {
                DAABRequest.Parameter[] arrParam = {                                                  											    
                                                    new DAABRequest.Parameter("KI_ALTERNATIVA",DbType.String,25,ParameterDirection.Input), 												   													
						                            new DAABRequest.Parameter("KI_PRIORIDAD",DbType.Int16,ParameterDirection.Input), 																								
                                                    new DAABRequest.Parameter("KI_ESTADO",DbType.String,1,ParameterDirection.Input), 												   
                                                    new DAABRequest.Parameter("KI_USUARIO",DbType.String,20,ParameterDirection.Input)
                                                    };
                arrParam[0].Value = rpt.Alternativa;
                arrParam[1].Value = rpt.Prioridad;
                arrParam[2].Value = rpt.Estado;                
                arrParam[3].Value = rpt.Usuario;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_INSERTA_REGLASFIN_ROA('" + rpt.Alternativa + "'," + rpt.Prioridad + ",'" + rpt.Estado + "','" + rpt.Usuario + "')";
                
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0; 
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
               objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFin_Roaming();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }
        
        //si va
        public clbeReglasFin_Roaming actualizaReglasFin_Roaming(clbeReglasFin_Roaming rpt)
        {
            clbeReglasFin_Roaming result = null;
            if (rpt == null)
                return result;
            result = new clbeReglasFin_Roaming();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("KI_IDREGLAS",DbType.Int16,ParameterDirection.Input), 												    
                                                    new DAABRequest.Parameter("KI_ALTERNATIVA",DbType.String,25,ParameterDirection.Input), 												   													
						                            new DAABRequest.Parameter("KI_PRIORIDAD",DbType.Int16,ParameterDirection.Input), 																								
                                                    new DAABRequest.Parameter("KI_ESTADO",DbType.String,1,ParameterDirection.Input), 												   
                                                    new DAABRequest.Parameter("KI_USUARIO",DbType.String,20,ParameterDirection.Input)
                                                    };
                arrParam[0].Value = rpt.IdReglasFin_Roaming;
                arrParam[1].Value = rpt.Alternativa;
                arrParam[2].Value = rpt.Prioridad;
                arrParam[3].Value = rpt.Estado;
                arrParam[4].Value = rpt.Usuario;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_REGLASFIN_ROA(" + rpt.IdReglasFin_Roaming + ",'" + rpt.Alternativa + "'," + rpt.Prioridad + ",'" + rpt.Estado + "','" + rpt.Usuario + "')";

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFin_Roaming();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }
        
        //si va
        public void ActualizarReglasFin_Roaming(Int32 vIdRegla, string vServicios, string vTipo_Cli, Int32 vMonto_Min_Finan, Int32 vMax_Cuotas, Int32 vCuota_Min_Inicial, Int32 vCosto_Finan, string vRegla, string vUsuario, ref Int32 lIntCod, ref String lStrMsg)
        {
            lIntCod = 0;
            lStrMsg = "";
            int i = 0;

            clbeReglasFin_Roaming result = null;
          

            result = new clbeReglasFin_Roaming();

            DAABRequest.Parameter[] lArrParam = {	
												    new DAABRequest.Parameter("KI_ID_REGLASFIN_ROAMING",DbType.Int32,ParameterDirection.Input),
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
                objlog4net.Error(new StringBuilder("[DatosReglasFin_Roaming:ActualizarReglasFin_Roaming()] Actualizar datos en la tabla BIPT_REGLASFin_Roaming: ")
               .Append(" Exception: ").Append(lStrMsg).ToString());
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

        }

        //si va
        public void EliminarReglasFin_Roaming(Int32 vIdRegla, ref Int32 lIntCod, ref String lStrMsg)
        {
            lIntCod = 0;
            lStrMsg = "";
            int i = 0;

            DAABRequest.Parameter[] lArrParam = {	
												    new DAABRequest.Parameter("KI_ID_REGLASFIN_ROAMING",DbType.Int32,ParameterDirection.Input),																																					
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
            obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_BORRA_REGLASFIN_ROA(" + lArrParam[0].Value + ")"; 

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
                objlog4net.Error(new StringBuilder("[DatosReglasFin_Roaming:EliminarReglasFin_Roaming()] Eliminar datos en la tabla BIPT_REGLASFin_Roaming: ")
               .Append(" Exception: ").Append(lStrMsg).ToString());
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

        }
        
        //si va
        public List<clbeReglasFin_Roaming> consultarReglas(ref clbeReglasFin_Roaming rpt)
        {
            List<clbeReglasFin_Roaming> result = null;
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
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_LISTA_REGLASFIN_ROA";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _IDREGLASFIN_ROAMING= dr.GetOrdinal("IDREGLASFIN_ROAMING");
                    int _ALTERNATIVA = dr.GetOrdinal("ALTERNATIVA");
                    int _PRIORIDAD = dr.GetOrdinal("PRIORIDAD");
                    int _ESTADO = dr.GetOrdinal("ESTADO");
                    int _USUARIO = dr.GetOrdinal("USUARIO_INGRESO");
                    result = new List<clbeReglasFin_Roaming>();
                    while (dr.Read())
                    {
                        clbeReglasFin_Roaming entidad = new clbeReglasFin_Roaming();
                        if (!(dr.IsDBNull(_IDREGLASFIN_ROAMING)))
                            entidad.IdReglasFin_Roaming = dr.GetValue(_IDREGLASFIN_ROAMING).ToInteger();                        
                        if (!(dr.IsDBNull(_ALTERNATIVA)))
                            entidad.Alternativa = dr.GetString(_ALTERNATIVA);
                        if (!(dr.IsDBNull(_PRIORIDAD)))
                            entidad.Prioridad = dr.GetInt32(_PRIORIDAD);
                        if (!(dr.IsDBNull(_ESTADO)))
                            entidad.Estado = dr.GetString(_ESTADO);
                        if (!(dr.IsDBNull(_USUARIO)))
                            entidad.Usuario = dr.GetString(_USUARIO);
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
 

    


