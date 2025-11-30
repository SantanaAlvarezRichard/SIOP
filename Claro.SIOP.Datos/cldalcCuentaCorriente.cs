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
    public class cldalcCuentaCorriente
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcCuentaCorriente));

        #region "private"

        private static void estadoCuentaLdiFacturas(List<clbeCuentaCorriente> result, IDataReader dr)
        {
            int _DETALLE = dr.GetOrdinal("DETALLE");
            int _CLARO_BILL_ID = dr.GetOrdinal("CLARO_BILL_ID");
            int _LDI_BILL_ID = dr.GetOrdinal("LDI_BILL_ID");
            int _LDI_BILL_ID_1 = dr.GetOrdinal("LDI_BILL_ID_1");
            int _OPERATOR_SHORT = dr.GetOrdinal("OPERATOR_SHORT");
            int _REGISTRY_DATE = dr.GetOrdinal("REGISTRY_DATE");
            int _EMITTED_DATE = dr.GetOrdinal("EMITTED_DATE");
            int _MATURITY_DATE = dr.GetOrdinal("MATURITY_DATE");
            int _BILL_TOTAL = dr.GetOrdinal("BILL_TOTAL");
            int _IMPORTE_PEND = dr.GetOrdinal("IMPORTE_PEND");
            int _TRANSFERIDO = dr.GetOrdinal("STATUS");
            int _MONTO_NOEXIGIBLE = dr.GetOrdinal("MONTO_NOEXIGIBLE");

            while (dr.Read())
            {
                clbeCuentaCorriente entidad = new clbeCuentaCorriente();

                if (!(dr.IsDBNull(_DETALLE)))
                    entidad.detalle = dr.GetValue(_DETALLE).ToString();
                if (!(dr.IsDBNull(_CLARO_BILL_ID)))
                    entidad.nroFacturaClaro = dr.GetValue(_CLARO_BILL_ID).ToString();
                if (!(dr.IsDBNull(_LDI_BILL_ID)))
                    entidad.nroFacturaExternaLdi = dr.GetValue(_LDI_BILL_ID).ToString();
                if (!(dr.IsDBNull(_OPERATOR_SHORT)))
                    entidad.OperadorLdi = dr.GetValue(_OPERATOR_SHORT).ToString();
                if (!(dr.IsDBNull(_REGISTRY_DATE)))
                    entidad.fechaRegistro = dr.GetValue(_REGISTRY_DATE).ToString();
                if (!(dr.IsDBNull(_EMITTED_DATE)))
                    entidad.fechaEmision = dr.GetDateTime(_EMITTED_DATE).ToShortDateString();
                if (!(dr.IsDBNull(_MATURITY_DATE)))
                    entidad.fechaVencimiento = dr.GetDateTime(_MATURITY_DATE).ToShortDateString();
                if (!(dr.IsDBNull(_BILL_TOTAL)))
                    entidad.montoFacturado = dr.GetValue(_BILL_TOTAL).ToDecimal();
                if (!(dr.IsDBNull(_IMPORTE_PEND)))
                    entidad.importePendiente = dr.GetValue(_IMPORTE_PEND).ToDecimal();
                if (!(dr.IsDBNull(_TRANSFERIDO)))
                    entidad.transferido = dr.GetValue(_TRANSFERIDO).ToString();
                if (!(dr.IsDBNull(_MONTO_NOEXIGIBLE)))
                    entidad.montoNoExigible = dr.GetValue(_MONTO_NOEXIGIBLE).ToDecimal();

                result.Add(entidad);
            }
        }

        private static void estadoCuentaLdiPagos(List<clbeCuentaCorriente> result, IDataReader dr)
        {


            int _PAGO = dr.GetOrdinal("PAGO");
            int _CLARO_BILL_ID = dr.GetOrdinal("CLARO_BILL_ID");
            int _LDI_BILL_ID = dr.GetOrdinal("LDI_BILL_ID");
            int _PAYMENT_ID = dr.GetOrdinal("PAYMENT_ID");
            int _OPERADOR_SHORT = dr.GetOrdinal("OPERATOR_SHORT");
            int _REGISTRY_DATE = dr.GetOrdinal("REGISTRY_DATE");
            int _PAYMENT_DATE = dr.GetOrdinal("PAYMENT_DATE");
            int _BANK_DESC = dr.GetOrdinal("BANK_DESC");
            int _EMITTED_DATE = dr.GetOrdinal("EMITTED_DATE");
            int _MATURITY_DATE = dr.GetOrdinal("MATURITY_DATE");
            int _BILL_TOTAL = dr.GetOrdinal("BILL_TOTAL");
            int _IMPORTEPENDIENTE = 12;
            int _TRANSFERIDO = 14;

            while (dr.Read())
            {
                clbeCuentaCorriente entidad = new clbeCuentaCorriente();

                if (!(dr.IsDBNull(_PAGO)))
                    entidad.detalle = dr.GetString(_PAGO);

                if (!(dr.IsDBNull(_CLARO_BILL_ID)))
                    entidad.nroFacturaClaro = dr.GetString(_CLARO_BILL_ID);

                if (!(dr.IsDBNull(_LDI_BILL_ID)))
                    entidad.nroFacturaExternaLdi = dr.GetString(_LDI_BILL_ID);

                if (!(dr.IsDBNull(_PAYMENT_ID)))
                    entidad.nroReciboOld = dr.GetString(_PAYMENT_ID);

                if (!(dr.IsDBNull(_OPERADOR_SHORT)))
                    entidad.OperadorLdi = dr.GetString(_OPERADOR_SHORT);

                if (!(dr.IsDBNull(_REGISTRY_DATE)))
                    entidad.fechaRegistro = dr.GetDateTime(_REGISTRY_DATE).ToShortDateString();

                if (!(dr.IsDBNull(_PAYMENT_DATE)))
                    entidad.fechaPago = dr.GetValue(_PAYMENT_DATE).ToString();

                if (!(dr.IsDBNull(_BANK_DESC)))
                    entidad.nombreBanco = dr.GetValue(_BANK_DESC).ToString();

                if (!(dr.IsDBNull(_EMITTED_DATE)))
                    entidad.fechaEmision = dr.GetDateTime(_EMITTED_DATE).ToShortDateString();

                if (!(dr.IsDBNull(_MATURITY_DATE)))
                    entidad.fechaVencimiento = dr.GetDateTime(_MATURITY_DATE).ToShortDateString();
                
                if (!(dr.IsDBNull(_BILL_TOTAL)))
                    entidad.importePago = dr.GetDecimal(_BILL_TOTAL);

                if (!(dr.IsDBNull(_IMPORTEPENDIENTE)))
                    entidad.importePendiente = dr.GetDecimal(_IMPORTEPENDIENTE);

                if (!(dr.IsDBNull(_TRANSFERIDO)))
                    entidad.transferido = dr.GetString(_TRANSFERIDO);

                result.Add(entidad);
            }
        }
                
        #endregion

        #region "public"

        public List<clbeCuentaCorriente> consultarEstadoCuentaLdi(ref clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCuentaCorriente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_flag_busq" , DbType.String , ParameterDirection.Input),
                                                    new DAABRequest.Parameter("p_customer_id", DbType.String , ParameterDirection.Input),
												    new DAABRequest.Parameter("p_cursor_sal" ,DbType.Object , ParameterDirection.Output),
                                                    new DAABRequest.Parameter("p_result" ,DbType.String , ParameterDirection.Output),
                                                    new DAABRequest.Parameter("p_msgerr" ,DbType.String , ParameterDirection.Output)};

                arrParam[0].Value = rpt.flag;
                arrParam[1].Value = rpt.numeroCuenta;

                cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcCOBIL.BM_INTERFACE_PKG + ".sp_query_bills_summary";
                obRequest.Parameters.AddRange(arrParam);
               
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    dynamic _result = obRequest.Parameters[3];
                    dynamic _msg = obRequest.Parameters[4];
                    if (_result.Value == "0")
                    {
                        if (rpt.flag == "1") estadoCuentaLdiFacturas(result, dr);
                        if (rpt.flag == "2") estadoCuentaLdiPagos(result, dr);
                        rpt.respuesta = 0;
                    }
                    else 
                    {
                        if (rpt.respuesta != 0)
                            throw new System.Exception(_msg.Value);
                    }             
                    if (dr != null) dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCuentaCorriente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }    

        public List<clbeCliente> consultarConciliacionBancariaOld(ref clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCliente>();
            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_CODIGO_OLD" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_FECHA_INICIAL" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_FECHA_FINAL" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_CUSTOMER_ID" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_CUENTA_CONTABLE" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_CICLO" ,DbType.String ,ParameterDirection.Input),
												                    new DAABRequest.Parameter("P_CURSOR_PAGOS" ,DbType.Object,ParameterDirection.Output),
                                                                    new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output),
                                                                    new DAABRequest.Parameter("P_MSGERR" ,DbType.String ,ParameterDirection.Output)
												                   };

                arrParam[0].Value = rpt.OperadorLdi;
                arrParam[1].Value = rpt.fechaInicio;
                arrParam[2].Value = rpt.fechaFinal;
                arrParam[3].Value = rpt.id;
                arrParam[4].Value = rpt.cuentaContable;
                arrParam[5].Value = rpt.cicloFacturacion;



                cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcCOBIL.BM_INTERFACE_PKG + ".SP_QUERY_BILLS_19XX";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _CARRIER_CODE = dr.GetOrdinal("CARRIER_CODE");
                    int _CUSTOMER_ID = dr.GetOrdinal("CUSTOMER_ID");
                    int _NOMBRE_CLIENTE = dr.GetOrdinal("NOMBRE_CLIENTE");
                    int _PAYMENT_DATE = dr.GetOrdinal("PAYMENT_DATE");
                    int _BILL_TOTAL = dr.GetOrdinal("BILL_TOTAL");
                    int _LDI_BILL_ID = dr.GetOrdinal("LDI_BILL_ID");
                    int _NOMBRE_OPERADOR = dr.GetOrdinal("NOMBRE_OPERADOR");
                    int _BANK_DESC = dr.GetOrdinal("BANK_DESC");
                    //int _BILLINGCYCLE_ID = dr.GetOrdinal("BILLINGCYCLE_ID");
                    int _BILLINGCYCLE_ID = 8;
                    int _TS_ID = dr.GetOrdinal("TS_ID");
                    int _DOC_NUMBER = dr.GetOrdinal("DOC_NUMBER");
                    int _PAY_STATUS = dr.GetOrdinal("PAY_STATUS");
                    int _REGISTRY_DATE = dr.GetOrdinal("REGISTRY_DATE");
                    int _PAYMENT_ID = dr.GetOrdinal("PAYMENT_ID");
                    int _TOTAL_PAY = dr.GetOrdinal("TOTAL_PAY");
                    //int _CUST_ACCOUNT = dr.GetOrdinal("CUST_ACCOUNT");
                    int _CUST_ACCOUNT = 12;
                    int _LEDGER_ACCOUNT = dr.GetOrdinal("LEDGER_ACCOUNT");

                    int _ANNULLED = dr.GetOrdinal("ANNULLED");
                   

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_CARRIER_CODE)))
                            entidad.carrier = dr.GetString(_CARRIER_CODE);
                        if (!(dr.IsDBNull(_CUSTOMER_ID)))
                            entidad.codigo = dr.GetInt32(_CUSTOMER_ID).ToString();
                        if (!(dr.IsDBNull(_NOMBRE_CLIENTE)))
                            entidad.nombres = dr.GetString(_NOMBRE_CLIENTE);
                        if (!(dr.IsDBNull(_PAYMENT_DATE)))
                            entidad.fechaPago = dr.GetDateTime(_PAYMENT_DATE).ToShortDateString();
                        if (!(dr.IsDBNull(_BILL_TOTAL)))
                            entidad.montoTotalDeuda = dr.GetDecimal(_BILL_TOTAL);
                        if (!(dr.IsDBNull(_LDI_BILL_ID)))
                            entidad.nroFacturaExternaLdi = dr.GetString(_LDI_BILL_ID);
                        if (!(dr.IsDBNull(_NOMBRE_OPERADOR)))
                            entidad.nombreOperadorLdi = dr.GetString(_NOMBRE_OPERADOR);
                        if (!(dr.IsDBNull(_BANK_DESC)))
                            entidad.nombreBanco = dr.GetString(_BANK_DESC);
                        if (!(dr.IsDBNull(_BILLINGCYCLE_ID)))
                            entidad.cicloFacturacion = dr.GetValue(_BILLINGCYCLE_ID).ToString();
                        if (!(dr.IsDBNull(_DOC_NUMBER)))
                            entidad.nroReferencia = dr.GetString(_DOC_NUMBER);
                        if (!(dr.IsDBNull(_ANNULLED)))
                            entidad.estado = dr.GetString(_ANNULLED);
                        if (!(dr.IsDBNull(_PAY_STATUS)))
                            entidad.status = dr.GetString(_PAY_STATUS);
                        if (!(dr.IsDBNull(_REGISTRY_DATE)))
                            entidad.fechaRegistro = dr.GetDateTime(_REGISTRY_DATE).ToShortDateString();
                        if (!(dr.IsDBNull(_PAYMENT_ID)))
                            entidad.nroReciboOld = dr.GetValue(_PAYMENT_ID).ToString();
                        if (!(dr.IsDBNull(_TOTAL_PAY)))
                            entidad.importePago = dr.GetDecimal(_TOTAL_PAY);
                        if (!(dr.IsDBNull(_LEDGER_ACCOUNT)))
                            entidad.cuentaContable = dr.GetString(_LEDGER_ACCOUNT);
                        if (!(dr.IsDBNull(_CUST_ACCOUNT)))
                            entidad.codigoCuenta = dr.GetString(_CUST_ACCOUNT);
                        if (!(dr.IsDBNull(_TS_ID)))
                            entidad.idTransaccion = dr.GetValue(_TS_ID).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();

                    rpt.respuesta = 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeCliente> consultarPagosOld(ref clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCliente>();
            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_CODIGO_OLD" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_FECHA_INICIAL" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_FECHA_FINAL" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_CUSTOMER_ID" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_CUENTA_CONTABLE" ,DbType.String ,ParameterDirection.Input),
                                                                    new DAABRequest.Parameter("P_CICLO" ,DbType.String ,ParameterDirection.Input),
												                    new DAABRequest.Parameter("P_CURSOR_PAGOS" ,DbType.Object,ParameterDirection.Output),
                                                                    new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output),
                                                                    new DAABRequest.Parameter("P_MSGERR" ,DbType.String ,ParameterDirection.Output)
												                   };

                arrParam[0].Value = rpt.OperadorLdi;
                arrParam[1].Value = rpt.fechaInicio;
                arrParam[2].Value = rpt.fechaFinal;
                arrParam[3].Value = rpt.codigo;
                arrParam[4].Value = rpt.cuentaContable;
                arrParam[5].Value = rpt.cicloFacturacion;

                cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcCOBIL.BM_INTERFACE_PKG + ".SP_QUERY_BILLS_19XX";
                obRequest.Parameters.AddRange(arrParam);
                              
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _CARRIER_CODE = dr.GetOrdinal("CARRIER_CODE");
                    int _CUSTOMER_ID = dr.GetOrdinal("CUSTOMER_ID");
                    int _NOMBRE_CLIENTE = dr.GetOrdinal("NOMBRE_CLIENTE");
                    int _PAYMENT_DATE = dr.GetOrdinal("PAYMENT_DATE");
                    int _BILL_TOTAL = dr.GetOrdinal("BILL_TOTAL");
                    int _LDI_BILL_ID = dr.GetOrdinal("LDI_BILL_ID");
                    int _NOMBRE_OPERADOR = dr.GetOrdinal("NOMBRE_OPERADOR"); 
                    int _BANK_DESC = dr.GetOrdinal("BANK_DESC");
                    //int _BILLINGCYCLE_ID = dr.GetOrdinal("BILLINGCYCLE_ID");
                    int _BILLINGCYCLE_ID = 8;
                    int _DOC_NUMBER = dr.GetOrdinal("DOC_NUMBER");
                    int _TS_ID = dr.GetOrdinal("TS_ID");
                    int _CLARO_BILL_ID = dr.GetOrdinal("CLARO_BILL_ID");
                    //int _CUST_ACCOUNT = dr.GetOrdinal("CUST_ACCOUNT");
                    int _CUST_ACCOUNT = 12;
                    int _TOTAL_PAY = dr.GetOrdinal("TOTAL_PAY");
                    int _PAYMENT_ID = dr.GetOrdinal("PAYMENT_ID");
                    int _ANNULLED = dr.GetOrdinal("ANNULLED");
                    int _PAY_STATUS = dr.GetOrdinal("PAY_STATUS");
                    int _REGISTRY_DATE = dr.GetOrdinal("REGISTRY_DATE");    
        

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_CARRIER_CODE)))
                            entidad.carrier = dr.GetValue(_CARRIER_CODE).ToString();
                        if (!(dr.IsDBNull(_CUSTOMER_ID)))
                            entidad.codigo = dr.GetValue(_CUSTOMER_ID).ToString();
                        if (!(dr.IsDBNull(_NOMBRE_CLIENTE)))
                            entidad.nombres = dr.GetValue(_NOMBRE_CLIENTE).ToString();
                        if (!(dr.IsDBNull(_PAYMENT_DATE)))
                            entidad.fechaPago = dr.GetValue(_PAYMENT_DATE).ToString();
                        if (!(dr.IsDBNull(_BILL_TOTAL)))
                            entidad.montoTotalDeuda = dr.GetDecimal(_BILL_TOTAL);
                        if (!(dr.IsDBNull(_LDI_BILL_ID)))
                            entidad.nroFacturaExternaLdi = dr.GetValue(_LDI_BILL_ID).ToString();
                        if (!(dr.IsDBNull(_NOMBRE_OPERADOR)))
                            entidad.nombreOperadorLdi = dr.GetValue(_NOMBRE_OPERADOR).ToString();
                        if (!(dr.IsDBNull(_BANK_DESC)))
                            entidad.nombreBanco = dr.GetValue(_BANK_DESC).ToString();
                        if (!(dr.IsDBNull(_BILLINGCYCLE_ID)))
                            entidad.cicloFacturacion = dr.GetValue(_BILLINGCYCLE_ID).ToString();
                        if (!(dr.IsDBNull(_TS_ID)))
                            entidad.idTransaccion = dr.GetValue(_TS_ID).ToString();
                        if (!(dr.IsDBNull(_CLARO_BILL_ID)))
                            entidad.nroFacturaClaro = dr.GetValue(_CLARO_BILL_ID).ToString();
                        if (!(dr.IsDBNull(_CUST_ACCOUNT)))
                            entidad.cuentaContable = dr.GetValue(_CUST_ACCOUNT).ToString();
                        if (!(dr.IsDBNull(_TOTAL_PAY)))
                            entidad.importePago = dr.GetDecimal(_TOTAL_PAY);
                        if (!(dr.IsDBNull(_PAYMENT_ID)))
                            entidad.nroReciboOld = dr.GetValue(_PAYMENT_ID).ToString();
                        if (!(dr.IsDBNull(_ANNULLED)))
                            entidad.estado = dr.GetValue(_ANNULLED).ToString();
                        if (!(dr.IsDBNull(_PAY_STATUS)))
                            entidad.status = dr.GetValue(_PAY_STATUS).ToString();
                        if (!(dr.IsDBNull(_REGISTRY_DATE)))
                            entidad.fechaRegistro = dr.GetDateTime(_REGISTRY_DATE).ToShortDateString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();

                    rpt.respuesta = 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeCliente ingresoPagosLdi(clbeCliente rpt)
        {

            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            try
            {
                clDataAccess rpAccess = new clDataAccess();
                result = rpAccess.ingresoPagosLdi(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeCliente anulacionPagosLdi(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            try
            {
                DAABRequest.Parameter[] arrParam = {            new DAABRequest.Parameter("P_CUSTOMER_ID" ,DbType.String ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_CLARO_BILL_ID" ,DbType.String ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_TS_ID" ,DbType.String ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_PAYMENT_ID" ,DbType.String ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_USER" ,DbType.String ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_VALUE" ,DbType.String ,ParameterDirection.Input),
                                                                new DAABRequest.Parameter("P_PAYMENT_ID_OUT" ,DbType.String ,ParameterDirection.Output),
                                                                new DAABRequest.Parameter("P_RESULT" ,DbType.String,ParameterDirection.Output),
                                                                new DAABRequest.Parameter("P_MSGERR" ,DbType.String,ParameterDirection.Output)
                                                    };

                arrParam[0].Value = rpt.codigo; // codigo del cliente
                arrParam[1].Value = rpt.nroFacturaClaro; // factura claro
                arrParam[2].Value = rpt.idTransaccion; // ID transaccion
                arrParam[3].Value = rpt.nroReciboOld; // recibo de pago
                arrParam[4].Value = rpt.usuario; // usuario
                arrParam[5].Value = rpt.importePago; // importe (defaul 0)

                cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcCOBIL.BM_INTERFACE_PKG + ".SP_ANNUL_PAYMENT_19XX";
                obRequest.Parameters.AddRange(arrParam);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _P_PAYMENT_ID_OUT = obRequest.Parameters[6];
                dynamic _P_RESULT = obRequest.Parameters[7];
                dynamic _P_MSGERR = obRequest.Parameters[8];

                result.respuesta = Convert.ToInt32(_P_RESULT.Value);

                if (result.respuesta != 0)
                    result.msgError = Convert.ToString(_P_MSGERR.Value);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeCliente registrarConciliacion(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            try
            {
                DAABRequest.Parameter[] arrParam = {        new DAABRequest.Parameter("P_ACCION" ,DbType.String  ,ParameterDirection.Input),
                                                            new DAABRequest.Parameter("P_FECHA_INI" ,DbType.String ,ParameterDirection.Input),
                                                            new DAABRequest.Parameter("P_FECHA_FIN" ,DbType.String ,ParameterDirection.Input),
                                                            new DAABRequest.Parameter("P_DIAS_APROB" ,DbType.String ,ParameterDirection.Input),
                                                            new DAABRequest.Parameter("P_USUARIO" ,DbType.String ,ParameterDirection.Input),
                                                            new DAABRequest.Parameter("P_CURSOR_APROB" ,DbType.Object,ParameterDirection.Output),
                                                            new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output),
												            new DAABRequest.Parameter("P_MSGERR" ,DbType.String ,ParameterDirection.Output),
												    };


                arrParam[0].Value = 2;
                arrParam[3].Value = rpt.diasAprobacion;
                arrParam[4].Value = rpt.usuario;

                cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcCOBIL.BM_INTERFACE_PKG + ".SP_QUERY_DAILY_SETTLEMENT ";
                obRequest.Parameters.AddRange(arrParam);
                
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _p_resultado = obRequest.Parameters[6];
                dynamic _p_msg = obRequest.Parameters[7];

                result.respuesta = Convert.ToInt32(_p_resultado.Value);

                if (result.respuesta != 0)
                    throw new System.Exception(_p_msg.Value);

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

        public List<clbeCliente> consultarRegistroConciliacion(ref clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {        
                                                                   new DAABRequest.Parameter("P_ACCION" ,DbType.String  ,ParameterDirection.Input),
                                                                   new DAABRequest.Parameter("P_FECHA_INI" ,DbType.String ,ParameterDirection.Input),
                                                                   new DAABRequest.Parameter("P_FECHA_FIN" ,DbType.String ,ParameterDirection.Input),
                                                                   new DAABRequest.Parameter("P_DIAS_APROB" ,DbType.String ,ParameterDirection.Input),
                                                                   new DAABRequest.Parameter("P_USUARIO" ,DbType.String ,ParameterDirection.Input),
                                                                   new DAABRequest.Parameter("P_CURSOR_APROB" ,DbType.Object,ParameterDirection.Output),
                                                                   new DAABRequest.Parameter("P_RESULT" ,DbType.String ,ParameterDirection.Output),
												                   new DAABRequest.Parameter("P_MSGERR" ,DbType.String ,ParameterDirection.Output),
												               };

                arrParam[0].Value = 1;
                arrParam[1].Value = rpt.fechaInicio;
                arrParam[2].Value = rpt.fechaFinal;

                cldalcCOBILDatos obj = new cldalcCOBILDatos(cldalcCOBIL.BD_BDCOBIL);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcCOBIL.BM_INTERFACE_PKG + ".sp_query_daily_settlement";
                obRequest.Parameters.AddRange(arrParam);
               
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _APPROVALDATE = dr.GetOrdinal("APPROVALDATE");
                    int _REGISTRYDATE = dr.GetOrdinal("REGISTRYDATE");
                    int _CONCILIATED_USER = dr.GetOrdinal("CONCILIATED_USER");
                    int _AMOUNT = dr.GetOrdinal("AMOUNT");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_REGISTRYDATE)))
                            entidad.fechaRegistro = dr.GetDateTime(_REGISTRYDATE).ToShortDateString();

                        if (!(dr.IsDBNull(_APPROVALDATE)))
                            entidad.fechaAprobacion = dr.GetDateTime(_APPROVALDATE).ToString();

                        if (!(dr.IsDBNull(_CONCILIATED_USER)))
                            entidad.usuario = dr.GetString(_CONCILIATED_USER);

                        if (!(dr.IsDBNull(_AMOUNT)))
                            entidad.montoTotal = dr.GetDecimal(_AMOUNT);

                        if (!(dr.IsDBNull(4)))
                            entidad.status = dr.GetString(4);

                        result.Add(entidad);

                    }
                    if (dr != null) dr.Close();

                    rpt.respuesta = 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeCliente> consultarEstatusAfiliacion(ref clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("i_entidad" ,DbType.Int16 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("s_fec_ini" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("s_fec_fin" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("s_estado" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("s_ciclo" ,DbType.String ,ParameterDirection.Input),
												    new DAABRequest.Parameter("c_ref_cusor" ,DbType.Object,ParameterDirection.Output)};

                arrParam[0].Value = rpt.nombreBanco;
                arrParam[1].Value = rpt.fechaInicio;
                arrParam[2].Value = rpt.fechaFinal;
                arrParam[3].Value = rpt.estado;
                arrParam[4].Value = rpt.cicloFacturacion;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = string.Concat(cldalcBSCS.PKG_BSCS_CONSULTAS,".sp_getall_estatus");
                obRequest.Parameters.AddRange(arrParam);
              
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _IDCLIENTE = dr.GetOrdinal("IDCLIENTE");
                    int _CODIGO = dr.GetOrdinal("CODIGO");
                    int _CICLO = dr.GetOrdinal("CICLO");
                    int _NOMBRE_CLIENTE = dr.GetOrdinal("NOMBRE_CLIENTE");
                    int _NOMBRE_CONTACTO = dr.GetOrdinal("NOMBRE_CONTACTO");
                    int _APELLIDO_CONTACTO = dr.GetOrdinal("APELLIDO_CONTACTO");
                    int _DIRECCION = dr.GetOrdinal("DIRECCION");
                    int _TELEFONO_CONTACTO1 = dr.GetOrdinal("TELEFONO_CONTACTO1");
                    int _TELEFONO_CONTACTO2 = dr.GetOrdinal("TELEFONO_CONTACTO2");
                    int _TIPO_CLIENTE = dr.GetOrdinal("TIPO_CLIENTE");
                    int _FECHA_SOLICITUD = dr.GetOrdinal("FECHA_SOLICITUD");
                    int _ENTIDAD = dr.GetOrdinal("ENTIDAD");
                    int _MONEDA = dr.GetOrdinal("MONEDA");
                    int _TIPO_CUENTA = dr.GetOrdinal("TIPO_CUENTA");
                    int _NUMERO_CUENTA = dr.GetOrdinal("NUMERO_CUENTA");
                    int _NOMBRE_TITULAR = dr.GetOrdinal("NOMBRE_TITULAR");
                    int _DNI_TITULAR = dr.GetOrdinal("DNI_TITULAR");
                    int _FECHA_VENCIMIENTO = dr.GetOrdinal("FECHA_VENCIMIENTO");
                    int _MONTO_MAXIMO = dr.GetOrdinal("MONTO_MAXIMO");
                    int _ESTADO = dr.GetOrdinal("ESTADO");
                    int _MOTIVO_RECHAZO = dr.GetOrdinal("MOTIVO_RECHAZO");
                    int _FECHA_RECHAZO = dr.GetOrdinal("FECHA_RECHAZO");
                    int _FECHA_APROBADO = dr.GetOrdinal("FECHA_APROBADO");
                    int _SEGMENTO = dr.GetOrdinal("SEGMENTO");
                    int _TELEFONO = dr.GetOrdinal("TELEFONO");
                    int _FACTURA = dr.GetOrdinal("FACTURA");
                    int _DEUDA = dr.GetOrdinal("DEUDA");
                    int _CODIGO_CASO = dr.GetOrdinal("CODIGO_CASO");
                    int _MONTO_DISPUTA = dr.GetOrdinal("MONTO_DISPUTA");
                    int _PUNTO_VENTA = dr.GetOrdinal("PUNTO_VENTA");
                    int _CONSULTOR = dr.GetOrdinal("CONSULTOR");
                    int _USUARIO = dr.GetOrdinal("USUARIO");
                    int _ORIGEN = dr.GetOrdinal("ORIGEN");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_IDCLIENTE)))
                            entidad.id = Convert.ToString(dr.GetInt32(_IDCLIENTE));

                        if (!(dr.IsDBNull(_CODIGO)))
                            entidad.codigo = dr.GetString(_CODIGO);

                        if (!(dr.IsDBNull(_CICLO)))
                            entidad.cicloFacturacion = dr.GetString(_CICLO);

                        if (!(dr.IsDBNull(_NOMBRE_CLIENTE)))
                            entidad.nombres = dr.GetString(_NOMBRE_CLIENTE);

                        if (!(dr.IsDBNull(_NOMBRE_CONTACTO)))
                            entidad.nombresContacto = dr.GetString(_NOMBRE_CONTACTO);

                        if (!(dr.IsDBNull(_APELLIDO_CONTACTO)))
                            entidad.apellidosContacto = dr.GetString(_APELLIDO_CONTACTO);

                        if (!(dr.IsDBNull(_DIRECCION)))
                            entidad.direccion = dr.GetString(_DIRECCION);

                        if (!(dr.IsDBNull(_TELEFONO_CONTACTO1)))
                            entidad.telefono1Contacto = dr.GetString(_TELEFONO_CONTACTO1);

                        if (!(dr.IsDBNull(_TELEFONO_CONTACTO2)))
                            entidad.telefono2Contacto = dr.GetString(_TELEFONO_CONTACTO2);

                        if (!(dr.IsDBNull(_TIPO_CLIENTE)))
                            entidad.tipoCliente = dr.GetString(_TIPO_CLIENTE);

                        if (!(dr.IsDBNull(_FECHA_SOLICITUD)))
                            entidad.fechaSolicitud = dr.GetString(_FECHA_SOLICITUD);

                        if (!(dr.IsDBNull(_ENTIDAD)))
                            entidad.nombreBanco = dr.GetString(_ENTIDAD);

                        if (!(dr.IsDBNull(_MONEDA)))
                            entidad.moneda = dr.GetString(_MONEDA);

                        if (!(dr.IsDBNull(_TIPO_CUENTA)))
                            entidad.tipoCuenta = dr.GetString(_TIPO_CUENTA);

                        if (!(dr.IsDBNull(_NUMERO_CUENTA)))
                            entidad.numeroCuenta = dr.GetString(_NUMERO_CUENTA);

                        if (!(dr.IsDBNull(_NOMBRE_TITULAR)))
                            entidad.nombreTitular = dr.GetString(_NOMBRE_TITULAR);

                        if (!(dr.IsDBNull(_DNI_TITULAR)))
                            entidad.dniTitular = dr.GetString(_DNI_TITULAR);

                        if (!(dr.IsDBNull(_FECHA_VENCIMIENTO)))
                            entidad.fechaVencimiento = dr.GetString(_FECHA_VENCIMIENTO);

                        if (!(dr.IsDBNull(_MONTO_MAXIMO)))
                            entidad.montoFacturado = dr.GetDecimal(_MONTO_MAXIMO);

                        if (!(dr.IsDBNull(_ESTADO)))
                            entidad.estado = dr.GetString(_ESTADO);

                        if (!(dr.IsDBNull(_MOTIVO_RECHAZO)))
                            entidad.motivoRechazo = dr.GetString(_MOTIVO_RECHAZO);

                        if (!(dr.IsDBNull(_FECHA_RECHAZO)))
                            entidad.fechaRechazo = dr.GetString(_FECHA_RECHAZO);
                        
                        if (!(dr.IsDBNull(_FECHA_APROBADO)))
                            entidad.fechaAprobacion = dr.GetString(_FECHA_APROBADO);

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();

                    rpt.respuesta = 0;

                }

            }

            catch (Exception ex)
            {
                log.Error(String.Format(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString())));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeCliente> consultarPostPagoCabezera(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_buscar" , DbType.String , ParameterDirection.Input),
                                                            new DAABRequest.Parameter("p_valor", DbType.String , ParameterDirection.Input),
												            new DAABRequest.Parameter("p_cursor" ,DbType.Object , ParameterDirection.Output)
												           };

                arrParam[0].Value = rpt.flag;
                arrParam[1].Value = rpt.numeroCuenta;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
         
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = string.Concat(cldalcBSCS.PKG_BSCS705_CONSULTAS, ".sp_estado_cuenta_cab");
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _CUSTOMER_ID = dr.GetOrdinal("CUSTOMER_ID");
                    int _CODIGO_CLIENTE = dr.GetOrdinal("CODIGO_CLIENTE");
                    int _CICLO = dr.GetOrdinal("CICLO");
                    int _TIPO_CLIENTE = dr.GetOrdinal("TIPO_CLIENTE");
                    int _NOMBRE = dr.GetOrdinal("NOMBRE");
                    int _PROVINCIA = dr.GetOrdinal("PROVINCIA");
                    int _ACTIVACION = dr.GetOrdinal("ACTIVACION");
                    int _ESTADO = dr.GetOrdinal("ESTADO");
                    int _TIPO_PAGO = dr.GetOrdinal("TIPO_PAGO");
                    int _LIMITE_CREDITO = dr.GetOrdinal("LIMITE_CREDITO");
                    int _CREDIT_SCORE = dr.GetOrdinal("CREDIT_SCORE");
                    int _BALANCE = dr.GetOrdinal("BALANCE");
                    int _A = dr.GetOrdinal("A");
                    int _S = dr.GetOrdinal("S");
                    int _D = dr.GetOrdinal("D");
                    while (dr.Read())
                    {
                        clbeCliente caso = new clbeCliente();

                        if (!(dr.IsDBNull(_CUSTOMER_ID)))
                            caso.numeroCuenta = dr.GetValue(_CUSTOMER_ID).ToString();

                        if (!(dr.IsDBNull(_CODIGO_CLIENTE)))
                            caso.codigo = dr.GetValue(_CODIGO_CLIENTE).ToString();

                        if (!(dr.IsDBNull(_CICLO)))
                            caso.cicloFacturacion = dr.GetValue(_CICLO).ToString();

                        if (!(dr.IsDBNull(_TIPO_CLIENTE)))
                            caso.tipoCliente = dr.GetValue(_TIPO_CLIENTE).ToString();

                        if (!(dr.IsDBNull(_NOMBRE)))
                            caso.nombres = dr.GetValue(_NOMBRE).ToString();

                        if (!(dr.IsDBNull(_PROVINCIA)))
                            caso.provincia = dr.GetValue(_PROVINCIA).ToString();

                        if (!(dr.IsDBNull(_ACTIVACION)))
                            caso.fechaActivacion = dr.GetValue(_ACTIVACION).ToString();

                        if (!(dr.IsDBNull(_ESTADO)))
                            caso.estado = dr.GetValue(_ESTADO).ToString();

                        if (!(dr.IsDBNull(_TIPO_PAGO)))
                            caso.tipoPago = dr.GetValue(_TIPO_PAGO).ToString();

                        if (!(dr.IsDBNull(_LIMITE_CREDITO)))
                            caso.limiteCredito = dr.GetValue(_LIMITE_CREDITO).ToString();

                        if (!(dr.IsDBNull(_CREDIT_SCORE)))
                            caso.creditScore = dr.GetValue(_CREDIT_SCORE).ToString();

                        if (!(dr.IsDBNull(_BALANCE)))
                            caso.balance = dr.GetValue(_BALANCE).ToString();

                        if (!(dr.IsDBNull(_A)))
                            caso.act = dr.GetValue(_A).ToString();

                        if (!(dr.IsDBNull(_S)))
                            caso.susp = dr.GetValue(_S).ToString();

                        if (!(dr.IsDBNull(_D)))
                            caso.desp = dr.GetValue(_D).ToString();

                        result.Add(caso);
                    }

                    if (dr != null) dr.Close();
                }
            }
           

            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeCliente> consultarPostPagoDetalle(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("p_buscar" , DbType.String , ParameterDirection.Input ),
                                                        new DAABRequest.Parameter("p_valor", DbType.String , ParameterDirection.Input ),
												        new DAABRequest.Parameter("p_cursor" ,DbType.Object , ParameterDirection.Output)
												        };

                arrParam[0].Value = rpt.flag;
                arrParam[1].Value = rpt.numeroCuenta;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = string.Concat(cldalcBSCS.PKG_BSCS705_CONSULTAS, ".sp_estado_cuenta_det");
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _tipo = dr.GetOrdinal("tipo");
                    int _documento = dr.GetOrdinal("documento");
                    int _descripcion_pago = dr.GetOrdinal("descripcion_pago");
                    int _fechaPago = dr.GetOrdinal("fecha_registro");
                    int _fecha_emision = dr.GetOrdinal("fecha_emision");
                    int _fecha_vencimiento = dr.GetOrdinal("fecha_vencimiento");
                    int _importe = dr.GetOrdinal("importe");
                    int _usuario = dr.GetOrdinal("usuario");
                    int _fecha = dr.GetOrdinal("fecha");

                    while (dr.Read())
                    {

                        clbeCliente caso = new clbeCliente();

                        if (!(dr.IsDBNull(_tipo)))
                            caso.tipoDoc = dr.GetValue(_tipo).ToString();

                        if (!(dr.IsDBNull(_documento)))
                            caso.numeroDoc = dr.GetValue(_documento).ToString();

                        if (!(dr.IsDBNull(_descripcion_pago)))
                            caso.descripcionPago = dr.GetValue(_descripcion_pago).ToString();

                        if (!(dr.IsDBNull(_fechaPago)))
                            caso.fechaRegistro = dr.GetValue(_fechaPago).ToString();

                        if (!(dr.IsDBNull(_fecha_emision)))
                            caso.fechaEmision = dr.GetValue(_fecha_emision).ToString();

                        if (!(dr.IsDBNull(_fecha_vencimiento)))
                            caso.fechaVencimiento = dr.GetValue(_fecha_vencimiento).ToString();

                        if (!(dr.IsDBNull(_importe)))
                            caso.importePago = dr.GetValue(_importe).ToDecimal();

                        if (!(dr.IsDBNull(_usuario)))
                            caso.usuario = dr.GetValue(_usuario).ToString();

                        if (!(dr.IsDBNull(_fecha)))
                            caso.fechaInicio = dr.GetValue(_fecha).ToString();

                        result.Add(caso);
                    }

                    if (dr != null) dr.Close();
                }
            }
        
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }


        //nhuaringa acc cobranza

        public clbeCliente CambioOFFSETmanuala0(clbeCliente rpt)
        {

            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            try
            {
                clDataAccess rpAccess = new clDataAccess();
                result = rpAccess.CambioOFFSETmanuala0(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.rpta = "1";
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeCliente EscaleraCobranzaMigracionEsp(clbeCliente rpt)
        {

            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            try
            {
                clDataAccess rpAccess = new clDataAccess();
                result = rpAccess.EscaleraCobranzaMigracionEsp(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.rpta = "1";
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeCliente mailsmasivos(clbeCliente rpt)
        {

            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();

            try
            {
                clDataAccess rpAccess = new clDataAccess();
                result = rpAccess.mailsmasivos(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.rpta = "1";
                result.msgError = ex.Message.ToString();
            }

            return result;
        }
        
        public List<clbeCliente> consultarSegmento()
        {
            List<clbeCliente> result = null;
           
            result = new List<clbeCliente>();
            try
            {

                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object , ParameterDirection.Output)};

               
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_CONSULTA_SEGMENTOS";
                obRequest.Parameters.AddRange(arrParam);
                              
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _collection_segment_id = dr.GetOrdinal("collection_segment_id");
                    int _name = dr.GetOrdinal("name");        

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_collection_segment_id)))
                            entidad.CodSegmento = dr.GetValue(_collection_segment_id).ToString();
                        if (!(dr.IsDBNull(_name)))
                            entidad.nombres = dr.GetValue(_name).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();

                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(ex.Message.ToString()));
                result = new List<clbeCliente>();
            }

            return result;
        }

        public List<clbeCliente> consultarCampana()
        {
            List<clbeCliente> result = null;

            result = new List<clbeCliente>();
            try
            {

                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("P_CUR_SALIDA", DbType.Object, ParameterDirection.Output) };


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".SP_CONSULTA_CAMPANA";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _campana = dr.GetOrdinal("campana");

                    while (dr.Read())
                    {
                        clbeCliente entidad = new clbeCliente();

                        if (!(dr.IsDBNull(_campana)))
                            entidad.campana = dr.GetValue(_campana).ToString();

                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();

                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(ex.Message.ToString()));
                result = new List<clbeCliente>();
            }

            return result;
        }


        //------------------------------------------------------------------------------------------------------------------------------------------
        //nhuaringa Recarga Virtual

        public List<clbeCliente> ExistenPagosCargados(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCliente>();

            try
            {
                DAABRequest.Parameter[] arrParam = {new DAABRequest.Parameter("P_FECHATRANS" , DbType.String , ParameterDirection.Input ),
                                                        new DAABRequest.Parameter("P_ENTIDAD", DbType.String , ParameterDirection.Input ),
												        new DAABRequest.Parameter("CUR_REP" ,DbType.Object , ParameterDirection.Output)
												        };

                arrParam[0].Value = rpt.fechaPago;
                arrParam[1].Value = rpt.nroReferencia;
                                
                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_EXISTEPAGO";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _RPTA = dr.GetOrdinal("RPTA");

                    while (dr.Read())
                    {
                        clbeCliente caso = new clbeCliente();

                        if (!(dr.IsDBNull(_RPTA)))
                            caso.rpta = dr.GetValue(_RPTA).ToString();

                        result.Add(caso);
                    }

                    if (dr != null) dr.Close();
                }
            }

            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;
        }

        #endregion           
        
    }
}
