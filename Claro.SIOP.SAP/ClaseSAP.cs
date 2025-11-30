using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Data;
using System.Configuration;
using Claro.SIOP.Datos;
using Claro.SIOP.Common;
using Claro.SIOP.Entidades;
using SAP.Middleware.Connector;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
namespace Claro.SIOP.SAP
{
    public class ClaseSAP
    {
        string vflag = ConfigurationManager.AppSettings["FLAG_SAP"];
        public clbeInOut AnularPagoSAP(clbeInOut rpt)// decimal nroDocumento, string motivo, ref string pMensaje)
        {
            cldalcInOut oProcesosSIOP = new cldalcInOut();
            clbeInOut objInOut = new clbeInOut();
            DataTable dtCuentasEntidades = new DataTable();
            DataSet dsDetalle = new DataSet();
            DataSet dsResumen = new DataSet();
            SAPConnector.ZST_RFC_COMPTable cuentas = new SAPConnector.ZST_RFC_COMPTable();
            SAPConnector.ZST_RFC_COMP cuentas_reg = new SAPConnector.ZST_RFC_COMP();
            SAPConnector.BAPIRET2Table Baripet = new SAPConnector.BAPIRET2Table();
            string ejercicio, periodo, fechacont;
            if (vflag == "1")
            {
                try
                {
                    objInOut = oProcesosSIOP.obtenerDatosAnularSAP(rpt.IdDoc);
                    ejercicio = objInOut.Ejercicio;
                    periodo = objInOut.Periodo;
                    fechacont = objInOut.FecCont;
                    SAPConnector.SAPConnector proxy = ConectarSAP();
                    proxy.Zcpag_Rfc_Anula_Documento(ejercicio, fechacont, rpt.Motanu, Convert.ToString(rpt.IdDoc), periodo, "PE01", ref Baripet);
                    dsDetalle.Tables.Add(Baripet.ToADODataTable());
                    rpt.resultado = dsDetalle.Tables[0].Rows[0][1].ToInteger();
                    rpt.MsgError = dsDetalle.Tables[0].Rows[0][3].ToString();

                }
                catch (Exception e)
                {
                    rpt.MsgError = "Error en Datos de SAP" + e.Message;//Imprimir_Registrar_Log(Ruta, "Error al procesar el registro con NUMDOC: " + dr["NUMDOC"].ToString() + " || Detalle del error: " + e.Message);
                }
                finally
                {
                    Baripet.Clear();
                    cuentas.Clear();
                    dsDetalle.Tables.Clear();
                    dsDetalle.Clear();
                    oProcesosSIOP = null;
                    objInOut = null;
                    dtCuentasEntidades = null;
                    dsDetalle = null;
                    dsResumen = null;
                    cuentas = null;
                    cuentas_reg = null;
                    Baripet = null;
                }
                return rpt;
            }
            else
            {
                try
                {
                    objInOut = oProcesosSIOP.obtenerDatosAnularSAP(rpt.IdDoc);
                    ejercicio = objInOut.Ejercicio;
                    periodo = objInOut.Periodo;
                    fechacont = objInOut.FecCont;
                    RfcDestination proxy;
                    proxy = SapConnector();
                    RfcRepository repository = proxy.Repository;
                    IRfcFunction AnularSapDoc = repository.CreateFunction("ZCPAG_RFC_ANULA_DOCUMENTO");
                    AnularSapDoc.SetValue("EJERCICIO", ejercicio);
                    AnularSapDoc.SetValue("FECHA_CONTAB", fechacont);
                    AnularSapDoc.SetValue("MOTIVO_ANULAC", rpt.Motanu);
                    AnularSapDoc.SetValue("NUM_DOCUMENTO", Convert.ToString(rpt.IdDoc));
                    AnularSapDoc.SetValue("PERIODO", periodo);
                    AnularSapDoc.SetValue("SOCIEDAD", "PE02");
                    AnularSapDoc.Invoke(proxy);
                    IRfcTable tblbapiret = AnularSapDoc.GetTable("TI_RETURN");
                    dsDetalle.Tables.Add(RfcTableToDataTable(tblbapiret));
                    rpt.resultado = dsDetalle.Tables[0].Rows[0][2].ToInteger();
                    rpt.MsgError = dsDetalle.Tables[0].Rows[0][3].ToString();
                }
                catch (Exception e)
                {
                    rpt.MsgError = "Error en Datos de SAP" + e.Message;//Imprimir_Registrar_Log(Ruta, "Error al procesar el registro con NUMDOC: " + dr["NUMDOC"].ToString() + " || Detalle del error: " + e.Message);
                }
                finally
                {
                    Baripet.Clear();
                    cuentas.Clear();
                    dsDetalle.Tables.Clear();
                    dsDetalle.Clear();
                    oProcesosSIOP = null;
                    objInOut = null;
                    dtCuentasEntidades = null;
                    dsDetalle = null;
                    dsResumen = null;
                    cuentas = null;
                    cuentas_reg = null;
                    Baripet = null;
                }
                return rpt;
            }
        }

        public clbeInOut IngresarPagoSAP(clbeInOut rpt)
        {
            cldalcInOut oProcesosSIOP = new cldalcInOut();
            DataTable dtCuentasEntidades = new DataTable();
            DataSet dsDetalle = new DataSet();
            DataSet dsResumen = new DataSet();
            SAPConnector.ZST_RFC_COMPTable pagos = new SAPConnector.ZST_RFC_COMPTable();
            SAPConnector.ZST_RFC_COMP pagos_reg = new SAPConnector.ZST_RFC_COMP();
            SAPConnector.BAPIRET2Table Baripet = new SAPConnector.BAPIRET2Table();
            string oficinavtas, usuario, Nroat, nrooperacion;
            try
            {
                oficinavtas = rpt.CodAgencia;
                usuario = rpt.Usuanu;
                nrooperacion = Convert.ToString(rpt.pNroOperacion);
                nrooperacion = nrooperacion.Substring(0, 3) + nrooperacion.Substring(10, nrooperacion.Length - 10).Trim();

                pagos_reg.Numero_Operacion = nrooperacion;
                pagos_reg.Cliente = rpt.CodCli;
                pagos_reg.Fecha = Funciones.GetDateTimeAsSAPformat(Convert.ToDateTime(rpt.FecPago));
                pagos_reg.Monto = Convert.ToDecimal(rpt.Monto);
                pagos_reg.Via_Pago = "ZEFE";
                pagos_reg.Name1 = rpt.Observaciones;
                pagos_reg.Stcd1 = "";
                pagos_reg.Documento = rpt.pNumeroDoc;
                pagos.Add(pagos_reg);
                if (vflag == "1")
                {
                    SAPConnector.SAPConnector proxy = ConectarSAP();
                    proxy.Zpvu_Rfc_Trs_Pago_Dealer(oficinavtas, usuario, out Nroat, ref pagos, ref Baripet);
                    dsDetalle.Tables.Add(Baripet.ToADODataTable());
                    rpt.resultado = dsDetalle.Tables[0].Rows[0][1].ToInteger();
                    rpt.MsgError = dsDetalle.Tables[0].Rows[0][3].ToString();
                    if (dsDetalle.Tables[0].Rows.Count > 1)
                        rpt.MsgError = rpt.MsgError + dsDetalle.Tables[0].Rows[1][3].ToString();
                }
                else
                {
                    RfcDestination proxy2;
                    proxy2 = SapConnector();
                    RfcRepository repository2 = proxy2.Repository;
                    IRfcFunction pagoDealer = repository2.CreateFunction("ZPVU_RFC_TRS_PAGO_DEALER");
                    pagoDealer.SetValue("OFICINA_VENTAS", oficinavtas);
                    pagoDealer.SetValue("USUARIO", usuario);
                    pagoDealer.Invoke(proxy2);
                    IRfcTable tblBapiret2 = pagoDealer.GetTable("TI_RETURN");
                    IRfcTable tblPagos = pagoDealer.GetTable("TI_PAGOS");

                    tblPagos.Append();
                    tblPagos.SetValue("NUMERO_OPERACION", pagos_reg.Numero_Operacion);
                    tblPagos.SetValue("CLIENTE", pagos_reg.Cliente);
                    tblPagos.SetValue("FECHA", pagos_reg.Fecha);
                    tblPagos.SetValue("MONTO", pagos_reg.Monto);
                    tblPagos.SetValue("VIA_PAGO", pagos_reg.Via_Pago);
                    tblPagos.SetValue("NAME1", pagos_reg.Name1);
                    tblPagos.SetValue("STCD1", pagos_reg.Stcd1);
                    tblPagos.SetValue("DOCUMENTO", pagos_reg.Documento);
                    pagoDealer.SetValue("TI_PAGOS", tblPagos);

                    pagoDealer.Invoke(proxy2);

                    string Mensaje = Convert.ToString(tblBapiret2.GetString("MESSAGE"));
                    dsDetalle.Tables.Add(RfcTableToDataTable(tblBapiret2));
                    dsDetalle.Tables.Add(RfcTableToDataTable(tblPagos));
                    rpt.resultado = dsDetalle.Tables[0].Rows[0][1].ToInteger();
                    rpt.MsgError = dsDetalle.Tables[0].Rows[0][3].ToString();
                    if (dsDetalle.Tables[0].Rows.Count > 1)
                    {
                        rpt.MsgError = rpt.MsgError + dsDetalle.Tables[0].Rows[1][3].ToString();
                    }
                }
            }
            catch (Exception e)
            {
                rpt.MsgError = "Error en Datos de SAP" + e.Message;//Imprimir_Registrar_Log(Ruta, "Error al procesar el registro con NUMDOC: " + dr["NUMDOC"].ToString() + " || Detalle del error: " + e.Message);
            }
            finally
            {
                Baripet.Clear();
                pagos.Clear();
                dsDetalle.Tables.Clear();
                dsDetalle.Clear();
                oProcesosSIOP = null;
                //objInOut = null;
                dtCuentasEntidades = null;
                dsDetalle = null;
                dsResumen = null;
                pagos = null;

                Baripet = null;
            }
            return rpt;
        }

        private SAPConnector.SAPConnector ConectarSAP()
        {

            Type Tipo = Type.GetTypeFromProgID("Seguridad_Test_UTL.clsSeguridad");
            Object obj = Activator.CreateInstance(Tipo);
            string strAplicacion = ConfigurationManager.AppSettings["CON_SAP"].ToString();
            string strUsuario = (string)Tipo.InvokeMember("Usuario", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { strAplicacion });
            string strPassword = (string)Tipo.InvokeMember("Password", System.Reflection.BindingFlags.InvokeMethod, null, obj, new object[] { strAplicacion });
            string strCliente = ConfigurationManager.AppSettings["CLIENTE_SAP"].ToString();
            string strLanguage = ConfigurationManager.AppSettings["IDIOMA_SAP"].ToString();
            string strApplicationServer = ConfigurationManager.AppSettings["SERVIDOR_SAP"].ToString();
            string strSistema = ConfigurationManager.AppSettings["SISTEMA_SAP"].ToString();
            SAPConnector.SAPConnector proxy = new SAPConnector.SAPConnector("CLIENT=" + strCliente + " USER=" + strUsuario + " PASSWD=" + strPassword + " LANG=" + strLanguage + " ASHOST=" + strApplicationServer + " SYSNR=" + strSistema);
            return proxy;

        }

        public static RfcDestination SapConnector()
        {
            SAPSystemConectar.SAPSystemConectar sapCfg = null;
            if (!RfcDestinationManager.IsDestinationConfigurationRegistered())
            {
                sapCfg = new SAPSystemConectar.SAPSystemConectar();
                RfcDestinationManager.RegisterDestinationConfiguration(sapCfg);
                sapCfg = null;
            }
            RfcDestination sapRfcDestination = RfcDestinationManager.GetDestination("PARCON");
            return sapRfcDestination;
        }

        private DataTable RfcTableToDataTable(IRfcTable rfcTable)
        {
            DataTable dtRet = new DataTable();
            for (int liElement = 0; liElement < rfcTable.ElementCount; liElement++)
            {
                RfcElementMetadata rfcEMD = rfcTable.GetElementMetadata(liElement);
                dtRet.Columns.Add(rfcEMD.Name, Type.GetType("System.String"));
            }

            foreach (IRfcStructure row in rfcTable)
            {
                DataRow dr = dtRet.NewRow();
                for (int liElement = 0; liElement < rfcTable.ElementCount; liElement++)
                {
                    RfcElementMetadata rfcEMD = rfcTable.GetElementMetadata(liElement);
                    dr[rfcEMD.Name] = row.GetValue(rfcEMD.Name).ToString();

                }
                dtRet.Rows.Add(dr);
            }
            return dtRet;
        }

    }
}
