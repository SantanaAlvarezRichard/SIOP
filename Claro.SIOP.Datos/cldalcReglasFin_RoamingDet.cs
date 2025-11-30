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
    public class cldalcReglasFin_RoamingDet

    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcReglasFin_RoamingDet));
        private static readonly ILog objlog4net = LogManager.GetLogger(typeof(cldalcReglasFin_RoamingDet));

        //si va
        public void registrarReglasFin_RoamingDet2(Int32 vMes_Ini, Int32 vMes_Fin, Int32 vPeso, string vUsuario, Int32 vIdReglasFin_Roaming, Int32 vIdReglasFin_Roamingdet, Int32 vOpcion, ref Int32 lIntCod, ref String lStrMsg, ref Int32 lIntRes)
        {
          /////////////////////////
            ////////////////////////////////        
            lIntCod = 0;
            lStrMsg = "";
            int i = 0;
            DAABRequest.Parameter[] lArrParam = {	new DAABRequest.Parameter("P_MES_INI",DbType.Int32,ParameterDirection.Input), 												   
													new DAABRequest.Parameter("P_MES_FIN",DbType.Int32,ParameterDirection.Input),						
													new DAABRequest.Parameter("P_PESO",DbType.Int32,ParameterDirection.Input), 											         	
													new DAABRequest.Parameter("P_USUARIO",DbType.String,25,ParameterDirection.Input),													
                                                    new DAABRequest.Parameter("P_IDREGLASFIN_ROAMING",DbType.Int32,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_IDREGLASFIN_ROAMINGDET",DbType.Int32,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_OPCION",DbType.Int32,ParameterDirection.Input),
													new DAABRequest.Parameter("P_COD_ERR",DbType.Int32,ParameterDirection.Output),							   
													new DAABRequest.Parameter("P_DES_ERR",DbType.String,200,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_RESULTADO",DbType.Int32,ParameterDirection.Output)};
            for (i = 0; i < lArrParam.Length; i++)
                lArrParam[i].Value = DBNull.Value;
            i = 0; if (vMes_Ini >= 0) lArrParam[i].Value = vMes_Ini;
            ++i; if (vMes_Fin >= 0) lArrParam[i].Value = vMes_Fin;
            ++i; if (vPeso >= 0) lArrParam[i].Value = vPeso;        
            ++i; if (vUsuario != "") lArrParam[i].Value = vUsuario;
            ++i; if (vIdReglasFin_Roaming >= 0) lArrParam[i].Value = vIdReglasFin_Roaming;
            ++i; if (vIdReglasFin_Roamingdet >= 0) lArrParam[i].Value = vIdReglasFin_Roamingdet;
            ++i; if (vOpcion >= 0) lArrParam[i].Value = vOpcion; 
            cldalcSIOPDatos obj2 = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest2 = obj2.CreaRequest();
            obRequest2.CommandType = CommandType.StoredProcedure;
            obRequest2.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_BUSCA_REGLASFIN_DET"; 
            obRequest2.Parameters.AddRange(lArrParam);

            obRequest2.Factory.ExecuteNonQuery(ref obRequest2);
            try
            {
                obRequest2.Factory.ExecuteNonQuery(ref obRequest2);
                lIntCod = Int32.Parse(((IDbDataParameter)obRequest2.Parameters[7]).Value.ToString());
                lStrMsg = ((IDbDataParameter)obRequest2.Parameters[8]).Value.ToString();
            }
            catch (Exception e)
            {
                lIntCod = -1;
                lStrMsg = e.ToString();
                objlog4net.Error(new StringBuilder("[DatosProveedor:InsertarProveedor()] Ingresar datos en la tabla BIPT_PROVEEDOR: ")
               .Append(" Exception: ").Append(lStrMsg).ToString());
            }

            if (lIntCod == 0) 
            {
                try {
                ////////////////////graba 
                DAABRequest.Parameter[] lArrParam2 = {	new DAABRequest.Parameter("P_MES_INI",DbType.Int32,ParameterDirection.Input), 												   
													new DAABRequest.Parameter("P_MES_FIN",DbType.Int32,ParameterDirection.Input),						
													new DAABRequest.Parameter("P_PESO",DbType.Int32,ParameterDirection.Input), 	
										         	new DAABRequest.Parameter("P_ESTADO",DbType.String,1,ParameterDirection.Input), 	
													new DAABRequest.Parameter("P_USUARIO",DbType.String,25,ParameterDirection.Input),													
                                                    new DAABRequest.Parameter("P_IDREGLASFIN_ROAMING",DbType.Int32,ParameterDirection.Input)};                                                  
                for (i = 0; i < lArrParam2.Length; i++)
                    lArrParam2[i].Value = DBNull.Value;
                i = 0; if (vMes_Ini >= 0) lArrParam2[i].Value = vMes_Ini;
                ++i; if (vMes_Fin >= 0) lArrParam2[i].Value = vMes_Fin;
                ++i; if (vPeso >= 0) lArrParam2[i].Value = vPeso;
                ++i; lArrParam2[i].Value = "A";
                ++i; if (vUsuario != "") lArrParam2[i].Value = vUsuario;
                ++i; if (vIdReglasFin_Roaming >= 0) lArrParam2[i].Value = vIdReglasFin_Roaming;
                ///////////////////////////////////////
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_INSERTA_REGLASFIN_ROA_D"; 
                obRequest.Parameters.AddRange(lArrParam2);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                }
                catch (Exception e)
                {
                    lIntCod = -1;
                    lStrMsg = e.ToString();
                    objlog4net.Error(new StringBuilder("[DatosProveedor:InsertarProveedor()] Ingresar datos en la tabla BIPT_PROVEEDOR: ")
                   .Append(" Exception: ").Append(lStrMsg).ToString());
                }
                finally
                {
                    obRequest2.Parameters.Clear();
                    obRequest2.Factory.Dispose();
                }
            }
        }

        //si va
        public clbeReglasFin_RoamingDet actualizaReglasFin_RoamingDet(clbeReglasFin_RoamingDet rpt)
        {
            clbeReglasFin_RoamingDet result = null;
            if (rpt == null)
                return result;
            result = new clbeReglasFin_RoamingDet();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("KI_IDREGLASDET",DbType.Int16,ParameterDirection.Input), 												    
                                                    new DAABRequest.Parameter("KI_MESINI",DbType.String,25,ParameterDirection.Input), 												   													
						                            new DAABRequest.Parameter("KI_MESFIN",DbType.Int16,ParameterDirection.Input), 																								
                                                    new DAABRequest.Parameter("KI_PESO",DbType.Int16,ParameterDirection.Input), 																								
                                                    new DAABRequest.Parameter("KI_ESTADO",DbType.String,1,ParameterDirection.Input), 												                                                       
                                                    new DAABRequest.Parameter("KI_USUARIO",DbType.String,20,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("KI_IDREGLAS",DbType.Int16,ParameterDirection.Input)												    
                                                    };

                arrParam[0].Value = rpt.IdReglasFin_RoamingDet;
                arrParam[1].Value = rpt.Mes_ini;
                arrParam[2].Value = rpt.Mes_fin;
                arrParam[3].Value = rpt.Peso;
                arrParam[4].Value = rpt.Estado;
                arrParam[5].Value = rpt.Usuario;
                arrParam[6].Value = rpt.IdReglasFin_Roaming;
                
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_RFIN_ROA_D(" + rpt.IdReglasFin_RoamingDet + "," + rpt.Mes_ini + "," + rpt.Mes_fin + "," + rpt.Peso + ",'" + rpt.Estado + "','" + rpt.Usuario + "'," + rpt.IdReglasFin_Roaming + ")";

                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0; 
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFin_RoamingDet();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }
                
        //si va
        public void EliminarReglasFin_RoamingDet(Int32 vIdRegla, ref Int32 lIntCod, ref String lStrMsg)
        {
            lIntCod = 0;
            lStrMsg = "";
            int i = 0;

            DAABRequest.Parameter[] lArrParam = {	
												    new DAABRequest.Parameter("P_PARAM",DbType.Int32,ParameterDirection.Input),																																					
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
            obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_BORRA_REGLASFIN_ROA_D(" + lArrParam[0].Value + ")";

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
                objlog4net.Error(new StringBuilder("[DatosReglasFin_RoamingDet:EliminarReglasFin_RoamingDet()] Eliminar datos en la tabla BIPT_ReglasFin_RoamingDet: ")
               .Append(" Exception: ").Append(lStrMsg).ToString());
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }

        }
        
        //si va
        public List<clbeReglasFin_RoamingDet> consultarReglas(ref clbeReglasFin_RoamingDet rpt)
        {
            List<clbeReglasFin_RoamingDet> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_IDREGLASFIN_ROAMING" ,DbType.Int32 ,ParameterDirection.Input),                                                 
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.IdReglasFin_Roaming;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_LISTA_REGLASFIN_ROA_D";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _IDREGLASFIN_ROAMINGDET = dr.GetOrdinal("IDREGLASFIN_ROAMINGDET");                             
                    int _MES_INI = dr.GetOrdinal("MES_INI");
                    int _MES_FIN = dr.GetOrdinal("MES_FIN");
                    int _PESO = dr.GetOrdinal("PESO");
                    int _IDREGLASFIN_ROAMING = dr.GetOrdinal("IDREGLASFIN_ROAMING");      
                    result = new List<clbeReglasFin_RoamingDet>();
                    while (dr.Read())
                    {
                        clbeReglasFin_RoamingDet entidad = new clbeReglasFin_RoamingDet();
                        if (!(dr.IsDBNull(_IDREGLASFIN_ROAMINGDET)))
                            entidad.IdReglasFin_RoamingDet = dr.GetValue(_IDREGLASFIN_ROAMINGDET).ToInteger();                        
                        if (!(dr.IsDBNull(_MES_INI)))
                            entidad.Mes_ini = dr.GetInt32(_MES_INI);
                        if (!(dr.IsDBNull(_MES_FIN)))
                            entidad.Mes_fin = dr.GetInt32(_MES_FIN);
                        if (!(dr.IsDBNull(_PESO)))
                            entidad.Peso = dr.GetInt32(_PESO);
                        if (!(dr.IsDBNull(_IDREGLASFIN_ROAMING)))
                            entidad.IdReglasFin_Roaming = dr.GetValue(_IDREGLASFIN_ROAMING).ToInteger();                       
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
