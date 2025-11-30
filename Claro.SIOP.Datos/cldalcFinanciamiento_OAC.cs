using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using log4net;
using Claro.SIOP.WS;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using System.Configuration;

namespace Claro.SIOP.Datos
{
    public class cldalcFinanciamiento_OAC
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcMontoAjuste));

        public List<clbeOAC_Documento> consultarDocumentos_a_Financiar_OAC(string aplicacion, string idcliente, string tipo_servicio, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - consultarDocumentos_a_Financiar_OAC";

            List<clbeOAC_Documento> result = null;

            WS.ConsultaPagos.ConsultaPagos ConsultaPagos = new WS.ConsultaPagos.ConsultaPagos();

            string xIdentificacion;
            string xNombreCliente;
            string xMasDocumentosFlag;
            decimal xPosUltDocumento;
            string xNroReferencia;
            string xNroIdentifCliente;
            decimal xNroServDevueltos;
            decimal xNroDocsDeuda;
            string xDatoTransaccion;
            WS.ConsultaPagos.DeudaServicioType[] xDeudaCliente;
            string xErrStatus;
            string xErrMessage;
            string moneda = "";

            ConsultaPagos.Url = ConfigurationManager.AppSettings["strRutaWSConsultaPagos"];

            try
            {

                ConsultaPagos.consultaDeuda("", aplicacion, "SIOP", "SIOP", "", tipo_servicio , 0, "01", idcliente, "FINAN", "", "", "", "", "", "", "",
                    out xIdentificacion,
                    out xNombreCliente,
                    out xMasDocumentosFlag,
                    out xPosUltDocumento,
                    out xNroReferencia,
                    out xNroIdentifCliente,
                    out xNroServDevueltos,
                    out xNroDocsDeuda,
                    out xDatoTransaccion,
                    out xDeudaCliente,
                    out xErrStatus,
                    out xErrMessage);

                if (xErrStatus == "0")
                {

                    result = new List<clbeOAC_Documento>();

                    foreach (WS.ConsultaPagos.DeudaServicioType ResultadoWS in xDeudaCliente)
                    {                       

                        foreach (WS.ConsultaPagos.DeudaDocumentoType DocumentoWS in ResultadoWS.xDeudaDocs)
                        {
                            clbeOAC_Documento Documento = new clbeOAC_Documento();

                            Documento.monto_documento = Funciones.CheckDecimal(DocumentoWS.xMontoFact);
                            Documento.saldo_pendiente = Funciones.CheckDecimal(DocumentoWS.xMontoDebe);
                            Documento.numero_documento = Funciones.CheckStr(DocumentoWS.xNumeroDoc);
                            Documento.deuda_ldi = Funciones.CheckStr(DocumentoWS.xCodConcepto3);
                            decimal monto = 0;
                            monto = Funciones.CheckDecimal(DocumentoWS.xImporteConcepto3);
                            if (Documento.deuda_ldi == "DLDI" && monto > 0)
                            {
                                Documento.Es_deuda_ldi = "SI";
                            }
                            else
                            {
                                Documento.Es_deuda_ldi ="NO";
                            }

                            if (DocumentoWS.xCodConcepto2 == "604")
                            {
                                moneda = "PEN";
                            }

                            if (DocumentoWS.xCodConcepto2 == "840")
                            {
                                moneda = "USD";
                            }

                            Documento.moneda = moneda;
                            Documento.monto_disputa = Funciones.CheckDecimal(DocumentoWS.xImporteConcepto1);
                            Documento.fecha_emision = Funciones.CheckDate(DocumentoWS.xFechaEmision);
                            Documento.fecha_vencimiento = Funciones.CheckDate(DocumentoWS.xFechaVenc);

                            Documento.tipo_producto = DocumentoWS.xDatoDocumento.Split('|')[0];
                            Documento.familia = DocumentoWS.xDatoDocumento.Split('|')[1];
                            Documento.tipo_documento = DocumentoWS.xDatoDocumento.Split('|')[2];

                            result.Add(Documento);

                        }
                    }

                }
                else
                {
                    log.Error(ubicacion + " | idcliente => " + idcliente + " | xErrStatus => " + xErrStatus + " | xErrMessage => " + xErrMessage);
                    mensaje = "No se encontraron documentos.";
                }

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | idcliente => " + idcliente + " | " + ex.Message.ToString());
                mensaje = "Error al intentar obtener los documentos.";
            }

            return result;
        }

        public void consultarReglasFinanciamiento_NoRoaming(string tipo_producto,decimal monto_deuda,int numero_cuotas,decimal porcentaje_monto_inicial, ref string regla, ref string mensaje, ref Int32 flag_encontrado)
        {
            string ubicacion = "Claro.SIOP.Datos - consultarReglasFinanciamiento_NoRoaming";

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_SERVICIOS" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_MONTO" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CUOTAS" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_MONTO_INICIAL" ,DbType.Decimal ,ParameterDirection.Input),
												    new DAABRequest.Parameter("P_REGLA" ,DbType.String,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_MENSAJE" ,DbType.String,2000,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_FLAG_ENCONTRADO" ,DbType.Int32,ParameterDirection.Output)
												   };

                

                arrParam[0].Value = tipo_producto;
                arrParam[1].Value = monto_deuda;
                arrParam[2].Value = numero_cuotas;
                arrParam[3].Value = porcentaje_monto_inicial;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_CONSULTA_REGLASFIN";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _regla = obRequest.Parameters[4];
                regla = _regla.Value;

                dynamic _mensaje = obRequest.Parameters[5];
                mensaje = _mensaje.Value;
                                                
                dynamic _flag_encontrado = obRequest.Parameters[6];
                flag_encontrado = _flag_encontrado.Value; 

                }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }            
        }

        public void consultarReglasFinanciamiento_Roaming(DateTime CAN_ALT1, int CAN_ALT2, int CAN_ALT3, int CAN_ALT4, ref decimal descuento, ref int max_cuotas, ref decimal cuota_min_inicial, ref Int32 flag_encontrado)
        {
            string ubicacion = "Claro.SIOP.Datos - consultarReglasFinanciamiento_Roaming";

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_FEC_ALT1" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CAN_ALT2" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CAN_ALT3" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_CAN_ALT4" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_COD_ERR" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("P_DES_ERR" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("P_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
												   };
                arrParam[0].Value = CAN_ALT1;
                arrParam[1].Value = CAN_ALT2;
                arrParam[2].Value = CAN_ALT3;
                arrParam[3].Value = CAN_ALT4;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_CALIF_REGLASFIN";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int oDESCUENTO = dr.GetOrdinal("DESCUENTO");
                    int oMAX_CUOTAS = dr.GetOrdinal("MAX_CUOTAS");
                    int oCUOTA_MIN_INICIAL = dr.GetOrdinal("CUOTA_MIN_INICIAL");

                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];
                    flag_encontrado = 0;

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);

                        flag_encontrado = 1;
                        descuento = Funciones.CheckDecimal(dr.GetValue(oDESCUENTO).ToString());
                        max_cuotas = Funciones.CheckInt(dr.GetValue(oMAX_CUOTAS).ToString());
                        cuota_min_inicial = Funciones.CheckDecimal(dr.GetValue(oCUOTA_MIN_INICIAL).ToString());

                    }
                    dr.Close();

                }
            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }
        }

        public void registrar_Financiamiento_OAC(clbeOAC_Financiamiento Financiamiento,ref Int32 cod_financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - registrar_Financiamiento_OAC";

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("CODI_CLI" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TIPO_DOC" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("NUME_DOC" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ID_CLIEN" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TIPO_PRO" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ORIGEN" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CLIENTE" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CICLO" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("DIRE_CLI" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("LIMI_CRE" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("DEPA_NOM" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("DIST_NOM" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ESTA_CUE" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_DEU" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_INI" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FLAG_CON" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_CON" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUOT_REV" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_FIN" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FECH_BLO" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TOTA_CUO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("VALO_CUO" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("COST_FIN" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUOT_DES" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUOT_PAG" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ESTA_FIN" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("COME_FIN" ,DbType.String, 500 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FLAG_ROM" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PUNT_ATE" ,DbType.String, 200 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("USUA_REG" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TIPO_REG" ,DbType.String, 1 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FECH_CICLO" ,DbType.DateTime,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CODIGO_FINANCIAMIENTO" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };
                
                arrParam[0].Value = Financiamiento.codigo_cliente_unico;
                arrParam[1].Value = Financiamiento.tipo_documento;
                arrParam[2].Value = Financiamiento.numero_documento;
                arrParam[3].Value = Financiamiento.id_cliente;
                arrParam[4].Value = Financiamiento.tipo_producto;
                arrParam[5].Value = Financiamiento.origen;
                arrParam[6].Value = Financiamiento.razonsocial_cliente;
                arrParam[7].Value = Financiamiento.ciclo;
                arrParam[8].Value = Financiamiento.direccion_cliente;
                arrParam[9].Value = Financiamiento.limite_credito;
                arrParam[10].Value = Financiamiento.departamento;
                arrParam[11].Value = Financiamiento.distrito;
                arrParam[12].Value = Financiamiento.estado_cuenta;
                arrParam[13].Value = Financiamiento.monto_deuda;
                arrParam[14].Value = Financiamiento.monto_inicial;
                arrParam[15].Value = Financiamiento.flag_condonacion;
                arrParam[16].Value = Financiamiento.monto_condonacion;
                arrParam[17].Value = Financiamiento.cuota_reversion;
                arrParam[18].Value = Financiamiento.monto_financiamiento;
                arrParam[19].Value = Financiamiento.fecha_bloqueo;
                arrParam[20].Value = Financiamiento.total_cuotas;
                arrParam[21].Value = Financiamiento.valor_cuotas;
                arrParam[22].Value = Financiamiento.costo_financiamiento;
                arrParam[23].Value = Financiamiento.cuota_desbloqueo;
                arrParam[24].Value = Financiamiento.cuotas_pagadas;
                arrParam[25].Value = Financiamiento.estado_financiamiento;
                arrParam[26].Value = Financiamiento.comentario_financiamiento;
                arrParam[27].Value = Financiamiento.flag_roaming;
                arrParam[28].Value = Financiamiento.punto_atencion;
                arrParam[29].Value = Financiamiento.usuario_registro;
                arrParam[30].Value = Financiamiento.regla;
                arrParam[31].Value = Financiamiento.fecha_emision;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".SIOPSI_REGISTRAR_FINAN";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cod_financiamiento = obRequest.Parameters[32];
                cod_financiamiento = _cod_financiamiento.Value; 

                dynamic _cod_respuesta = obRequest.Parameters[33];
                cod_respuesta = _cod_respuesta.Value; 

                dynamic _mensaje = obRequest.Parameters[34];
                mensaje = _mensaje.Value; 



            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }        
            
        }

        public void registrar_Documento_OAC(clbeOAC_Documento Documento, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - registrar_Documento_OAC";

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("FINA_ID" ,DbType.Decimal,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("NUME_DOC" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FEC_EMI" ,DbType.DateTime,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FEC_VENC" ,DbType.DateTime,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONEDA" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_DOC" ,DbType.Decimal,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("SALD_PEN" ,DbType.Decimal,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_DIS" ,DbType.Decimal,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TIP_PROD" ,DbType.String, 50 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FAMILIA" ,DbType.String, 50 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_FIN" ,DbType.Decimal,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TIP_DOC" ,DbType.String,25,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output),
												   };

                arrParam[0].Value = Documento.financiamiento_id;
                arrParam[1].Value = Documento.numero_documento;
                arrParam[2].Value = Documento.fecha_emision;
                arrParam[3].Value = Documento.fecha_vencimiento;
                arrParam[4].Value = Documento.moneda;
                arrParam[5].Value = Documento.monto_documento;
                arrParam[6].Value = Documento.saldo_pendiente;
                arrParam[7].Value = Documento.monto_disputa;
                arrParam[8].Value = Documento.tipo_producto;
                arrParam[9].Value = Documento.familia;
                arrParam[10].Value = Documento.monto_final;
                arrParam[11].Value = Documento.tipo_documento;
                

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".SIOPSI_REGISTRAR_DOC";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cod_respuesta = obRequest.Parameters[12];
                cod_respuesta = _cod_respuesta.Value;

                dynamic _mensaje = obRequest.Parameters[13];
                mensaje = _mensaje.Value;



            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

        }

        public List<clbeOAC_Financiamiento> consultar_Financiamiento_OAC(string nro_documento, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - consultar_Financiamiento_OAC";
            List<clbeOAC_Financiamiento> result = null;

            try
            {
           
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("NUME_DOC" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.Decimal ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
												   };
                arrParam[0].Value = nro_documento;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".BUSCAR_FINANCIAMIENTO";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    dynamic _cod_respuesta = obRequest.Parameters[1];
                    cod_respuesta = Funciones.CheckInt(_cod_respuesta.Value);

                    dynamic _mensaje = obRequest.Parameters[2];
                    mensaje = _mensaje.Value;

                    int oSIOPTN_FINAN_ID = dr.GetOrdinal("SIOPTN_FINAN_ID");
                    int oSIOPTV_CODI_CLI = dr.GetOrdinal("SIOPTV_CODI_CLI");
                    int oSIOPTV_TIPO_DOC = dr.GetOrdinal("SIOPTV_TIPO_DOC");
                    int oSIOPTV_NUME_DOC = dr.GetOrdinal("SIOPTV_NUME_DOC");
                    int oSIOPTV_ID_CLIEN = dr.GetOrdinal("SIOPTV_ID_CLIEN");
                    int oSIOPTV_TIPO_PRO = dr.GetOrdinal("SIOPTV_TIPO_PRO");
                    int oSIOPTV_ORIGEN = dr.GetOrdinal("SIOPTV_ORIGEN");
                    int oSIOPTV_CLIENTE = dr.GetOrdinal("SIOPTV_CLIENTE");
                    int oSIOPTV_CICLO = dr.GetOrdinal("SIOPTV_CICLO");
                    int oSIOPTV_DIRE_CLI = dr.GetOrdinal("SIOPTV_DIRE_CLI");
                    int oSIOPTN_LIMI_CRE = dr.GetOrdinal("SIOPTN_LIMI_CRE");
                    int oSIOPTV_DEPA_NOM = dr.GetOrdinal("SIOPTV_DEPA_NOM");
                    int oSIOPTV_DIST_NOM = dr.GetOrdinal("SIOPTV_DIST_NOM");
                    int oSIOPTV_ESTA_CUE = dr.GetOrdinal("SIOPTV_ESTA_CUE");
                    int oSIOPTN_MONT_DEU = dr.GetOrdinal("SIOPTN_MONT_DEU");
                    int oSIOPTN_MONT_INI = dr.GetOrdinal("SIOPTN_MONT_INI");
                    int oSIOPTN_FLAG_CON = dr.GetOrdinal("SIOPTN_FLAG_CON");
                    int oSIOPTN_MONT_CON = dr.GetOrdinal("SIOPTN_MONT_CON");
                    int oSIOPTN_CUOT_REV = dr.GetOrdinal("SIOPTN_CUOT_REV");
                    int oSIOPTN_MONT_FIN = dr.GetOrdinal("SIOPTN_MONT_FIN");
                    int oSIOPTD_FECH_BLO = dr.GetOrdinal("SIOPTD_FECH_BLO");
                    int oSIOPTN_TOTA_CUO = dr.GetOrdinal("SIOPTN_TOTA_CUO");
                    int oSIOPTN_VALO_CUO = dr.GetOrdinal("SIOPTN_VALO_CUO");
                    int oSIOPTN_COST_FIN = dr.GetOrdinal("SIOPTN_COST_FIN");
                    int oSIOPTN_CUOT_DES = dr.GetOrdinal("SIOPTN_CUOT_DES");
                    int oSIOPTN_CUOT_PAG = dr.GetOrdinal("SIOPTN_CUOT_PAG");
                    int oSIOPTV_ESTA_FIN = dr.GetOrdinal("SIOPTV_ESTA_FIN");
                    int oSIOPTN_FLAG_EST = dr.GetOrdinal("SIOPTN_FLAG_EST");
                    int oSIOPTV_COME_FIN = dr.GetOrdinal("SIOPTV_COME_FIN");
                    int oSIOPTN_FLAG_ROM = dr.GetOrdinal("SIOPTN_FLAG_ROM");
                    int oSIOPTV_PUNT_ATE = dr.GetOrdinal("SIOPTV_PUNT_ATE");
                    int oSIOPTV_USUA_REG = dr.GetOrdinal("SIOPTV_USUA_REG");
                    int oSIOPTD_FECH_REG = dr.GetOrdinal("SIOPTD_FECH_REG");
                    int oSIOPTV_USUA_MOD = dr.GetOrdinal("SIOPTV_USUA_MOD");
                    int oSIOPTD_FECH_MOD = dr.GetOrdinal("SIOPTD_FECH_MOD");
                    int oSIOPTV_REGLA = dr.GetOrdinal("SIOPTV_REGLA");
                    int SIOPTD_FECHA_CICLOFAC = dr.GetOrdinal("SIOPTD_FECHA_CICLOFAC");      
        
                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];
                    result = new List<clbeOAC_Financiamiento>();

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);

                        clbeOAC_Financiamiento Financiamiento = new clbeOAC_Financiamiento();

                        Financiamiento.financiamiento_id = Funciones.CheckInt(dr.GetValue(oSIOPTN_FINAN_ID).ToString());
                        Financiamiento.codigo_cliente_unico = dr.GetValue(oSIOPTV_CODI_CLI).ToString();
                        Financiamiento.tipo_documento = dr.GetValue(oSIOPTV_TIPO_DOC).ToString();
                        Financiamiento.numero_documento = dr.GetValue(oSIOPTV_NUME_DOC).ToString();
                        Financiamiento.id_cliente = dr.GetValue(oSIOPTV_ID_CLIEN).ToString();
                        Financiamiento.tipo_producto = dr.GetValue(oSIOPTV_TIPO_PRO).ToString();
                        Financiamiento.origen = dr.GetValue(oSIOPTV_ORIGEN).ToString();
                        Financiamiento.razonsocial_cliente = dr.GetValue(oSIOPTV_CLIENTE).ToString();
                        Financiamiento.ciclo = dr.GetValue(oSIOPTV_CICLO).ToString();
                        Financiamiento.direccion_cliente = dr.GetValue(oSIOPTV_DIRE_CLI).ToString();
                        Financiamiento.limite_credito = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_LIMI_CRE).ToString());
                        Financiamiento.departamento = dr.GetValue(oSIOPTV_DEPA_NOM).ToString();
                        Financiamiento.distrito = dr.GetValue(oSIOPTV_DIST_NOM).ToString();
                        Financiamiento.estado_cuenta = dr.GetValue(oSIOPTV_ESTA_CUE).ToString();
                        Financiamiento.monto_deuda = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_MONT_DEU).ToString());
                        Financiamiento.monto_inicial = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_MONT_INI).ToString());
                        Financiamiento.flag_condonacion = Funciones.CheckInt(dr.GetValue(oSIOPTN_FLAG_CON).ToString());
                        Financiamiento.monto_condonacion = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_MONT_CON).ToString());
                        Financiamiento.cuota_reversion = Funciones.CheckInt(dr.GetValue(oSIOPTN_CUOT_REV).ToString());
                        Financiamiento.monto_financiamiento = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_MONT_FIN).ToString());
                        //Financiamiento.fecha_bloqueo = Funciones.CheckDate(dr.GetValue(oSIOPTD_FECH_BLO).ToString());
                        Financiamiento.total_cuotas = Funciones.CheckInt(dr.GetValue(oSIOPTN_TOTA_CUO).ToString());
                        Financiamiento.valor_cuotas = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_VALO_CUO).ToString());
                        Financiamiento.costo_financiamiento = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_COST_FIN).ToString());
                        Financiamiento.cuota_desbloqueo = Funciones.CheckInt(dr.GetValue(oSIOPTN_CUOT_DES).ToString());
                        Financiamiento.cuotas_pagadas = Funciones.CheckInt(dr.GetValue(oSIOPTN_CUOT_PAG).ToString());
                        Financiamiento.estado_financiamiento = dr.GetValue(oSIOPTV_ESTA_FIN).ToString();
                        Financiamiento.flag_estado = Funciones.CheckInt(dr.GetValue(oSIOPTN_FLAG_EST).ToString());
                        
                        Financiamiento.comentario_financiamiento = dr.GetValue(oSIOPTV_COME_FIN).ToString();
                        Financiamiento.flag_roaming = Funciones.CheckInt(dr.GetValue(oSIOPTN_FLAG_ROM).ToString());
                        Financiamiento.punto_atencion = dr.GetValue(oSIOPTV_PUNT_ATE).ToString();
                        Financiamiento.usuario_registro = dr.GetValue(oSIOPTV_USUA_REG).ToString();
                        Financiamiento.fecha_registro = Funciones.CheckDate(dr.GetValue(oSIOPTD_FECH_REG).ToString());
                        Financiamiento.usuario_modificacion = dr.GetValue(oSIOPTV_USUA_MOD).ToString();
                        Financiamiento.fecha_modificacion = Funciones.CheckDate(dr.GetValue(oSIOPTD_FECH_MOD).ToString());
                        Financiamiento.regla = dr.GetValue(oSIOPTV_REGLA).ToString();
                        Financiamiento.fecha_emision = Funciones.CheckDate(dr.GetValue(SIOPTD_FECHA_CICLOFAC).ToString()); //Falla 32477

                        result.Add(Financiamiento);
                    }
                    dr.Close();

                }

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return result;

        }

        public void VALIDAR_CANT_FINAN(string nro_documento, ref Int32 cod_respuesta, ref string mensaje, ref Int32 cant_registrados_sga, ref Int32 cant_vigentes_sga, ref Int32 cant_registrados_bscs, ref Int32 cant_vigentes_bscs, ref Int32 cant_vigentes_per_masivo_sga, ref Int32 cant_vigentes_per_corporativo_sga, ref Int32 cant_vigentes_per_masivo_bscs, ref Int32 cant_vigentes_per_corporativo_bscs)
        {
            string ubicacion = "Claro.SIOP.Datos - cldalcFinanciamiento_OAC - VALIDAR_CANT_FINAN";
            
            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("NRO_DOCUMENTO" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.Decimal ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("CANT_REGISTRADOS_SGA" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CANT_VIGENTES_SGA" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CANT_REGISTRADOS_BSCS" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CANT_VIGENTES_BSCS" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CANT_VIG_PER_MASIVO_SGA" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CANT_VIG_PER_CORPORATIVO_SGA" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CANT_VIG_PER_MASIVO_BSCS" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("CANT_VIG_PER_CORPORATIVO_BSCS" ,DbType.Int32 ,ParameterDirection.Output)
												   };
                arrParam[0].Value = nro_documento;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".VALIDAR_CANT_FINAN";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    dynamic _cod_respuesta = obRequest.Parameters[1];
                    cod_respuesta = Funciones.CheckInt(_cod_respuesta.Value);

                    dynamic _mensaje = obRequest.Parameters[2];
                    mensaje = _mensaje.Value;

                    dynamic _cant_registrados_sga = obRequest.Parameters[3];
                    cant_registrados_sga = Funciones.CheckInt(_cant_registrados_sga.Value);

                    dynamic _cant_vigentes_sga = obRequest.Parameters[4];
                    cant_vigentes_sga = Funciones.CheckInt(_cant_vigentes_sga.Value);

                    dynamic _cant_registrados_bscs = obRequest.Parameters[5];
                    cant_registrados_bscs = Funciones.CheckInt(_cant_registrados_bscs.Value);

                    dynamic _cant_vigentes_bscs = obRequest.Parameters[6];
                    cant_vigentes_bscs = Funciones.CheckInt(_cant_vigentes_bscs.Value);

                    dynamic _cant_vigentes_per_masivo_sga = obRequest.Parameters[7];
                    cant_vigentes_per_masivo_sga = Funciones.CheckInt(_cant_vigentes_per_masivo_sga.Value);

                    dynamic _cant_vigentes_per_corporativo_sga = obRequest.Parameters[8];
                    cant_vigentes_per_corporativo_sga = Funciones.CheckInt(_cant_vigentes_per_corporativo_sga.Value);
                    
                    dynamic _cant_vigentes_per_masivo_bscs = obRequest.Parameters[9];
                    cant_vigentes_per_masivo_bscs = Funciones.CheckInt(_cant_vigentes_per_masivo_bscs.Value);

                    dynamic _cant_vigentes_per_corporativo_bscs = obRequest.Parameters[10];
                    cant_vigentes_per_corporativo_bscs = Funciones.CheckInt(_cant_vigentes_per_corporativo_bscs.Value);

                }

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

            

        }

        public List<clbeOAC_Documento> consultar_Documento_OAC(Int32 cod_financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - consultar_Documento_OAC";
            List<clbeOAC_Documento> result = null;

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("FINAN_ID" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.Decimal ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output),
												    new DAABRequest.Parameter("CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
												   };
                arrParam[0].Value = cod_financiamiento;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".BUSCAR_DOCUMENTO";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    dynamic _cod_respuesta = obRequest.Parameters[1];
                    cod_respuesta = Funciones.CheckInt(_cod_respuesta.Value);

                    dynamic _mensaje = obRequest.Parameters[2];
                    mensaje = _mensaje.Value;

                    int oSIOPTN_DOCU_ID = dr.GetOrdinal("SIOPTN_DOCU_ID");
                    int oSIOPTN_FINAN_ID = dr.GetOrdinal("SIOPTN_FINAN_ID");
                    int oSIOPTV_NUME_DOC = dr.GetOrdinal("SIOPTV_NUME_DOC");
                    int oSIOPTD_FEC_EMI = dr.GetOrdinal("SIOPTD_FEC_EMI");
                    int oSIOPTD_FEC_VENC = dr.GetOrdinal("SIOPTD_FEC_VENC");
                    int oSIOPTV_MONEDA = dr.GetOrdinal("SIOPTV_MONEDA");
                    int oSIOPTN_MONT_DOC = dr.GetOrdinal("SIOPTN_MONT_DOC");
                    int oSIOPTN_SALD_PEN = dr.GetOrdinal("SIOPTN_SALD_PEN");
                    int oSIOPTN_MONT_DIS = dr.GetOrdinal("SIOPTN_MONT_DIS");
                    int oSIOPTV_TIP_PROD = dr.GetOrdinal("SIOPTV_TIP_PROD");
                    int oSIOPTV_FAMILIA = dr.GetOrdinal("SIOPTV_FAMILIA");
                    int oSIOPTN_MONT_FIN = dr.GetOrdinal("SIOPTN_MONT_FIN");
                    
                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];
                    result = new List<clbeOAC_Documento>();

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);

                        clbeOAC_Documento Documento = new clbeOAC_Documento();

                        Documento.documento_id = Funciones.CheckInt(dr.GetValue(oSIOPTN_DOCU_ID).ToString());
                        Documento.financiamiento_id = Funciones.CheckInt(dr.GetValue(oSIOPTN_FINAN_ID).ToString());
                        Documento.numero_documento = dr.GetValue(oSIOPTV_NUME_DOC).ToString();
                        Documento.fecha_emision = Funciones.CheckDate(dr.GetValue(oSIOPTD_FEC_EMI).ToString());
                        Documento.fecha_vencimiento = Funciones.CheckDate(dr.GetValue(oSIOPTD_FEC_VENC).ToString());
                        Documento.moneda = dr.GetValue(oSIOPTV_MONEDA).ToString();
                        Documento.monto_documento = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_MONT_DOC).ToString());
                        Documento.saldo_pendiente = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_SALD_PEN).ToString());
                        Documento.monto_disputa = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_MONT_DIS).ToString());
                        Documento.tipo_producto = dr.GetValue(oSIOPTV_TIP_PROD).ToString();
                        Documento.familia = dr.GetValue(oSIOPTV_FAMILIA).ToString();
                        Documento.monto_final = Funciones.CheckDecimal(dr.GetValue(oSIOPTN_MONT_FIN).ToString());

                        result.Add(Documento);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return result;

        }

        public void modificar_Financiamiento_OAC(clbeOAC_Financiamiento Financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - modificar_Financiamiento_OAC";

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("CODI_FIN" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TIPO_DOC" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("NUME_DOC" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ID_CLIEN" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TIPO_PRO" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ORIGEN" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CLIENTE" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CICLO" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("DIRE_CLI" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("LIMI_CRE" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("DEPA_NOM" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("DIST_NOM" ,DbType.String, 75 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ESTA_CUE" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_DEU" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_INI" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FLAG_CON" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_CON" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUOT_REV" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("MONT_FIN" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FECH_BLO" ,DbType.DateTime ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("TOTA_CUO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("VALO_CUO" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("COST_FIN" ,DbType.Decimal ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUOT_DES" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUOT_PAG" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("ESTA_FIN" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("COME_FIN" ,DbType.String, 500 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FLAG_ROM" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PUNT_ATE" ,DbType.String, 200 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("USUA_MOD" ,DbType.String, 40 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("TIPO_REG" ,DbType.String, 1 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("FECH_CICLO" ,DbType.DateTime,ParameterDirection.Input), 

                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = Financiamiento.financiamiento_id;
                arrParam[1].Value = Financiamiento.tipo_documento;
                arrParam[2].Value = Financiamiento.numero_documento;
                arrParam[3].Value = Financiamiento.id_cliente;
                arrParam[4].Value = Financiamiento.tipo_producto;
                arrParam[5].Value = Financiamiento.origen;
                arrParam[6].Value = Financiamiento.razonsocial_cliente;
                arrParam[7].Value = Financiamiento.ciclo;
                arrParam[8].Value = Financiamiento.direccion_cliente;
                arrParam[9].Value = Financiamiento.limite_credito;
                arrParam[10].Value = Financiamiento.departamento;
                arrParam[11].Value = Financiamiento.distrito;
                arrParam[12].Value = Financiamiento.estado_cuenta;
                arrParam[13].Value = Financiamiento.monto_deuda;
                arrParam[14].Value = Financiamiento.monto_inicial;
                arrParam[15].Value = Financiamiento.flag_condonacion;
                arrParam[16].Value = Financiamiento.monto_condonacion;
                arrParam[17].Value = Financiamiento.cuota_reversion;
                arrParam[18].Value = Financiamiento.monto_financiamiento;
                arrParam[19].Value = Financiamiento.fecha_bloqueo;
                arrParam[20].Value = Financiamiento.total_cuotas;
                arrParam[21].Value = Financiamiento.valor_cuotas;
                arrParam[22].Value = Financiamiento.costo_financiamiento;
                arrParam[23].Value = Financiamiento.cuota_desbloqueo;
                arrParam[24].Value = Financiamiento.cuotas_pagadas;
                arrParam[25].Value = Financiamiento.estado_financiamiento;
                arrParam[26].Value = Financiamiento.comentario_financiamiento;
                arrParam[27].Value = Financiamiento.flag_roaming;
                arrParam[28].Value = Financiamiento.punto_atencion;
                arrParam[29].Value = Financiamiento.usuario_modificacion;

                arrParam[30].Value = Financiamiento.regla;
                arrParam[31].Value = Financiamiento.fecha_emision;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".SIOPSU_MODIFICAR_FINAN";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cod_respuesta = obRequest.Parameters[32];
                cod_respuesta = _cod_respuesta.Value;

                dynamic _mensaje = obRequest.Parameters[33];
                mensaje = _mensaje.Value;

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

        }

        public void eliminar_Documento_OAC(Int32 cod_financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - eliminar_Documento_OAC";

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("CODI_FIN" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = cod_financiamiento;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".SIOPSD_ELIMINAR_DOCUMENTO";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cod_respuesta = obRequest.Parameters[1];
                cod_respuesta = _cod_respuesta.Value;

                dynamic _mensaje = obRequest.Parameters[2];
                mensaje = _mensaje.Value;

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

        }

        public DataTable consultar_Parametros_OAC(ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - consultar_Parametros_OAC";
            IDataReader dr = null;
            string[] sTab = { "Resultado" };
            DataTable dt = new DataTable();
            DataRow drow;

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();

            try
            {

                DAABRequest.Parameter[] arrParam = {
												       new DAABRequest.Parameter("P_CUR_SALIDA", DbType.Object,ParameterDirection.Output)
											       };
                
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINANCIAMIENTO + ".SIOPSI_LISTA_PARAM_OAC";
                obRequest.Parameters.AddRange(arrParam);

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                dt.Columns.Add("COD_PARAMETRO", typeof(Int32));
                dt.Columns.Add("DES_PARAMETRO", typeof(string));
                dt.Columns.Add("VAL_PARAMETRO", typeof(string));                

                while (dr.Read())
                {
                    drow = dt.NewRow();

                    drow["COD_PARAMETRO"] = Funciones.CheckInt(dr["COD_PARAMETRO"]);
                    drow["DES_PARAMETRO"] = Funciones.CheckStr(dr["DES_PARAMETRO"]);
                    drow["VAL_PARAMETRO"] = Funciones.CheckStr(dr["VAL_PARAMETRO"]);                    

                    dt.Rows.Add(drow);
                }

                cod_respuesta = 1;
                mensaje = "OK";

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }
            return dt;
        }

        public List<clbeOAC_Financiamiento> consultarDatosCliente_OAC(ref clbeOAC_Financiamiento rpt, Int32 Flag_busqueda)
        {

            List<clbeOAC_Financiamiento> result = null;
            
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("pv_Flag" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("pv_Dato" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("cCursor", DbType.Object,ParameterDirection.ReturnValue)
                                                   };
                arrParam[0].Value = Flag_busqueda;
                arrParam[1].Value = rpt.campo_busqueda;

                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PWD_OAC_FINANCIAMIENTO_PKG + ".SP_OAC_FINANCIAMIENTO";

                obRequest.Parameters.AddRange(arrParam);
                
                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _CCU = dr.GetOrdinal("CCU");
                    int _Tipo_Documento = dr.GetOrdinal("Tipo_Documento");
                    int _Nro_Documento = dr.GetOrdinal("Nro_Documento");
                    int _ID_Cliente = dr.GetOrdinal("Id_Cliente");
                    int _Tipo_Producto = dr.GetOrdinal("Tipo_Producto");
                    int _Origen = dr.GetOrdinal("Origen");
                    int _Cliente = dr.GetOrdinal("Cliente");
                    int _Ciclo = dr.GetOrdinal("Ciclo");
                    int _Direccion = dr.GetOrdinal("Direccion");
                    int _Limite_Credito = dr.GetOrdinal("Limite_Credito");
                    int _Departamento = dr.GetOrdinal("Departamento");
                    int _Distrito = dr.GetOrdinal("Distrito");
                    int _Estado = dr.GetOrdinal("Estado");
                    
                    result = new List<clbeOAC_Financiamiento>();

                    while (dr.Read())
                    {
                        clbeOAC_Financiamiento entidad = new clbeOAC_Financiamiento();

                        entidad.codigo_cliente_unico = Funciones.CheckStr(dr.GetValue(_Nro_Documento).ToString());
                        entidad.tipo_documento = Funciones.CheckStr(dr.GetValue(_Tipo_Documento).ToString());
                        entidad.numero_documento = Funciones.CheckStr(dr.GetValue(_Nro_Documento).ToString());
                        entidad.id_cliente = Funciones.CheckStr(dr.GetValue(_ID_Cliente).ToString());
                        entidad.tipo_producto = Funciones.CheckStr(dr.GetValue(_Tipo_Producto).ToString());
                        entidad.origen = Funciones.CheckStr(dr.GetValue(_Origen).ToString());
                        entidad.razonsocial_cliente = Funciones.CheckStr(dr.GetValue(_Cliente).ToString());
                        entidad.ciclo = Funciones.CheckStr(dr.GetValue(_Ciclo).ToString());
                        entidad.direccion_cliente = Funciones.CheckStr(dr.GetValue(_Direccion).ToString());
                        entidad.limite_credito = Funciones.CheckDecimal(dr.GetValue(_Limite_Credito).ToString());
                        entidad.departamento = Funciones.CheckStr(dr.GetValue(_Departamento).ToString());
                        entidad.distrito = Funciones.CheckStr(dr.GetValue(_Distrito).ToString());
                        entidad.estado_cuenta = Funciones.CheckStr(dr.GetValue(_Estado).ToString());

                        result.Add(entidad);
                    }

                    dr.Close();
                    rpt.respuesta = 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.log4net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }
            
            return result;
        }

        public DataTable consultar_metricas_OAC(string origen,string idCliente,DateTime fechainicio, DateTime fechafin, string motivo, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - cldalcFinanciamiento_OAC - consultar_metricas_OAC";
            IDataReader dr = null;
            string[] sTab = { "Resultado" };
            DataTable dt = new DataTable();
            DataRow drow;

            cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
            DAABRequest obRequest = obj.CreaRequest();

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                       new DAABRequest.Parameter("pv_orig_system", DbType.String,50,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("pv_id_cliente", DbType.String,50,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("pv_fecha_desde", DbType.DateTime,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("pv_fecha_hasta", DbType.DateTime,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("pv_motivo", DbType.String,50,ParameterDirection.Input),
												       new DAABRequest.Parameter("cCursor", DbType.Object,ParameterDirection.ReturnValue)
											       };

                arrParam[0].Value = origen;
                arrParam[1].Value = idCliente;
                arrParam[2].Value = fechainicio;
                arrParam[3].Value = fechafin;
                arrParam[4].Value = motivo;

                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PWD_OAC_FINANCIAMIENTO_PKG + ".pwd_oac_p_metrica";
                obRequest.Parameters.AddRange(arrParam);

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                dt.Columns.Add("orig_system", typeof(string));
                dt.Columns.Add("cust_cod_cli", typeof(string));
                dt.Columns.Add("fecha_activacion", typeof(DateTime));
                dt.Columns.Add("cant_bloq_x_motivo_cob", typeof(Int32));
                dt.Columns.Add("cant_bloq_x_motivo_lc", typeof(Int32));
                dt.Columns.Add("avg_bloq_x_motivo", typeof(Int32));
                
                while (dr.Read())
                {
                    drow = dt.NewRow();

                    drow["orig_system"] = Funciones.CheckStr(dr["orig_system"]);
                    drow["cust_cod_cli"] = Funciones.CheckStr(dr["cust_cod_cli"]);
                    drow["fecha_activacion"] = Funciones.CheckDate(dr["fecha_activacion"]);
                    drow["cant_bloq_x_motivo_cob"] = Funciones.CheckInt(dr["cant_bloq_x_motivo_cob"]);
                    drow["cant_bloq_x_motivo_lc"] = Funciones.CheckInt(dr["cant_bloq_x_motivo_lc"]);
                    drow["avg_bloq_x_motivo"] = Funciones.CheckInt(dr["avg_bloq_x_motivo"]);

                    dt.Rows.Add(drow);
                }

                cod_respuesta = 1;
                mensaje = "OK";

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }
            return dt;
        }

        public DataTable consultar_DetalleDocumento_OAC(Int32 financiamiento_id, ref Int32 NroCuotas, ref Int32 NroDocumentos, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - cldalcFinanciamiento_OAC.cs - consultar_DetalleDocumento_OAC";
            IDataReader dr = null;
            string[] sTab = { "Resultado" };
            DataTable dt = new DataTable();
            DataRow drow;

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                       new DAABRequest.Parameter("ID_FINAN", DbType.Int32,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("NRO_CUOTAS", DbType.Int32,ParameterDirection.Output),
                                                       new DAABRequest.Parameter("NRO_DOCUMENTOS", DbType.Int32,ParameterDirection.Output),
                                                       new DAABRequest.Parameter("CODIGO_RESP", DbType.Int32,ParameterDirection.Output),
                                                       new DAABRequest.Parameter("MENS_RESP", DbType.String,ParameterDirection.Output),
												       new DAABRequest.Parameter("CUR_SALIDA", DbType.Object,ParameterDirection.Output)
											       };

                arrParam[0].Value = financiamiento_id;

                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".DETALLE_DOCUMENTOS_FINANCIADOS";
                obRequest.Parameters.AddRange(arrParam);

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                dt.Columns.Add("SIOPTV_NRO_DOC_NEW", typeof(string));
                dt.Columns.Add("SIOPTD_FEC_EMI", typeof(DateTime));
                dt.Columns.Add("SIOPTD_FEC_VEN", typeof(DateTime));
                dt.Columns.Add("SIOPTV_MONEDA", typeof(string));
                dt.Columns.Add("SIOPTN_MONT_DOC", typeof(decimal));
                dt.Columns.Add("SIOPTN_NRO_CUO", typeof(string));
                dt.Columns.Add("SIOPTN_MONT_CUO", typeof(decimal));

                while (dr.Read())
                {
                    drow = dt.NewRow();

                    drow["SIOPTV_NRO_DOC_NEW"] = Funciones.CheckStr(dr["SIOPTV_NRO_DOC_NEW"]);

                    //drow["SIOPTD_FEC_EMI"] = Funciones.CheckDate(dr["SIOPTD_FEC_EMI"]);
                    if (dr["SIOPTD_FEC_EMI"] == null || dr["SIOPTD_FEC_EMI"] == System.DBNull.Value)
                    {
                        drow["SIOPTD_FEC_EMI"] = DBNull.Value;
                    }
                    else
                    {
                        drow["SIOPTD_FEC_EMI"] = Convert.ToDateTime(dr["SIOPTD_FEC_EMI"]);
                    }
                                        
                    //drow["SIOPTD_FEC_VEN"] = Funciones.CheckDate(dr["SIOPTD_FEC_VEN"]);
                    if (dr["SIOPTD_FEC_VEN"] == null || dr["SIOPTD_FEC_VEN"] == System.DBNull.Value)
                    {
                        drow["SIOPTD_FEC_VEN"] = DBNull.Value;
                    }
                    else
                    {
                        drow["SIOPTD_FEC_VEN"] = Convert.ToDateTime(dr["SIOPTD_FEC_VEN"]);
                    }

                    drow["SIOPTV_MONEDA"] = Funciones.CheckStr(dr["SIOPTV_MONEDA"]);
                    drow["SIOPTN_MONT_DOC"] = Funciones.CheckDecimal(dr["SIOPTN_MONT_DOC"]);

                    //drow["SIOPTN_NRO_CUO"] = Funciones.CheckInt(dr["SIOPTN_NRO_CUO"]);
                    if (dr["SIOPTN_NRO_CUO"] == null || dr["SIOPTN_NRO_CUO"] == System.DBNull.Value)
                    {
                        drow["SIOPTN_NRO_CUO"] = "CUOTA INICIAL";
                    }
                    else
                    {
                        drow["SIOPTN_NRO_CUO"] = Convert.ToInt32(dr["SIOPTN_NRO_CUO"]);
                    }


                    
                    drow["SIOPTN_MONT_CUO"] = Funciones.CheckDecimal(dr["SIOPTN_MONT_CUO"]);

                    dt.Rows.Add(drow);
                }

                dynamic _nro_cuotas = obRequest.Parameters[1];
                NroCuotas = Funciones.CheckInt(_nro_cuotas.Value);

                dynamic _nro_documentos = obRequest.Parameters[2];
                NroDocumentos = Funciones.CheckInt(_nro_documentos.Value);

                dynamic _cod_respuesta = obRequest.Parameters[3];
                cod_respuesta = Funciones.CheckInt(_cod_respuesta.Value);

                dynamic _mensaje = obRequest.Parameters[4];
                mensaje = _mensaje.Value;
                
            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }
            return dt;
        }

        public DataTable consultar_DetalleCuotas_OAC(Int32 financiamiento_id, ref Int32 cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - cldalcFinanciamiento_OAC.cs - consultar_DetalleCuotas_OAC";
            IDataReader dr = null;
            string[] sTab = { "Resultado" };
            DataTable dt = new DataTable();
            DataRow drow;

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                       new DAABRequest.Parameter("ID_FINAN", DbType.Int32,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("CODIGO_RESP", DbType.Int32,ParameterDirection.Output),
                                                       new DAABRequest.Parameter("MENS_RESP", DbType.String,ParameterDirection.Output),
												       new DAABRequest.Parameter("CUR_SALIDA", DbType.Object,ParameterDirection.Output)
											       };

                arrParam[0].Value = financiamiento_id;

                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".DETALLE_CUOTAS_FINANCIAMIENTO";
                obRequest.Parameters.AddRange(arrParam);

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                dt.Columns.Add("SIOPTN_NRO_CUO", typeof(Int32));
                dt.Columns.Add("SIOPTV_NRO_DOC", typeof(string));
                dt.Columns.Add("SIOPTN_MONT_CUO", typeof(decimal));
                dt.Columns.Add("SIOPTD_FEC_EMI", typeof(DateTime));
                dt.Columns.Add("SIOPTD_FEC_VEN", typeof(DateTime));
                dt.Columns.Add("SIOPTD_FEC_PAG", typeof(DateTime));
                dt.Columns.Add("SIOPTV_ESTADO", typeof(string));

                while (dr.Read())
                {
                    drow = dt.NewRow();

                    drow["SIOPTN_NRO_CUO"] = Funciones.CheckInt(dr["SIOPTN_NRO_CUO"]);
                    drow["SIOPTV_NRO_DOC"] = Funciones.CheckStr(dr["SIOPTV_NRO_DOC"]);
                    drow["SIOPTN_MONT_CUO"] = Funciones.CheckDecimal(dr["SIOPTN_MONT_CUO"]);
                    drow["SIOPTD_FEC_EMI"] = Funciones.CheckDate(dr["SIOPTD_FEC_EMI"]);
                    drow["SIOPTD_FEC_VEN"] = Funciones.CheckDate(dr["SIOPTD_FEC_VEN"]);

                    if (dr["SIOPTD_FEC_PAG"] == null || dr["SIOPTD_FEC_PAG"] == System.DBNull.Value)
                    {
                        drow["SIOPTD_FEC_PAG"] = DBNull.Value;
                    }
                    else
                    {
                        drow["SIOPTD_FEC_PAG"] = Convert.ToDateTime(dr["SIOPTD_FEC_PAG"]);
                    }


                    drow["SIOPTV_ESTADO"] = Funciones.CheckStr(dr["SIOPTV_ESTADO"]);

                    dt.Rows.Add(drow);
                }

                dynamic _cod_respuesta = obRequest.Parameters[1];
                cod_respuesta = Funciones.CheckInt(_cod_respuesta.Value);

                dynamic _mensaje = obRequest.Parameters[2];
                mensaje = _mensaje.Value;

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }
            return dt;
        }

        public DataTable consultar_Registros_x_Revisar()
        {
            string ubicacion = "Claro.SIOP.Datos - cldalcFinanciamiento_OAC.cs - consultar_Registros_x_Revisar";
            IDataReader dr = null;
            string[] sTab = { "Resultado" };
            DataTable dt = new DataTable();
            DataRow drow;

            cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
            DAABRequest obRequest = obj.CreaRequest();

            try
            {

                DAABRequest.Parameter[] arrParam = {
												       new DAABRequest.Parameter("CUR_SALIDA", DbType.Object,ParameterDirection.Output)
											       };


                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".LISTAR_REGISTROS_X_REVISAR";
                obRequest.Parameters.AddRange(arrParam);

                dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader;

                dt.Columns.Add("SIOPTN_FINAN_ID", typeof(Int32));
                dt.Columns.Add("SIOPTV_NUME_DOC", typeof(string));
                dt.Columns.Add("SIOPTV_ID_CLIEN", typeof(string));
                dt.Columns.Add("SIOPTV_CLIENTE", typeof(string));
                dt.Columns.Add("SIOPTD_FECH_REG", typeof(DateTime));


                while (dr.Read())
                {
                    drow = dt.NewRow();

                    drow["SIOPTN_FINAN_ID"] = Funciones.CheckInt(dr["SIOPTN_FINAN_ID"]);
                    drow["SIOPTV_NUME_DOC"] = Funciones.CheckStr(dr["SIOPTV_NUME_DOC"]);
                    drow["SIOPTV_ID_CLIEN"] = Funciones.CheckStr(dr["SIOPTV_ID_CLIEN"]);
                    drow["SIOPTV_CLIENTE"] = Funciones.CheckStr(dr["SIOPTV_CLIENTE"]);
                    drow["SIOPTD_FECH_REG"] = Funciones.CheckDate(dr["SIOPTD_FECH_REG"]);

                    dt.Rows.Add(drow);
                }

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }
            finally
            {
                obRequest.Parameters.Clear();
                obRequest.Factory.Dispose();
            }
            return dt;
        }

        public void Activar_RegistroEnRevision(Int32 IdFinanciamiento, ref string cod_respuesta, ref string mensaje)
        {
            string ubicacion = "Claro.SIOP.Datos - Activar_RegistroEnRevision";

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("ID_FINAN" ,DbType.Int32 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("CODIGO_RESP" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = IdFinanciamiento;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".ACTIVAR_REGISTROENREVISION";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cod_respuesta = obRequest.Parameters[1];
                cod_respuesta = _cod_respuesta.Value;

                dynamic _mensaje = obRequest.Parameters[2];
                mensaje = _mensaje.Value;

            }
            catch (Exception ex)
            {
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

        }

        public void verificar_Documento_Roaming(Int32 id_cliente, string nro_documento, ref string resultado)
        {
            string ubicacion = "Claro.SIOP.Datos - cldalcFinanciamiento_OAC - verificar_Documento_Roaming";

            try
            {

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUSTOMER_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_NRO_FACT" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_RESULTADO" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = id_cliente;
                arrParam[1].Value = nro_documento;

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcBSCS.PKG_BSCS_GEVENUE_BLOQUEO + ".SP_VAL_ROAMING_FACT";

                obRequest.Parameters.AddRange(arrParam);
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _resultado = obRequest.Parameters[2];
                resultado = _resultado.Value;
                                

            }
            catch (Exception ex)
            {
                resultado = "NO";
                log.Error(ubicacion + " | " + ex.Message.ToString());
            }

        }

        public List<clbeFinanciamiento> consultarReporteFinanciamientoOAC(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_CUENTA" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_ESTADO" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FINI" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("P_FFIN" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUR_SALIDA" ,DbType.Object,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = rpt.CLI_CUE;
                arrParam[1].Value = rpt.EST;
                DateTime fecha_temp;
                if (!rpt.FECHA_INI.Equals(""))
                {
                    if (rpt.FECHA_INI.Equals(rpt.FECHA_FIN))
                    {
                        fecha_temp = DateTime.Parse(rpt.FECHA_INI.ToString());
                        fecha_temp = fecha_temp.AddDays(1);
                        rpt.FECHA_FIN = fecha_temp.ToShortDateString();
                    }    
                }
                

                arrParam[2].Value = rpt.FECHA_INI;
                arrParam[3].Value = rpt.FECHA_FIN;


                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".REPORTE_FINANCIAMIENTO_OAC";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _SIOPTN_FINAN_ID = dr.GetOrdinal("SIOPTN_FINAN_ID");
                    int _SIOPTV_TIPO_DOC = dr.GetOrdinal("SIOPTV_TIPO_DOC");
                    int _SIOPTV_CODI_CLI = dr.GetOrdinal("SIOPTV_CODI_CLI");
                    int _SIOPTV_ID_CLIEN = dr.GetOrdinal("SIOPTV_ID_CLIEN");

                    int _SIOPTV_CLIENTE = dr.GetOrdinal("SIOPTV_CLIENTE");
                    int _SIOPTV_TIPO_PRO = dr.GetOrdinal("SIOPTV_TIPO_PRO");
                    int _SIOPTV_CICLO = dr.GetOrdinal("SIOPTV_CICLO");
                    int _SIOPTN_MONT_DEU = dr.GetOrdinal("SIOPTN_MONT_DEU");
                    int _SIOPTV_ESTA_FIN = dr.GetOrdinal("SIOPTV_ESTA_FIN");
                    int _SIOPTN_MONT_FIN = dr.GetOrdinal("SIOPTN_MONT_FIN"); 
                    int _SIOPTN_CUOT_DES = dr.GetOrdinal("SIOPTN_CUOT_DES");

                    int _SIOPTN_VALO_CUO = dr.GetOrdinal("SIOPTN_VALO_CUO");
                    int _SIOPTN_CUOT_PAG = dr.GetOrdinal("SIOPTN_CUOT_PAG");
                    int _SIOPTV_ESTA_CUE = dr.GetOrdinal("SIOPTV_ESTA_CUE");
                    int _SIOPTV_USUA_REG = dr.GetOrdinal("SIOPTV_USUA_REG");
                    int _SIOPTD_FECH_REG = dr.GetOrdinal("SIOPTD_FECH_REG");
                    int _SIOPTV_REGLA = dr.GetOrdinal("SIOPTV_REGLA");
                    int _SIOPTV_NUME_DOC = dr.GetOrdinal("SIOPTV_NUME_DOC");
                    int _SIOPTN_TOTA_CUO = dr.GetOrdinal("SIOPTN_TOTA_CUO");
                    int _SIOPTD_FEC_EMI = dr.GetOrdinal("SIOPTD_FECH_EMI");

                    int SIOPTV_USUA_ANUL = dr.GetOrdinal("SIOPTV_USUA_ANUL");
                    int SIOPTV_FECHA_ANUL = dr.GetOrdinal("SIOPTV_FECHA_ANUL");
                    int SIOPTV_TIPO_ANUL = dr.GetOrdinal("SIOPTV_TIPO_ANUL");
                    int SIOPTTN_CANTIDAD_ANUL = dr.GetOrdinal("SIOPTTN_CANTIDAD_ANUL");


                    result = new List<clbeFinanciamiento>();
                    while (dr.Read())
                    {

                        clbeFinanciamiento entidad = new clbeFinanciamiento();

                        if (!(dr.IsDBNull(_SIOPTV_NUME_DOC)))
                            entidad.NUM_CLARIFY = dr.GetValue(_SIOPTV_NUME_DOC).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_REGLA)))
                            entidad.TIP_SER = dr.GetValue(_SIOPTV_REGLA).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_USUA_REG)))
                            entidad.usuario = dr.GetValue(_SIOPTV_USUA_REG).ToString();

                        if (!(dr.IsDBNull(_SIOPTD_FECH_REG)))
                            entidad.FEC_REG = DateTime.Parse(dr.GetValue(_SIOPTD_FECH_REG).ToString());

                        if (!(dr.IsDBNull(_SIOPTN_FINAN_ID)))
                            entidad.FIN_ID = dr.GetValue(_SIOPTN_FINAN_ID).ToInteger();
                        /*******************************************************************/
                        if (!(dr.IsDBNull(_SIOPTV_TIPO_DOC)))
                            entidad.DOC_REF_ACT = dr.GetValue(_SIOPTV_TIPO_DOC).ToString();
                        /*******************************************************************/

                        if (!(dr.IsDBNull(_SIOPTV_CODI_CLI)))
                            entidad.CLI_ID = dr.GetValue(_SIOPTV_CODI_CLI).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTV_ID_CLIEN)))
                            entidad.CLI_CUE = dr.GetValue(_SIOPTV_ID_CLIEN).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_CLIENTE)))
                            entidad.CLI_NOM = dr.GetValue(_SIOPTV_CLIENTE).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_TIPO_PRO)))
                            entidad.TIP_DES = dr.GetValue(_SIOPTV_TIPO_PRO).ToString();

                        if (!(dr.IsDBNull(_SIOPTV_CICLO)))
                            entidad.CIC_ACT = dr.GetValue(_SIOPTV_CICLO).ToString();

                        if (!(dr.IsDBNull(_SIOPTN_MONT_DEU)))
                            entidad.MON_FIN_INI = dr.GetValue(_SIOPTN_MONT_DEU).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTV_ESTA_FIN)))
                            entidad.EST = dr.GetValue(_SIOPTV_ESTA_FIN).ToString();

                        if (!(dr.IsDBNull(_SIOPTD_FEC_EMI)))
                            entidad.FEC_ULT_MOD = Convert.ToDateTime(dr.GetValue(_SIOPTD_FEC_EMI).ToString());

                        if (!(dr.IsDBNull(_SIOPTN_MONT_FIN)))
                            entidad.MON_FIN_ACT = dr.GetValue(_SIOPTN_MONT_FIN).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUOT_PAG)))
                            entidad.CUO_CAN_ACT = dr.GetValue(_SIOPTN_CUOT_PAG).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTN_VALO_CUO)))
                            entidad.VAL_CUO_ACT = dr.GetValue(_SIOPTN_VALO_CUO).ToDecimal();

                        if (!(dr.IsDBNull(_SIOPTN_CUOT_DES)))
                            entidad.CUO_DES_ACT = dr.GetValue(_SIOPTN_CUOT_DES).ToInteger();
                        if (!(dr.IsDBNull(_SIOPTN_TOTA_CUO)))
                            entidad.CUO_PRO_INI = dr.GetValue(_SIOPTN_TOTA_CUO).ToInteger();

                        if (!(dr.IsDBNull(_SIOPTV_ESTA_CUE)))
                        {
                            if (dr.GetValue(_SIOPTV_ESTA_CUE).ToString().Equals("A"))
                            {
                                entidad.EST_CUE_ACT = 1;
                            }
                            else
                            {
                                entidad.EST_CUE_ACT = 0;
                            }
                        }

                        //PROY-32477 MSG
                        if (!(dr.IsDBNull(SIOPTV_USUA_ANUL)))
                            entidad.SIOPTV_USUA_ANUL = dr.GetValue(SIOPTV_USUA_ANUL).ToString();
                        if (!(dr.IsDBNull(SIOPTV_FECHA_ANUL)))
                            entidad.SIOPTV_FECHA_ANUL = dr.GetValue(SIOPTV_FECHA_ANUL).ToString();
                        if (!(dr.IsDBNull(SIOPTV_TIPO_ANUL)))
                            entidad.SIOPTV_TIPO_ANUL = dr.GetValue(SIOPTV_TIPO_ANUL).ToString();
                        if (!(dr.IsDBNull(SIOPTTN_CANTIDAD_ANUL)))
                            entidad.SIOPTTN_CANTIDAD_ANUL = dr.GetValue(SIOPTTN_CANTIDAD_ANUL).ToString();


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
