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
     public class cldalcSeguimiento
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcSeguimiento));

        public List<clbeSeguimiento> ListaLotesxFecha(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pFechaPago;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LIS_LOTES_X_FEC";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdLote = Funciones.CheckInt(dr[0]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaCodReprxLoteFecha(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pFechaPago;
                arrParam[1].Value = objEntSeguimiento.pIdLote;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LIS_CODREPR_X_LOTEFEC";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdReproceso = Funciones.CheckStr(dr[0]);
                        seguimiento.pDesReproceso = Funciones.CheckStr(dr[1]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaEntidadxLoteFecha(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODREPRO" ,DbType.Int32 ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdLote;
                arrParam[1].Value = objEntSeguimiento.pFechaPago;
                arrParam[2].Value = objEntSeguimiento.pIdReproceso;
                
                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LIS_ENT_X_LOTEFEC";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdEntidad = Funciones.CheckInt(dr[0]);
                        seguimiento.pEntidad = Funciones.CheckStr(dr[1]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaTipoPagoxEntidad(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDENTIDAD" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODREPRO" ,DbType.Int32 ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdLote;
                arrParam[1].Value = objEntSeguimiento.pIdEntidad;
                arrParam[2].Value = objEntSeguimiento.pFechaPago;
                arrParam[3].Value = objEntSeguimiento.pIdReproceso;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LIS_TIPOPAG_X_ENT";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdTipoPago = Funciones.CheckInt(dr[0]);
                        seguimiento.pTipoPago = Funciones.CheckStr(dr[1]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaImportesConsolidado(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    //new DAABRequest.Parameter("PI_CODREPROCESO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDENTIDADES" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDTIPOPAGO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_MONEDA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdLote;
                //arrParam[1].Value = objEntSeguimiento.pIdReproceso;
                arrParam[1].Value = objEntSeguimiento.pIdEntidad;
                arrParam[2].Value = objEntSeguimiento.pIdTipoPago;
                arrParam[3].Value = objEntSeguimiento.pMoneda;
                arrParam[4].Value = objEntSeguimiento.pFechaPago;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".SIOPSI_IMPORTE_CONSOLIDADO";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();
                        //seguimiento.pIdSeguimiento = Funciones.CheckInt(dr[0]);
                        seguimiento.pEntidad = Funciones.CheckStr(dr[0]);
                        seguimiento.pTipoPago = Funciones.CheckStr(dr[1]);
                        seguimiento.pMoneda = Funciones.CheckStr(dr[2]);
                        seguimiento.pTotalImporteEntidades = Funciones.CheckDecimal(dr[3]);
                        seguimiento.pTotalImporteCajas = Funciones.CheckDecimal(dr[4]);
                        seguimiento.pTotalImporteEntidadesRecaudadoras = seguimiento.pTotalImporteEntidades + seguimiento.pTotalImporteCajas;
                        seguimiento.pTotalImportePlataformas = Funciones.CheckDecimal(dr[5]);
                        seguimiento.pTotalDiferencias = seguimiento.pTotalImporteEntidadesRecaudadoras - seguimiento.pTotalImportePlataformas;
                        seguimiento.pPlataforma = Funciones.CheckStr(dr[6]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }


        /* Para reporte de ingresos y anulaciones*/
        public List<clbeSeguimiento> ListaLote_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDOPERACION" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdOperacion;
                arrParam[1].Value = objEntSeguimiento.pFechaPago;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LIS_LOT_EREC_CAJ";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdLote = Funciones.CheckInt(dr[0]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaCodRepr_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDOPERACION" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdOperacion;
                arrParam[1].Value = objEntSeguimiento.pFechaPago;
                arrParam[2].Value = objEntSeguimiento.pIdLote;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LIS_CODREPR_EREC_CAJ";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdReproceso = Funciones.CheckStr(dr[0]);
                        seguimiento.pDesReproceso = Funciones.CheckStr(dr[1]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaEntidad_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDOPERACION" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODREPRO" ,DbType.Int32 ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdOperacion;
                arrParam[1].Value = objEntSeguimiento.pFechaPago;
                arrParam[2].Value = objEntSeguimiento.pIdLote;
                arrParam[3].Value = objEntSeguimiento.pIdReproceso;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_LIS_ENT_EREC_CAJ";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdEntidad = Funciones.CheckInt(dr[0]);
                        seguimiento.pCodOacEntidad = Funciones.CheckStr(dr[1]);
                        seguimiento.pEntidad = Funciones.CheckStr(dr[2]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaTipoPago_ErecCaj(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDOPERACION" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODREPRO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODOACENTIDAD" ,DbType.String ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdOperacion;
                arrParam[1].Value = objEntSeguimiento.pFechaPago;
                arrParam[2].Value = objEntSeguimiento.pIdLote;
                arrParam[3].Value = objEntSeguimiento.pIdReproceso;
                arrParam[4].Value = objEntSeguimiento.pCodOacEntidad;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_TIPAG_EREC_CAJ";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdTipoPago = Funciones.CheckInt(dr[0]);
                        seguimiento.pTipoPago = Funciones.CheckStr(dr[1]);

                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

        public List<clbeSeguimiento> ListaReporteIngresAnul(clbeSeguimiento objEntSeguimiento)
        {
            List<clbeSeguimiento> listado = new List<clbeSeguimiento>();
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDOPERACION" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_FECHAPAGO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDLOTE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODOACENTIDAD" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_IDTIPOPAGO" ,DbType.Int32 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("PI_PAGESIZE" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_PAGENUMBER" ,DbType.Int32 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("PI_CODREPR" ,DbType.Int32 ,ParameterDirection.Input),

												    new DAABRequest.Parameter("PO_CURSOR" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODERROR" ,DbType.Int32,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MSGERR" ,DbType.String,ParameterDirection.Output)
												   };
                arrParam[0].Value = objEntSeguimiento.pIdOperacion;
                arrParam[1].Value = objEntSeguimiento.pFechaPago;
                arrParam[2].Value = objEntSeguimiento.pIdLote;
                arrParam[3].Value = objEntSeguimiento.pCodOacEntidad;
                arrParam[4].Value = objEntSeguimiento.pIdTipoPago;

                arrParam[5].Value = objEntSeguimiento.pPageSize;
                arrParam[6].Value = objEntSeguimiento.pPageNumber;

                arrParam[7].Value = objEntSeguimiento.pIdReproceso;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + ".CPAGSS_REPORT_INGR_ANUL";
                
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeSeguimiento seguimiento = new clbeSeguimiento();

                        seguimiento.pIdOperacion = Funciones.CheckInt(dr["ID_OPERACION"]);
                        seguimiento.pIdLote = Funciones.CheckInt(dr["ID_LOTE"]);
                        seguimiento.pIdEntidad = Funciones.CheckInt(dr["ID_ENTIDAD"]);
                        seguimiento.pEntidad = Funciones.CheckStr(dr["DES_ENTIDAD"]);
                        seguimiento.pIdTipoPago = Funciones.CheckInt(dr["ID_TIPOPAGO"]);
                        seguimiento.pDatoPago = Funciones.CheckStr(dr["DATO_PAGO"]);
                        seguimiento.pCodSap = Funciones.CheckStr(dr["COD_SAP"]);
                        seguimiento.pAreaControlSap = Funciones.CheckStr(dr["AREACONTROL_CODSAP"]);
                        seguimiento.pImporte = Funciones.CheckDecimal(dr["IMPORTE"]);
                        seguimiento.pFechaPago = Funciones.CheckStr(dr["FEC_PAGO"]).FormatDateToDDMMYYYY();

                        seguimiento.pCustomerId = Funciones.CheckStr(dr["CUSTOMER_ID"]);

                        seguimiento.pRecibo = Funciones.CheckStr(dr["RECIBO"]);
                        seguimiento.pMoneda = Funciones.CheckStr(dr["MONEDA"]);//11
                        seguimiento.pNumOperacion = Funciones.CheckStr(dr["NUM_OPERACION"]);

                        seguimiento.pCtaCorriente = Funciones.CheckStr(dr["CTA_CORRIENTE"]);
                        seguimiento.pNumTransaccion = Funciones.CheckStr(dr["NUM_TRANSACCION"]);


                        seguimiento.pTelefono = Funciones.CheckStr(dr["TELEFONO"]);
                        seguimiento.pHoraPago = Funciones.CheckStr(dr["HORA_PAGO"]);
                        seguimiento.pTrace = Funciones.CheckStr(dr["V_TRACE"]);

                        seguimiento.pAreaControl = Funciones.CheckStr(dr["AREA_CONTROL"]);


                        seguimiento.pNumDram = Funciones.CheckStr(dr["NUM_DRAM"]);
                        seguimiento.pPuntoVenta = Funciones.CheckStr(dr["PUNTO_VENTA"]);

                        seguimiento.pNumCuenta = Funciones.CheckStr(dr["NUM_CUENTA"]);

                        seguimiento.pCuentaMayor = Funciones.CheckStr(dr["CUENTA_MAYOR"]);
                        seguimiento.pFormaPago = Funciones.CheckStr(dr["FORMA_PAGO"]);
                        seguimiento.pCanal = Funciones.CheckStr(dr["CANAL"]);
                        seguimiento.pAplicPago = Funciones.CheckStr(dr["APLIC_PAGO"]);
                        seguimiento.pNumServicio = Funciones.CheckStr(dr["NUM_SERVICIO"]);
                        seguimiento.pNumRecarga = Funciones.CheckStr(dr["NUM_RECARGA"]);


                        seguimiento.pNumDocumento = Funciones.CheckStr(dr["NUM_DOCUMENTO"]);
                        seguimiento.pDocAutorizado = Funciones.CheckStr(dr["DOC_AUTORIZADO"]);
                        seguimiento.pFechaDocumento = Funciones.CheckStr(dr["FEC_DOCUMENTO"]).FormatDateToDDMMYYYY();

                        seguimiento.pCantidadFilas = Funciones.CheckInt(dr["TOTALFILAS"]);
                        seguimiento.pDni = Funciones.CheckStr(dr["DNI"]);
                        seguimiento.pNombreCliente = Funciones.CheckStr(dr["NOM_CLIENTE"]);
                        seguimiento.pServicio = Funciones.CheckStr(dr["NEGOCIO"]);//SERVICIO//35
                        seguimiento.pIdentificadorServicio = Funciones.CheckStr(dr["IDEN_SERVICIO"]);

                        seguimiento.pTerminal = Funciones.CheckStr(dr["TERMINAL"]);
                        seguimiento.pCodTransaccion = Funciones.CheckStr(dr["COD_TRANSACCION"]);
                        listado.Add(seguimiento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }

    }
}