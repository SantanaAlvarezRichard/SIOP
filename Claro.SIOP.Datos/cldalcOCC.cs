using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using log4net;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using System.Data;
using System.Configuration;

namespace Claro.SIOP.Datos
{
    public class cldalcOCC
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcOCC));

        public clbeOCC consultarCliente(clbeOCC rpt)
        {
            clbeOCC result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_custcode" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_dn_num" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("sqlError" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("p_cursor" ,DbType.Object,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.Cuenta;
                arrParam[1].Value = rpt.Periodo;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SIAC_CONSULTAS + ".sp_datos_clien";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oNombre = dr.GetOrdinal("NOMBRE");
                    int oApellidos = dr.GetOrdinal("APELLIDOS");
                    int oCuenta = dr.GetOrdinal("CUENTA");
                    int oCustomer_Id = dr.GetOrdinal("CUSTOMER_ID");
                    int oRazonSocial = dr.GetOrdinal("RAZON_SOCIAL");
                    
                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];
                    result = new clbeOCC();

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);
                        result.Cuenta = oValues[oCuenta].ToString();
                        result.Razon_social = oValues[oRazonSocial].ToString();
                        result.Apellidos = oValues[oApellidos].ToString();
                        result.Nombres = oValues[oNombre].ToString();
                        result.Customerid = long.Parse(oValues[oCustomer_Id].ToString());
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.CadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }
            return result;
        }

        public List<clbeOCC> consultarOccxCuenta(clbeOCC rpt)
        {
            List<clbeOCC> result = null;
            if (rpt == null)
                return result;
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_cuenta" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_periodo" ,DbType.String ,ParameterDirection.Input),
												    new DAABRequest.Parameter("p_cursor" ,DbType.Object,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.Cuenta;
                arrParam[1].Value = rpt.Periodo;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SIAC_CONSULTAS + ".sp_get_occ_x_cliente";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oCuenta = dr.GetOrdinal("CUENTA");
                    int oRazonSocial = dr.GetOrdinal("RAZON_SOCIAL");
                    int oNroOCC = dr.GetOrdinal("NRO_OCC");
                    int oFactSelec = dr.GetOrdinal("FACT_SELECCIONADA");
                    int oPeriodo = dr.GetOrdinal("PERIODOS");
                    int oImporte = dr.GetOrdinal("IMPORTE");
                    int oNombreOCC = dr.GetOrdinal("NOMBRE_OCC");
                    int oComentario = dr.GetOrdinal("COMENTARIO");
                    int oFIngreso = dr.GetOrdinal("FECHA_INGRESO");
                    int oCtaContable = dr.GetOrdinal("CUENTA_CONTABLE");
                    int oFValidez = dr.GetOrdinal("FECHA_VALIDEZ");

                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];
                    result = new List<clbeOCC>();

                    while (dr.Read())
                    {
                        clbeOCC occ = new clbeOCC();
                        dr.GetValues(oValues);
                        occ.Cuenta = oValues[oCuenta].ToString();
                        occ.Razon_social = oValues[oRazonSocial].ToString();
                        occ.Nro_occ = int.Parse(oValues[oNroOCC].ToString());
                        occ.Fac_seleccion = oValues[oFactSelec].ToString();
                        occ.Periodo = int.Parse(oValues[oPeriodo].ToString());
                        occ.Importe = oValues[oImporte].ToString();
                        occ.Nombre_occ = oValues[oNombreOCC].ToString();
                        occ.Comentario = oValues[oComentario].ToString();
                        occ.Fecha_ingreso = oValues[oFIngreso].ToString();
                        occ.Cta_contable = oValues[oCtaContable].ToString();
                        occ.Fecha_validez = oValues[oFValidez].ToString();
                        //INICIO INICIATIVA-556
                        if (occ.Periodo == 0)
                        {
                            occ.facturada = ConfigurationManager.AppSettings["Esfacturada"];
                        }
                        else
                        {
                            occ.facturada = ConfigurationManager.AppSettings["Nofacturada"];
                        }
                        //FIN INICIATIVA-556
                        result.Add(occ);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.CadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public void AnularOCC(ref clbeOCC rpt)
        {
            
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_cuenta" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_num_occ" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_motivo" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_result" ,DbType.Int32  ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.Cuenta;
                arrParam[1].Value = rpt.Nro_occ;
                arrParam[2].Value = rpt.Motivo_anulacion;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SIAC_TRX + ".SP_UPDATE_PERIODO";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteReader(ref obRequest);
                dynamic rpta = obRequest.Parameters[3];
                rpt.Respuesta = rpta.Value;
                if (rpt.Respuesta==-2) //Resultado devuelto por el SP
                {
                    rpt.Respuesta = 0;
                    rpt.Resultado_operacion = "La OCC no puede ser anulada, ya que se encuentra facturada.";    
                }
                if (rpt.Respuesta == -1) //Resultado devuelto por el SP
                {
                    rpt.Respuesta = 0;
                    rpt.Resultado_operacion = "Error de anulaciòn debido a base de datos.";
                }
                rpt.Resultado_operacion = "Anulaciòn realizada con èxito.";
                
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.CadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.Respuesta = -3;
                rpt.Resultado_operacion = ex.Message;
                
            }
        }

        public clbeOCC InsertarOCCAnulada(clbeOCC rpt)
        {
            clbeOCC result = null;
            if (rpt == null)
                return result;

            result = new clbeOCC();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_CUENTA"            ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_RAZON_SOCIAL"           ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_NRO_OCC"       ,DbType.Int16 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FAC_SELECCION"               ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_PERIODO"           ,DbType.Int16 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_IMPORTE"          ,DbType.Double  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_NOMBRE_OCC"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_COMENTARIO"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FECHA_INGRESO"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CTA_CONTABLE"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FECHA_VALIDEZ"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_MOTIVO_ANULACION"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_USUARIO"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_APLICATIVO"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ESTADO"   ,DbType.Int16  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_DESESTADO"   ,DbType.String  ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_RESULTADO"            ,DbType.Int16  ,ParameterDirection.Output),
                                                    };


                arrParam[0].Value = rpt.Cuenta;
                arrParam[1].Value = rpt.Razon_social;
                arrParam[2].Value = rpt.Nro_occ;
                arrParam[3].Value = rpt.Fac_seleccion;
                arrParam[4].Value = rpt.Periodo;
                arrParam[5].Value = rpt.Importe;
                arrParam[6].Value = rpt.Nombre_occ;
                arrParam[7].Value = rpt.Comentario;
                arrParam[8].Value = rpt.Fecha_ingreso;
                arrParam[9].Value = rpt.Cta_contable;
                arrParam[10].Value = rpt.Fecha_validez;
                arrParam[11].Value = rpt.Motivo_anulacion;
                arrParam[12].Value = rpt.Usuario;
                arrParam[13].Value = rpt.Aplicativo;
                arrParam[14].Value = rpt.Respuesta;
                arrParam[15].Value = rpt.Resultado_operacion;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_ANULACION_OCC + ".SP_INSERTAR_CTRL_ANULACION";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[16];
                result.Respuesta = Convert.ToInt32(_p_resultado.Value);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.CadenaLog4Net, " | ", ex.Message.ToString()));
                result.Resultado_operacion = ex.Message;
            }
            return result;
        }

        public List<clbeOCC> listarOccAnuladasSIOP(clbeOCC rpt)
        {
            List<clbeOCC> result = null;
            if (rpt == null)
                return result;
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUENTA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ESTADO" ,DbType.String ,ParameterDirection.Input),
												    new DAABRequest.Parameter("CUR_REP" ,DbType.Object,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.Cuenta;
                arrParam[1].Value = rpt.Estado;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_ANULACION_OCC + ".SP_LISTAR_OCC_ANULADAS";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oIdRegistro = dr.GetOrdinal("SIOPTN_IDREG");
                    int oCuenta = dr.GetOrdinal("SIOPTV_CUENTA");
                    int oRazonSocial = dr.GetOrdinal("SIOPTV_RAZSOCIAL");
                    int oNroOCC = dr.GetOrdinal("SIOPTN_NROOCC");
                    int oFactSelec = dr.GetOrdinal("SIOPTV_FSELECCIO");
                    int oPeriodo = dr.GetOrdinal("SIOPTN_PERIODO");
                    int oImporte = dr.GetOrdinal("SIOPTN_IMPORTE");
                    int oNombreOCC = dr.GetOrdinal("SIOPTV_NOMBREOCC");
                    int oComentario = dr.GetOrdinal("SIOPTV_COMENTARIO");
                    int oFIngreso = dr.GetOrdinal("SIOPTV_FINGRESO");
                    int oCtaContable = dr.GetOrdinal("SIOPTV_CTACONTABLE");
                    int oFValidez = dr.GetOrdinal("SIOPTV_FVALIDEZ");
                    int oMensaje = dr.GetOrdinal("SIOPTV_MENSAJE");
                    int oUsuario = dr.GetOrdinal("SIOPTV_USUARIO");
                    int oFCreacion = dr.GetOrdinal("SIOPTV_FCREACION");
                    int oAplicativo = dr.GetOrdinal("SIOPTV_APLICATIVO");

                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];
                    result = new List<clbeOCC>();

                    while (dr.Read())
                    {
                        clbeOCC occ = new clbeOCC();
                        dr.GetValues(oValues);
                        occ.Cod_Registro = long.Parse(oValues[oIdRegistro].ToString());
                        occ.Cuenta = oValues[oCuenta].ToString();
                        occ.Razon_social = oValues[oRazonSocial].ToString();
                        occ.Nro_occ = int.Parse(oValues[oNroOCC].ToString());
                        occ.Fac_seleccion = oValues[oFactSelec].ToString();
                        occ.Periodo = int.Parse(oValues[oPeriodo].ToString());
                        occ.Importe = oValues[oImporte].ToString();
                        occ.Nombre_occ = oValues[oNombreOCC].ToString();
                        occ.Comentario = oValues[oComentario].ToString();
                        occ.Fecha_ingreso = oValues[oFIngreso].ToString();
                        occ.Cta_contable = oValues[oCtaContable].ToString();
                        occ.Fecha_validez = oValues[oFValidez].ToString();
                        occ.Motivo_anulacion = oValues[oMensaje].ToString();
                        occ.Usuario = oValues[oUsuario].ToString();
                        occ.Fecha_proceso = oValues[oFCreacion].ToString();
                        occ.Aplicativo = oValues[oAplicativo].ToString();
                        result.Add(occ);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.CadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
    }
}
