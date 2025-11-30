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
    public class cldalcSolicitud
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcSolicitud));

        //PROCESO DE AFILIACION - GCASTILLO

        public DataTable ListarEntidadMoneda(int intEntidad)
        {
            DAABRequest.Parameter[] arrParam ={new DAABRequest.Parameter("s_cod_entidad",DbType.Int32,ParameterDirection.Input),
                                              new DAABRequest.Parameter("c_ref_cusor",DbType.Object,ParameterDirection.Output)};
            int i;
            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            i = 0; arrParam[i].Value = intEntidad;

            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS + ".sp_getall_moneda";
            obRequest.Parameters.AddRange(arrParam);
            try
            {
                DataTable dt = null;
                using (DataSet ds = obRequest.Factory.ExecuteDataset(ref obRequest))
                {
                    if (ds != null) { dt = ds.Tables[0]; }
                }
                return dt;
            }
            catch
            { return null; }
        }

        public void ProcesoAfiliacionDesafiliacion(ref  clbeSolicitud item, string pCadenaLog4Net)
        {


            //bloque inicio

            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_tip_ope", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_tip_afi", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_cliente", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_telefono", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_moneda", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("p_num_cta", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_entidad", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("p_tip_cta", DbType.Int32, ParameterDirection.Input),
												new DAABRequest.Parameter("p_monto_maximo", DbType.Decimal, ParameterDirection.Input),	
			                                    new DAABRequest.Parameter("p_fec_apr", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_fec_exp", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_usuario", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_origen", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("p_coderr", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("p_msgerr", DbType.String, 500,  ParameterDirection.Output)
												
				};





            int i;

            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            i = 0; if (!item.Tipo_Operacion.Equals(string.Empty)) arrParam[i].Value = item.Tipo_Operacion;
            i++; if (!item.Tipo_Afiliacion.Equals(string.Empty)) arrParam[i].Value = item.Tipo_Afiliacion;
            i++; if (!item.Codigo_Cliente.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(item.Codigo_Cliente);
            i++; if (!item.Nro_Telefonico.Equals(string.Empty)) arrParam[i].Value = item.Nro_Telefonico;
            i++; if (!item.Moneda.Equals(string.Empty)) arrParam[i].Value = Convert.ToInt32(item.Moneda);
            i++; if (!item.Numero_Cuenta.Equals(string.Empty)) arrParam[i].Value = item.Numero_Cuenta;
            i++; if (!item.Entidad_Bancaria.Equals(string.Empty)) arrParam[i].Value = Convert.ToInt32(item.Entidad_Bancaria);
            i++; if (!item.Tipo_Cuenta.Equals(string.Empty)) arrParam[i].Value = Convert.ToInt32(item.Tipo_Cuenta);
            i++; if (!item.Monto_Maximo.Equals(string.Empty)) arrParam[i].Value = Convert.ToDecimal(item.Monto_Maximo);
            i++; if (!item.Fecha_Solicitud.Equals(string.Empty)) arrParam[i].Value = item.Fecha_Solicitud;
            i++; if (!item.Fecha_Expiracion.Equals(string.Empty)) arrParam[i].Value = item.Fecha_Expiracion;
            i++; if (!item.Usuario.Equals(string.Empty)) arrParam[i].Value = item.Usuario;
            i++; if (!item.Origen.Equals(string.Empty)) arrParam[i].Value = item.Origen;



            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS + ".sp_inst_sol_afi";
            obRequest.Parameters.AddRange(arrParam);

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);


            }
            catch (Exception ex)
            {

                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ProcesoAfiliacionDesafiliacion() Error: ", ex)));
                //LEntidad = null;
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                //parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];

                item.Observacion = parSalida2.Value.ToString();
                item.CodErr = Convert.ToInt32(parSalida1.Value);


                obRequest.Factory.Dispose();
            }

            //fin

        }

        //FIN DEL BLOQUE

        //PROCESO DE DESAFILIACION - GCASTILLO

        public bool ProcesoDesafiliacion(clbeSolicitud item, string USUARIO_ID, ref string sEstado, ref string rMsg)
        {

            bool salida = false;


            return salida;

        }

        //FIN DEL BLOQUE



        //RETORNO DE ENTIDAD - GCASTILLO


        public List<clbeObjetoGenerico> ListarEntidad(string pTipo, string pCadenaLog4Net)
        {
            List<clbeObjetoGenerico> LEntidad = new List<clbeObjetoGenerico>();


            //if (String.IsNullOrEmpty(pCadenaLog4Net))
            //    return LEntidad;


            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("s_tipo_domiciliacion" ,DbType.String ,ParameterDirection.Input),
												    new DAABRequest.Parameter("c_ref_cusor" ,DbType.Object,ParameterDirection.Output)};

            arrParam[0].Value = pTipo;

            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS + ".sp_getall_entidad";
            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListadoClientes(", pTipo, ")")));


            try
            {

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeObjetoGenerico item = new clbeObjetoGenerico();
                        item.Codigo1 = Funciones.CheckStr(dr["ENTIDAD"]);
                        item.Descripcion1 = Funciones.CheckStr(dr["DESCRIPCION_LARGA"]);

                        LEntidad.Add(item);
                    }



                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarEntidad(", pTipo, ") Error: ", ex)));
                LEntidad = null;
            }

            return LEntidad;
        }



        public List<clbeObjetoGenerico> ListarCiclo(string pCadenaLog4Net)
        {
            List<clbeObjetoGenerico> LCiclo = new List<clbeObjetoGenerico>();


            //if (String.IsNullOrEmpty(pCadenaLog4Net))
            //    return LCiclo;


            DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("c_ref_cusor", DbType.Object, ParameterDirection.Output) };



            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS + ".sp_getall_ciclos";
            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarCiclo()")));


            try
            {

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    while (dr.Read())
                    {
                        clbeObjetoGenerico item = new clbeObjetoGenerico();
                        item.Codigo1 = Funciones.CheckStr(dr["CICLO"]);
                        item.Descripcion1 = Funciones.CheckStr(dr["CICLO"]);

                        LCiclo.Add(item);
                    }



                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarCiclo() Error: ", ex)));
                LCiclo = null;
            }

            return LCiclo;
        }



        public void validarRegistrobyBSCS(ref  clbeSolicitud objSolicitudIN, string pCadenaLog4Net)
        {
            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_tip_ope" ,DbType.String,  ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_tip_afi" ,DbType.String ,ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_cliente" ,DbType.String ,ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_telefono" ,DbType.String ,ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_moneda" ,DbType.Int32 ,ParameterDirection.Input),  
                                                new DAABRequest.Parameter("p_num_cta" ,DbType.String , ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_entidad" ,DbType.Int32 ,ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_tip_cta" ,DbType.Int32 ,ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_monto_maximo" ,DbType.Decimal ,ParameterDirection.Input),
                                                new DAABRequest.Parameter("p_fec_apr" ,DbType.String ,ParameterDirection.Input), 
												new DAABRequest.Parameter("p_coderr" ,DbType.Int32,ParameterDirection.Output),
                                                new DAABRequest.Parameter("p_msgerr" ,DbType.String, 500,ParameterDirection.Output)};




            int i;
            for (i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;


            i = 0; if (!objSolicitudIN.Tipo_Operacion.Equals(string.Empty)) arrParam[i].Value = objSolicitudIN.Tipo_Operacion;
            i++; if (!objSolicitudIN.Tipo_Afiliacion.Equals(string.Empty)) arrParam[i].Value = objSolicitudIN.Tipo_Afiliacion;
            i++; if (!objSolicitudIN.Codigo_Cliente.Equals(string.Empty)) arrParam[i].Value = Convert.ToString(objSolicitudIN.Codigo_Cliente);
            i++; if (!objSolicitudIN.Nro_Telefonico.Equals(string.Empty)) arrParam[i].Value = objSolicitudIN.Nro_Telefonico;
            i++; if (!objSolicitudIN.Moneda.Equals(string.Empty)) arrParam[i].Value = Convert.ToInt32(objSolicitudIN.Moneda);
            i++; if (!objSolicitudIN.Numero_Cuenta.Equals(string.Empty)) arrParam[i].Value = objSolicitudIN.Numero_Cuenta;
            i++; if (!objSolicitudIN.Entidad_Bancaria.Equals(string.Empty)) arrParam[i].Value = Convert.ToInt32(objSolicitudIN.Entidad_Bancaria);
            i++; if (!objSolicitudIN.Tipo_Cuenta.Equals(string.Empty)) arrParam[i].Value = Convert.ToInt32(objSolicitudIN.Tipo_Cuenta);
            i++; if (!objSolicitudIN.Monto_Maximo.Equals(string.Empty)) arrParam[i].Value = Convert.ToDecimal(objSolicitudIN.Monto_Maximo);
            i++; if (!objSolicitudIN.Fecha_Solicitud.Equals(string.Empty)) arrParam[i].Value = objSolicitudIN.Fecha_Solicitud; else arrParam[i].Value = string.Format("{0:dd/MM/yyyy}", DateTime.Now);

            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS + ".sp_valida_sol_afi";
            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobyBSCS()")));


            try
            {

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

            }
            catch (Exception ex)
            {

                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - validarRegistrobyBSCS() Error: ", ex)));


            }
            finally
            {

                IDataParameter parSalida1, parSalida2;
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];

                objSolicitudIN.Observacion = parSalida2.Value.ToString();

                objSolicitudIN.CodErr = Convert.ToInt32(parSalida1.Value);

                if (objSolicitudIN.CodErr == 0)
                {

                    objSolicitudIN.Observacion = "Válido";

                }


                obRequest.Factory.Dispose();

            }



        }


        public List<clbeEstatusAfiliacion> ListarStatusCuenta(int pEntidad, string pFecIni, string pFecFin, char pEstado, string pCiclo, string pCadenaLog4Net)
        {
            List<clbeEstatusAfiliacion> LStatusSolicitud = new List<clbeEstatusAfiliacion>();


            //if (String.IsNullOrEmpty(pCadenaLog4Net))
            //    return LCuentaCorriente;


            DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("i_entidad" ,DbType.Int32 , ParameterDirection.Input),
                                                   new DAABRequest.Parameter("s_fec_ini" ,DbType.String ,ParameterDirection.Input),
                                                   new DAABRequest.Parameter("s_fec_fin" ,DbType.String ,ParameterDirection.Input),
                                                   new DAABRequest.Parameter("s_estado" ,DbType.String ,ParameterDirection.Input),
                                                   new DAABRequest.Parameter("s_ciclo" ,DbType.String ,ParameterDirection.Input),                                       
												    new DAABRequest.Parameter("c_ref_cusor" ,DbType.Object,ParameterDirection.Output)};


            for (int i = 0; i < arrParam.Length; i++)
                arrParam[i].Value = DBNull.Value;

            arrParam[0].Value = pEntidad;
            arrParam[1].Value = pFecIni;
            arrParam[2].Value = pFecFin;
            arrParam[3].Value = pEstado;
            arrParam[4].Value = pCiclo;


            cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
            DAABRequest obRequest = obj.CreaRequest();
            obRequest.CommandType = CommandType.StoredProcedure;
            obRequest.Command = cldalcBSCS.PKG_BSCS_CONSULTAS + ".sp_getall_estatus";
            obRequest.Parameters.AddRange(arrParam);
            log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarStatusCuenta()")));


            try
            {
              //  IDataAdapter da = new OracleDataAdapter(obRequest.Command + ".sp_getall_estatus", new OracleConnection(obRequest.ConnectionString));
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {



                        clbeEstatusAfiliacion item = new clbeEstatusAfiliacion();

                        item.IDCLIENTE = Funciones.CheckStr(dr["IdCliente"]);
                        item.CODIGO = Funciones.CheckStr(dr["codigo"]);
                        item.CICLO = Funciones.CheckStr(dr["ciclo"]);
                        item.NOMBRE_CLIENTE = Funciones.CheckStr(dr["nombre_cliente"]);
                        item.NOMBRE_CONTACTO = Funciones.CheckStr(dr["nombre_contacto"]);
                        item.APELLIDO_CONTACTO = Funciones.CheckStr(dr["apellido_contacto"]);
                        item.DIRECCION = Funciones.CheckStr(dr["direccion"]);
                        item.TELEFONO_CONTACTO1 = Funciones.CheckStr(dr["telefono_contacto1"]);
                        item.TELEFONO_CONTACTO2 = Funciones.CheckStr(dr["telefono_contacto2"]);
                        item.TIPO_CLIENTE = Funciones.CheckStr(dr["tipo_cliente"]);
                        item.FECHA_SOLICITUD = Funciones.CheckStr(dr["fecha_solicitud"]);
                        item.ENTIDAD = Funciones.CheckStr(dr["entidad"]);
                        item.MONEDA = Funciones.CheckStr(dr["moneda"]);
                        item.TIPO_CUENTA = Funciones.CheckStr(dr["tipo_cuenta"]);
                        item.NUMERO_CUENTA = Funciones.CheckStr(dr["numero_cuenta"]);
                        item.NOMBRE_TITULAR = Funciones.CheckStr(dr["nombre_titular"]);
                        item.DNI_TITULAR = Funciones.CheckStr(dr["dni_titular"]);
                        item.FECHA_VENCIMIENTO = Funciones.CheckStr(dr["fecha_vencimiento"]);
                        item.MONTO_MAXIMO = Funciones.CheckStr(dr["monto_maximo"]);
                        item.ESTADO = Funciones.CheckStr(dr["estado"]);
                        item.MOTIVO_RECHAZO = Funciones.CheckStr(dr["motivo_rechazo"]);
                        item.FECHA_RECHAZO = Funciones.CheckStr(dr["fecha_rechazo"]);
                        item.FECHA_APROBADO = Funciones.CheckStr(dr["fecha_aprobado"]);
                        item.SEGMENTO = Funciones.CheckStr(dr["SEGMENTO"]);
                        item.TELEFONO = Funciones.CheckStr(dr["TELEFONO"]);
                        item.FACTURA = Funciones.CheckStr(dr["FACTURA"]);
                        item.DEUDA = Funciones.CheckStr(dr["DEUDA"]);
                        item.CODIGO_CASO = Funciones.CheckStr(dr["CODIGO_CASO"]);
                        item.MONTO_DISPUTA = Funciones.CheckStr(dr["MONTO_DISPUTA"]);
                        item.PUNTO_VENTA = Funciones.CheckStr(dr["punto_venta"]);
                        item.CONSULTOR = Funciones.CheckStr(dr["consultor"]);
                        item.USUARIO = Funciones.CheckStr(dr["USUARIO"]);
                        item.ORIGEN = Funciones.CheckStr(dr["origen"]);


                        LStatusSolicitud.Add(item);

                    }



                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", pCadenaLog4Net, "] - ListarStatusCuenta() Error: ", ex)));
                LStatusSolicitud = null;
            }

            return LStatusSolicitud;
        }

        //FIN DEL BLOQUE



       

    }
}
