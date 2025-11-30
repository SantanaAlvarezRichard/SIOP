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
    public class cldalcReglasFin_DecisionDet
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcReglasFin_DecisionDet));
        private static readonly ILog objlog4net = LogManager.GetLogger(typeof(cldalcReglasFin_DecisionDet));

        //si va
        public clbeReglasFin_DecisionDet actualizaReglasFin_DecisionDet(clbeReglasFin_DecisionDet rpt)
        {
            clbeReglasFin_DecisionDet result = null;
            if (rpt == null)
                return result;
            result = new clbeReglasFin_DecisionDet();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_IDREGLASFIN_DECISIONDET",DbType.Int16,ParameterDirection.Input), 												    
                                                    new DAABRequest.Parameter("P_POS_INI",DbType.String,25,ParameterDirection.Input), 												   													
						                            new DAABRequest.Parameter("P_POS_FIN",DbType.Int16,ParameterDirection.Input), 																								
                                                    new DAABRequest.Parameter("P_DESCUENTO",DbType.Int16,ParameterDirection.Input), 																								
                                                    new DAABRequest.Parameter("P_MAX_CUOTAS",DbType.Int16,ParameterDirection.Input),
 												    new DAABRequest.Parameter("P_CUOTA_MIN_INICIAL",DbType.Int16,ParameterDirection.Input), 																								                                                   
                                                    new DAABRequest.Parameter("P_USUARIO",DbType.String,20,ParameterDirection.Input)
                                                    };

                arrParam[0].Value = rpt.IdReglasFin_DecisionDet;
                arrParam[1].Value = rpt.Pos_ini;
                arrParam[2].Value = rpt.Pos_fin;
                arrParam[3].Value = rpt.Descuento;
                arrParam[4].Value = rpt.Max_cuotas;
                arrParam[5].Value = rpt.Cuota_min_inicial;
                arrParam[6].Value = rpt.Usuario;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_ACTUALIZA_RFIN_DEC_D";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                result.respuesta = 0; 
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                objlog4net.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFin_DecisionDet();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }
        
        /*********************////////////////
        //si va
        public void registrarReglasFin_DecisionDet2(Int32 vPos_Ini, Int32 vPos_Fin, Int32 vDescuento, Int32 vMax_Cuotas, Int32 vMonto_Min_Inicial, string vUsuario, Int32 vIdReglasFin_Decisiondet, Int32 vOpcion, ref Int32 lIntCod, ref String lStrMsg, ref Int32 lIntRes)
        {
            /////////////////////////
            ////////////////////////////////        
            lIntCod = 0;
            lStrMsg = "";
            lIntRes = 0;
            int i = 0;
            DAABRequest.Parameter[] lArrParam = {	new DAABRequest.Parameter("P_POS_INI",DbType.Int32,ParameterDirection.Input), 												   
													new DAABRequest.Parameter("P_POS_FIN",DbType.Int32,ParameterDirection.Input),						
													new DAABRequest.Parameter("P_DESCUENTO",DbType.Int32,ParameterDirection.Input), 											         	
                                                    new DAABRequest.Parameter("P_MAX_CUOTAS",DbType.Int32,ParameterDirection.Input), 											         	
                                                    new DAABRequest.Parameter("P_CUOTA_MIN_INICIAL",DbType.Int32,ParameterDirection.Input), 											         	
													new DAABRequest.Parameter("P_USUARIO",DbType.String,25,ParameterDirection.Input),													
                                                    new DAABRequest.Parameter("P_IDREGLASFIN_ROAMINGDET",DbType.Int32,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_OPCION",DbType.Int32,ParameterDirection.Input),
													new DAABRequest.Parameter("P_COD_ERR",DbType.Int32,ParameterDirection.Output),							   
													new DAABRequest.Parameter("P_DES_ERR",DbType.String,200,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_RESULTADO",DbType.Int32,ParameterDirection.Output)};
            for (i = 0; i < lArrParam.Length; i++)
                lArrParam[i].Value = DBNull.Value;
            i = 0; if (vPos_Ini >= 0) lArrParam[i].Value = vPos_Ini;
            ++i; if (vPos_Fin >= 0) lArrParam[i].Value = vPos_Fin;
            ++i; if (vDescuento >= 0) lArrParam[i].Value = vDescuento;
            ++i; if (vMax_Cuotas >= 0) lArrParam[i].Value = vMax_Cuotas;
            ++i; if (vMonto_Min_Inicial >= 0) lArrParam[i].Value = vMonto_Min_Inicial;
            ++i; if (vUsuario != "") lArrParam[i].Value = vUsuario;
            ++i; if (vIdReglasFin_Decisiondet >= 0) lArrParam[i].Value = vIdReglasFin_Decisiondet;
            ++i; if (vOpcion >= 0) lArrParam[i].Value = vOpcion;
            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_BUSCA_REGLASFIN_DEC"; 
            obRequest.Parameters.AddRange(lArrParam);
            obRequest.Factory.ExecuteNonQuery(ref obRequest);
            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
                lIntCod = Int32.Parse(((IDbDataParameter)obRequest.Parameters[9]).Value.ToString());
                lIntRes= Int32.Parse(((IDbDataParameter)obRequest.Parameters[9]).Value.ToString());
                lStrMsg = ((IDbDataParameter)obRequest.Parameters[10]).Value.ToString();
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
                try
                {
                    ////////////////////graba 
                    DAABRequest.Parameter[] lArrParam2 = {	
                                                    new DAABRequest.Parameter("P_POS_INI",DbType.Int32,ParameterDirection.Input), 												   
													new DAABRequest.Parameter("P_POS_FIN",DbType.Int32,ParameterDirection.Input),						
													new DAABRequest.Parameter("P_DESCUENTO",DbType.Int32,ParameterDirection.Input), 											         	
                                                    new DAABRequest.Parameter("P_MAX_CUOTAS",DbType.Int32,ParameterDirection.Input), 											         	
                                                    new DAABRequest.Parameter("P_CUOTA_MIN_INICIAL",DbType.Int32,ParameterDirection.Input), 											         	
													new DAABRequest.Parameter("P_USUARIO",DbType.String,25,ParameterDirection.Input),													
                                                    new DAABRequest.Parameter("P_IDREGLASFIN_DECISIONDET",DbType.Int32,ParameterDirection.Input)
                                                    };
                    for (i = 0; i < lArrParam2.Length; i++)
                        lArrParam2[i].Value = DBNull.Value;
                    i = 0; if (vPos_Ini >= 0) lArrParam2[i].Value = vPos_Ini;                     
                    ++i; if (vPos_Fin >= 0) lArrParam2[i].Value = vPos_Fin;
                    ++i; if (vDescuento >= 0) lArrParam2[i].Value = vDescuento;
                    ++i; if (vMax_Cuotas >= 0) lArrParam2[i].Value = vMax_Cuotas;
                    ++i; if (vMonto_Min_Inicial >= 0) lArrParam2[i].Value = vMonto_Min_Inicial;
                    ++i; if (vUsuario != "") lArrParam2[i].Value = vUsuario;
                    ++i; if (vIdReglasFin_Decisiondet >= 0) lArrParam2[i].Value = vIdReglasFin_Decisiondet;          
                    ///////////////////////////////////////
                    cldalcSIOPDatos obj2 = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                    DAABRequest obRequest2 = obj.CreaRequest();
                    obRequest2.CommandType = CommandType.StoredProcedure;
                    obRequest2.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_INSERTA_REGLASFIN_DEC"; //(" + rpt.Mes_ini + "," + rpt.Mes_fin + "," + rpt.Peso + ",'" + rpt.Estado + "','" + rpt.Usuario + "'," + rpt.IdReglasFin_Roaming + ")";
                    obRequest2.Parameters.AddRange(lArrParam2);
                    obRequest2.Factory.ExecuteNonQuery(ref obRequest2);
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
                    obRequest.Parameters.Clear();
                    obRequest.Factory.Dispose();
                }
            }
        }
        

        ////////////////////
        //si va
        public List<clbeReglasFin_DecisionDet> consultarReglasDec()
        {
            List<clbeReglasFin_DecisionDet> result = null;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_LISTA_REGLASFIN_DEC";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr2 = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _IDREGLASFIN_DECISIONDET = dr2.GetOrdinal("IDREGLASFIN_DECISIONDET");
                    int _POS_INI = dr2.GetOrdinal("POS_INI");
                    int _POS_FIN = dr2.GetOrdinal("POS_FIN");
                    int _DESCUENTO = dr2.GetOrdinal("DESCUENTO");
                    int _MAX_CUOTAS = dr2.GetOrdinal("MAX_CUOTAS");
                    int _CUOTA_MIN_INICIAL = dr2.GetOrdinal("CUOTA_MIN_INICIAL");
                    result = new List<clbeReglasFin_DecisionDet>();
                    while (dr2.Read())
                    {
                        clbeReglasFin_DecisionDet entidad = new clbeReglasFin_DecisionDet();
                        if (!(dr2.IsDBNull(_IDREGLASFIN_DECISIONDET)))
                            entidad.IdReglasFin_DecisionDet = dr2.GetValue(_IDREGLASFIN_DECISIONDET).ToInteger();
                        if (!(dr2.IsDBNull(_POS_INI)))
                            entidad.Pos_ini = dr2.GetInt32(_POS_INI);
                        if (!(dr2.IsDBNull(_POS_FIN)))
                            entidad.Pos_fin = dr2.GetInt32(_POS_FIN);
                        if (!(dr2.IsDBNull(_DESCUENTO)))
                            entidad.Descuento = dr2.GetInt32(_DESCUENTO);
                        if (!(dr2.IsDBNull(_MAX_CUOTAS)))
                            entidad.Max_cuotas= dr2.GetInt32(_MAX_CUOTAS);
                        if (!(dr2.IsDBNull(_CUOTA_MIN_INICIAL)))
                            entidad.Cuota_min_inicial = dr2.GetInt32(_CUOTA_MIN_INICIAL);

                        result.Add(entidad);

                    }

                    dr2.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(ex.Message.ToString()));
            }

            return result;
        }
        
        ////////////////////
       
    }

}
