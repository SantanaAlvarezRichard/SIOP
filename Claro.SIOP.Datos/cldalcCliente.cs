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
     public class cldalcCliente
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcCliente));

        public clbeCliente consultarClientexCelularEx(clbeCliente rpt)
        {

            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_TELEFONO" ,DbType.String ,ParameterDirection.Input),
												    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.telefono;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_BUSQUEDA_CUSTOMER";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int oCustomerId = dr.GetOrdinal("customer_id");
                    int oName = dr.GetOrdinal("name");
                    int oDcto = dr.GetOrdinal("doc_number");
                    int oNroTlf = dr.GetOrdinal("a_number");
                    int oOpeLoc = dr.GetOrdinal("operador");
                    int oDistrito = dr.GetOrdinal("district");
                    int oProvincia = dr.GetOrdinal("province");
                    int oDepartamento = dr.GetOrdinal("department");
                    int oOperadorId = dr.GetOrdinal("operator_id");


                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];
                    result = new clbeCliente();

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);
                        result.codigo = oValues[oCustomerId].ToString();
                        result.nombres = oValues[oName].ToString();
                        result.numeroDoc = oValues[oDcto].ToString();
                        result.telefono = oValues[oNroTlf].ToString();
                        result.OperadorLdi = oValues[oOpeLoc].ToString();
                        result.distrito = oValues[oDistrito].ToString();
                        result.provincia = oValues[oProvincia].ToString();
                        result.departamento = oValues[oDepartamento].ToString();
                        result.OperadorId = oValues[oOperadorId].ToString();
                    }
                    dr.Close();
                    result.respuesta = 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeCliente consultarRazonSocial(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_custcode" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_razon_social" ,DbType.String ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.codigo;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS705_CONSULTAS_COBRANZA + ".SP_GET_DATOS_CLIENTE";
                obRequest.Parameters.AddRange(arrParam);
               
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_razon_social = obRequest.Parameters[1];

                result.nombres = _p_razon_social.Value;
                result.respuesta = 0;

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente(); result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeCliente consultarClienteCobilling(clbeCliente rpt) 
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_customerid" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_result" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("p_msg" ,DbType.String ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.codigo;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".sp_consulta_cliente";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_result = obRequest.Parameters[1];
                dynamic _p_msg = obRequest.Parameters[2];

                result.respuesta = Convert.ToInt32(_p_result.Value);
                result.nombres = Convert.ToString(_p_msg.Value);
                
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente(); result.msgError = ex.Message.ToString();
            }

            return result; 
        }

        public clbeCliente consultarGetCustomerxCustCode(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_FLAG" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_VALOR" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output)
												   };
                arrParam[0].Value = rpt.flag;
                arrParam[1].Value = rpt.codigo;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_GET_CUSTCODE_CUSTOMER";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_result = obRequest.Parameters[2];

                result.codigo = _p_result.Value;
                result.respuesta = 0;

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente(); result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeCliente> consultarDatosCliente(ref clbeCliente rpt)
        {

            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUSTCODE" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_DN_NUM" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("SQLERROR" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_CURSOR" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.numeroCuenta;
                arrParam[1].Value = rpt.telefono;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SIAC_CONSULTAS + ".SP_DATOS_CLIEN";

                obRequest.Parameters.AddRange(arrParam);
                dynamic _p_msg = obRequest.Parameters[2];
                rpt.msgError = Convert.ToString(_p_msg.Value);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _CUENTA = dr.GetOrdinal("CUENTA");
                    int _CUSTOMER_ID = dr.GetOrdinal("CUSTOMER_ID");
                    int _RAZON_SOCIAL = dr.GetOrdinal("RAZON_SOCIAL");

                    int _NOMBRE = dr.GetOrdinal("NOMBRE");
                    int _APELLIDOS = dr.GetOrdinal("APELLIDOS");

                    int _RUC_DNI = dr.GetOrdinal("RUC_DNI");
                    int _TIPO_CLIENTE = dr.GetOrdinal("TIPO_CLIENTE");
                    int _SEGMENTO = dr.GetOrdinal("SEGMENTO");
                    int _LIMITE_CREDITO = dr.GetOrdinal("LIMITE_CREDITO");
                    int _CICLO_FAC = dr.GetOrdinal("CICLO_FAC");
                    int _DIRECCION_FAC = dr.GetOrdinal("DIRECCION_FAC");
                    int _DISTRITO_FAC = dr.GetOrdinal("DISTRITO_FAC");
                    int _DEPARTAMENTO_FAC = dr.GetOrdinal("DEPARTAMENTO_FAC");
                    int _STATUS_CUENTA = dr.GetOrdinal("STATUS_CUENTA");


                    result = new List<clbeCliente>();

                    while (dr.Read())
                    {

                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_CUENTA)))
                            entidad.numeroCuenta = dr.GetValue(_CUENTA).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_CUSTOMER_ID)))
                            entidad.codigo = dr.GetValue(_CUSTOMER_ID).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_RAZON_SOCIAL)))
                            entidad.razonSocial = dr.GetValue(_RAZON_SOCIAL).ToString();
                        else
                            entidad.razonSocial = dr.GetValue(_NOMBRE).ToString() + " " + dr.GetValue(_APELLIDOS).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_RUC_DNI)))
                            entidad.dniTitular = dr.GetValue(_RUC_DNI).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_TIPO_CLIENTE)))
                            entidad.tipoCliente = dr.GetValue(_TIPO_CLIENTE).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SEGMENTO)))
                            entidad.segmento = dr.GetValue(_SEGMENTO).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_LIMITE_CREDITO)))
                            entidad.limiteCredito = dr.GetValue(_LIMITE_CREDITO).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_CICLO_FAC)))
                            entidad.cicloFacturacion = dr.GetValue(_CICLO_FAC).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_DIRECCION_FAC)))
                            entidad.direccion = dr.GetValue(_DIRECCION_FAC).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_DISTRITO_FAC)))
                            entidad.distrito = dr.GetValue(_DISTRITO_FAC).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_DEPARTAMENTO_FAC)))
                            entidad.departamento = dr.GetValue(_DEPARTAMENTO_FAC).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_STATUS_CUENTA)))
                            entidad.status = dr.GetValue(_STATUS_CUENTA).ToString();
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

        public List<clbeCliente> consultarNomxCliente(ref clbeCliente rpt)
        {

            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_flag" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_nombre" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_apellido" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_razon" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_cursor" ,DbType.Object,ParameterDirection.Output)
                                                   };

                arrParam[0].Value = rpt.flag;
                arrParam[1].Value = rpt.nombres;
                arrParam[2].Value = rpt.apellidos;
                arrParam[3].Value = rpt.razonSocial;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SIAC_CONSULTAS + ".SP_NOM_CLIEN";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _NOMBRE = dr.GetOrdinal("NOMBRE");
                    int _APELLIDOS = dr.GetOrdinal("APELLIDOS");
                    int _CUENTA = dr.GetOrdinal("CUENTA");
                    int _RAZON_SOCIAL = dr.GetOrdinal("RAZON_SOCIAL");
                    int _STATUS_CUENTA = dr.GetOrdinal("STATUS_CUENTA");
                    int _CUSTOMER_ID = dr.GetOrdinal("CUSTOMER_ID");
                    //int _TIPO_CLIENTE = dr.GetOrdinal("TIPO_CLIENTE");

                    result = new List<clbeCliente>();

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_NOMBRE)))
                            entidad.nombres = dr.GetValue(_NOMBRE).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_APELLIDOS)))
                            entidad.apellidos = dr.GetValue(_APELLIDOS).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_CUENTA)))
                            entidad.numeroCuenta = dr.GetValue(_CUENTA).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_RAZON_SOCIAL)))
                            entidad.razonSocial = dr.GetValue(_RAZON_SOCIAL).ToString();// dr.GetValue(_NOMBRE).ToString() + " " + dr.GetValue(_APELLIDOS).ToString(); //dr.GetValue(_RAZON_SOCIAL).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_STATUS_CUENTA)))
                            entidad.status = dr.GetValue(_STATUS_CUENTA).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_CUSTOMER_ID)))
                            entidad.codigo = dr.GetValue(_CUSTOMER_ID).ToString();
                        /*******************************************************************/
                        //if (!(dr.IsDBNull(_TIPO_CLIENTE)))
                        entidad.tipoCliente = " "; // dr.GetValue(_TIPO_CLIENTE).ToString();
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

        public List<clbeCliente> consultardocIdentidadxCliente(ref clbeCliente rpt)
        {

            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("p_dni" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_cursor" ,DbType.Object,ParameterDirection.Output)
                                                   };

                arrParam[0].Value = rpt.dniTitular;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_SIAC_CONSULTAS + ".SP_DNI_CLIEN";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _DNI = dr.GetOrdinal("DNI");
                    int _CODIGO = dr.GetOrdinal("CODIGO");
                    int _TIPO_CLIENTE = dr.GetOrdinal("TIPO_CLIENTE");
                    int _NOMBRE = dr.GetOrdinal("NOMBRE");
                    int _APELLIDOS = dr.GetOrdinal("APELLIDOS");
                    int _RAZON_SOCIAL = dr.GetOrdinal("RAZON_SOCIAL");
                    int _REP_LEGAL = dr.GetOrdinal("REP_LEGAL");
                    int _STATUS_CUENTA = dr.GetOrdinal("STATUS_CUENTA");
                    int _CUSTOMER_ID = dr.GetOrdinal("CUSTOMER_ID");

                    result = new List<clbeCliente>();

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_DNI)))
                            entidad.dniTitular = dr.GetValue(_DNI).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_CODIGO)))
                            entidad.numeroCuenta = dr.GetValue(_CODIGO).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_TIPO_CLIENTE)))
                            entidad.tipoCliente = dr.GetValue(_TIPO_CLIENTE).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_NOMBRE)))
                            entidad.nombres = dr.GetValue(_NOMBRE).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_APELLIDOS)))
                            entidad.apellidos = dr.GetValue(_APELLIDOS).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_RAZON_SOCIAL)))
                            entidad.razonSocial = dr.GetValue(_RAZON_SOCIAL).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_REP_LEGAL)))
                            //entidad.R = dr.GetValue(_REP_LEGAL).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_STATUS_CUENTA)))
                            entidad.status = dr.GetValue(_STATUS_CUENTA).ToString();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_CUSTOMER_ID)))
                            entidad.codigo = dr.GetValue(_CUSTOMER_ID).ToString();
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

    }
}
