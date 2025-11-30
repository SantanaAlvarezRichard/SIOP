using System;
using System.Collections;
using System.Collections.Generic;
using Claro.SIOP.Entidades;
using System.Configuration;
using Claro.SIOP.WS;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcConsultaPagos
    {
        public cldalcConsultaPagos() { }
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcInOut));

        public List<clbeInOut> consultaEstadoCuenta(string CliNroCuenta, string FechaDesde, string tipoconsulta, string tiposerv, ref string codresp, ref string desresp)
        {
            List<clbeInOut> result = null;
            result = new List<clbeInOut>();
            try
            {
                WS.ConsultaEstadoCuenta.ConsultaEstadoCuenta cec = new WS.ConsultaEstadoCuenta.ConsultaEstadoCuenta();
                WS.ConsultaEstadoCuenta.AuditType audit ; //agayoso 26/09
                
                cec.Url = ConfigurationManager.AppSettings["strRutaWSOACEstadoCuenta"];
                
                string txId;
                string pCodAplicacion;
                string pUsuarioAplic;
                string pTipoConsulta;
                string pTipoServicio;
                string pCliNroCuenta;
                string pNroTelefono;
                string pFlagSoloSaldo;
                string pFlagSoloDisputa;
                DateTime pFechaDesde;
                DateTime pFechaHasta;
                string pTamanoPagina;
                string pNroPagina;

                //DateTime fdesde;
                //DateTime fhasta;
                Claro.SIOP.WS.ConsultaEstadoCuenta.DetalleEstadoCuentaCabType[] xEstadoCuenta;

                //fdesde = ConfigurationManager.AppSettings["CONC_OAC_EECC_pFechaDesde"];//System.DateTime.Now.AddDays(-60);
                //fhasta = ConfigurationManager.AppSettings["CONC_OAC_EECC_pFechaHasta"];//System.DateTime.Now;
                

                txId = ""; 
                pCodAplicacion = ConfigurationManager.AppSettings["CONC_OAC_pCodAplicacion"];
                pUsuarioAplic = "";
                pTipoConsulta = tipoconsulta;
                pTipoServicio = tiposerv;
                pCliNroCuenta = CliNroCuenta;
                pNroTelefono = "";
                pFlagSoloDisputa = "";
                pFlagSoloSaldo = "";
                pFechaDesde = System.DateTime.Now.AddMonths(Convert.ToInt32(ConfigurationManager.AppSettings["CONC_OAC_EECC_pMeses"])); //Convert.ToDateTime("01/01/1900");
                pFechaHasta = System.DateTime.Now;
                pTamanoPagina = ""; // 100; 
                pNroPagina = ""; //1; 


                audit = cec.consultaEstadoCuenta(
                                        txId,
                                        pCodAplicacion,
                                        pUsuarioAplic,
                                        pTipoConsulta,
                                        pTipoServicio,
                                        pCliNroCuenta,
                                        pNroTelefono,
                                        pFlagSoloSaldo,
                                        pFlagSoloDisputa,
                                        pFechaDesde,
                                        pFechaHasta,
                                        pTamanoPagina,
                                        pNroPagina,
                                        out xEstadoCuenta);

                codresp = audit.errorCode;
                desresp = audit.errorMsg;

                if (codresp == "0")
                {

                    for (int i = 0; i < xEstadoCuenta.Length; i++)
                    {

                        WS.ConsultaEstadoCuenta.DetalleEstadoCtaType[] dect = new WS.ConsultaEstadoCuenta.DetalleEstadoCtaType[i];
                        
                        dect = xEstadoCuenta[i].xDetalleTrx;
                        
                        clbeInOut item = new clbeInOut();
                            item.xNombreCliente = xEstadoCuenta[i].xNombreCliente;
                            item.xDeudaActual = xEstadoCuenta[i].xDeudaActual.ToDecimal();
                            item.xDeudaVencida = xEstadoCuenta[i].xDeudaVencida.ToDecimal();
                            item.xTotalMontoDisputa = xEstadoCuenta[i].xTotalMontoDisputa.ToDecimal();
                            item.xFechaUltFactura = xEstadoCuenta[i].xFechaUltFactura;
                            item.xFechaUtlPago = xEstadoCuenta[i].xFechaUtlPago;
                            item.xCodCuenta = xEstadoCuenta[i].xCodCuenta;
                            item.xCodCuentaAlterna = xEstadoCuenta[i].xCodCuentaAlterna;
                            item.xDescUbigeo = xEstadoCuenta[i].xDescUbigeo;
                            item.xTipoCliente = xEstadoCuenta[i].xTipoCliente;
                            item.xEstadoCuenta = xEstadoCuenta[i].xEstadoCuenta;
                            item.xFechaActivacion = xEstadoCuenta[i].xFechaActivacion;
                            item.xCicloFacturacion = xEstadoCuenta[i].xCicloFacturacion;
                            item.xLimiteCredito = xEstadoCuenta[i].xLimiteCredito.ToDecimal();
                            item.xCreditScore = xEstadoCuenta[i].xCreditScore;
                            item.xTipoPago = xEstadoCuenta[i].xTipoPago;

                            if (dect.Length == 0)
                            {
                                result.Add(item);
                            }
                            else
                            {
                                for (int x = dect.Length-1; x > -1; x--)
                                {//{for (int x = 0; x < dect.Length; x++)
                                    clbeInOut itemdet = new clbeInOut();
                                    itemdet.xNombreCliente = xEstadoCuenta[i].xNombreCliente;
                                    itemdet.xDeudaActual = xEstadoCuenta[i].xDeudaActual.ToDecimal();
                                    itemdet.xDeudaVencida = xEstadoCuenta[i].xDeudaVencida.ToDecimal();
                                    itemdet.xTotalMontoDisputa = xEstadoCuenta[i].xTotalMontoDisputa.ToDecimal();
                                    itemdet.xFechaUltFactura = xEstadoCuenta[i].xFechaUltFactura;
                                    itemdet.xFechaUtlPago = xEstadoCuenta[i].xFechaUtlPago;
                                    itemdet.xCodCuenta = xEstadoCuenta[i].xCodCuenta;
                                    itemdet.xCodCuentaAlterna = xEstadoCuenta[i].xCodCuentaAlterna;
                                    itemdet.xDescUbigeo = xEstadoCuenta[i].xDescUbigeo;
                                    itemdet.xTipoCliente = xEstadoCuenta[i].xTipoCliente;
                                    itemdet.xEstadoCuenta = xEstadoCuenta[i].xEstadoCuenta;
                                    itemdet.xFechaActivacion = xEstadoCuenta[i].xFechaActivacion;
                                    itemdet.xCicloFacturacion = xEstadoCuenta[i].xCicloFacturacion;
                                    itemdet.xLimiteCredito = xEstadoCuenta[i].xLimiteCredito.ToDecimal();
                                    itemdet.xCreditScore = xEstadoCuenta[i].xCreditScore;
                                    itemdet.xTipoPago = xEstadoCuenta[i].xTipoPago;

                                    itemdet.xTipoDocumento = dect[x].xTipoDocumento;
                                    itemdet.xNroDocumento = dect[x].xNroDocumento;
                                    itemdet.xDescripDocumento = dect[x].xDescripDocumento;
                                    itemdet.xEstadoDocumento = dect[x].xEstadoDocumento;

                                    if (dect[x].xFechaRegistro.Length > 0)
                                        itemdet.xFechaRegistro = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dect[x].xFechaRegistro.ToString()));
                                    else itemdet.xFechaRegistro = "";
                                    if (dect[x].xFechaEmision.Length > 0)
                                        itemdet.xFechaEmision = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dect[x].xFechaEmision.ToString()));
                                    else itemdet.xFechaEmision = "";
                                    if (dect[x].xFechaVencimiento.Length > 0)
                                        itemdet.xFechaVencimiento = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dect[x].xFechaVencimiento.ToString()));
                                    else itemdet.xFechaVencimiento = "";
                                    itemdet.xMoneda = dect[x].xTipoMoneda;
                                    itemdet.xMontoDocumento = dect[x].xMontoDocumento.ToDecimal();
                                    itemdet.xMontoFco = dect[x].xMontoFco.ToDecimal();
                                    itemdet.xMontoFinan = dect[x].xMontoFinan.ToDecimal();
                                    itemdet.xSaldo = dect[x].xSaldoDocumento.ToDecimal();
                                    itemdet.xSaldoFco = dect[x].xSaldoFco.ToDecimal();
                                    itemdet.xSaldoFinan = dect[x].xSaldoFinan.ToDecimal();
                                    itemdet.xDeudaPEN = dect[x].xMontoSoles.ToDecimal();
                                    itemdet.xDeudaUSD = dect[x].xMontoDolares.ToDecimal();
                                    itemdet.xCargo = dect[x].xCargo.ToDecimal();
                                    itemdet.xAbono = dect[x].xAbono.ToDecimal();
                                    if (itemdet.xCargo > 0)
                                        itemdet.xSaldoCuenta = String.Format("{0:0.00}", itemdet.xCargo);
                                    else if (itemdet.xAbono > 0)
                                        itemdet.xSaldoCuenta = String.Format("{0:0.00}", itemdet.xAbono * -1);
                                    else
                                        itemdet.xSaldoCuenta = String.Format("{0:0.00}", 0);

                                    itemdet.xNroOperacionPago = dect[x].xNroOperacionPago;
                                    if (dect[x].xFechaPago.Length > 0)
                                        itemdet.xFechaPago = String.Format("{0:dd/MM/yyyy}", Convert.ToDateTime(dect[x].xFechaPago.ToString()));
                                    else itemdet.xFechaPago = "";
                                    itemdet.xFormaPago = dect[x].xFormaPago;
                                    itemdet.xDocAnio = dect[x].xDocAnio.ToDecimal();
                                    itemdet.xDocMes = dect[x].xDocMes.ToDecimal();
                                    itemdet.xDocAnioVenc = dect[x].xDocAnioVenc.ToDecimal();
                                    itemdet.xDocMesVenc = dect[x].xDocMesVenc.ToDecimal();
                                    itemdet.xFlagCargoCta = dect[x].xFlagCargoCta;
                                    itemdet.xNroTicket = dect[x].xNroTicket;
                                    itemdet.xMontoReclamado = dect[x].xMontoReclamado.ToDecimal();
                                    itemdet.xTelefono = dect[x].xTelefono;
                                    itemdet.xUsuario = dect[x].xUsuario;
                                    result.Add(itemdet);
                                }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat("", " | ", ex.Message.ToString()));
                result = null;
            }
            return result;
        }
    }
}
