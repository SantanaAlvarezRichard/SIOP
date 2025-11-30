using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcEstadoCuenta
    {

        #region "Variables"

        private cldalcCuentaCorriente vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcEstadoCuenta));

        #endregion

        #region "public"

        public List<clbeCuentaCorriente> consultarEstadoCuentaLdi(ref clbeCliente rpt)
        {
            List<clbeCuentaCorriente> result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new List<clbeCuentaCorriente>();
                vldalc = new cldalcCuentaCorriente();

                if (string.IsNullOrEmpty(rpt.numeroCuenta))
                    goto goto_out;

                result = vldalc.consultarEstadoCuentaLdi(ref rpt);

                if (result == null)
                    result = new List<clbeCuentaCorriente>();
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

        goto_out:
            return result;
        }

        public List<clbeCliente> consultarConciliacionBancariaOld(ref clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();

                if (string.IsNullOrEmpty(rpt.OperadorLdi) || string.Compare(rpt.OperadorLdi,"00") == 0)
                    rpt.OperadorLdi = "";

                if (string.IsNullOrEmpty(rpt.cuentaContable) || string.Compare(rpt.cuentaContable, "00") == 0)
                    rpt.cuentaContable = "";

                if (string.IsNullOrEmpty(rpt.cicloFacturacion) || string.Compare(rpt.cicloFacturacion, "00") == 0) 
                    rpt.cicloFacturacion = "";

                if (string.IsNullOrEmpty(rpt.id) || string.Compare(rpt.id, "00") == 0)
                    rpt.codigo = "";

                if (string.IsNullOrEmpty(rpt.fechaInicio))
                {
                    rpt.msgError = "Ingresar la fecha de inicio";
                    goto goto_out;
                }

                if (string.IsNullOrEmpty(rpt.fechaFinal))
                {
                    rpt.msgError = "Ingresar la fecha final";
                    goto goto_out;
                }

                if (DateTime.Compare(Convert.ToDateTime(rpt.fechaInicio), Convert.ToDateTime(rpt.fechaFinal)) > 0)
                {
                    rpt.msgError = "Error : La fecha de inicio no puede ser mayor que la fecha final";
                    goto goto_out;
                }
                else
                {
                    DateTime fi = Convert.ToDateTime(rpt.fechaInicio);
                    DateTime ff = Convert.ToDateTime(rpt.fechaFinal);
                    string anho = string.Empty;
                    string mes = string.Empty;
                    string dia = string.Empty;

                    anho = Convert.ToString(fi.Year);
                    mes = Convert.ToString(fi.Month);
                    dia = Convert.ToString(fi.Day);

                    if (mes.Length == 1) mes = string.Concat("0", mes);
                    if (dia.Length == 1) dia = string.Concat("0", dia);

                    rpt.fechaInicio = string.Concat(anho, mes, dia);

                    anho = Convert.ToString(ff.Year);
                    mes = Convert.ToString(ff.Month);
                    dia = Convert.ToString(ff.Day);

                    if (mes.Length == 1) mes = string.Concat("0", mes);
                    if (dia.Length == 1) dia = string.Concat("0", dia);

                    rpt.fechaFinal = string.Concat(anho, mes, dia);
                }

                result = vldalc.consultarConciliacionBancariaOld(ref rpt);

            }
            catch (Exception ex)
            {
                log.Info(String.Concat(rpt.cadenaLog4Net," | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

        public List<clbeCliente> consultarPagosOld(ref clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();

                if (string.IsNullOrEmpty(rpt.codigo))
                {
                    rpt.msgError = "Ingrese el Código del Cliente";
                    goto goto_out;
                }

                if (string.IsNullOrEmpty(rpt.fechaInicio))
                {
                    rpt.msgError = "Ingrese la fecha de inicio";
                    goto goto_out;
                }

                if (string.IsNullOrEmpty(rpt.fechaFinal))
                {
                    rpt.msgError = "Ingrese la fecha final";
                    goto goto_out;
                }

                if (DateTime.Compare(Convert.ToDateTime(rpt.fechaInicio), Convert.ToDateTime(rpt.fechaFinal)) > 0)
                {
                    rpt.msgError = "La fecha de inicio no puede ser mayor que la fecha final";
                    goto goto_out;
                }
                else
                {
                    DateTime fi = Convert.ToDateTime(rpt.fechaInicio);
                    DateTime ff = Convert.ToDateTime(rpt.fechaFinal);
                    string anho = string.Empty;
                    string mes = string.Empty;
                    string dia = string.Empty;

                    anho = Convert.ToString(fi.Year);
                    mes = Convert.ToString(fi.Month);
                    dia = Convert.ToString(fi.Day);

                    if (mes.Length == 1) mes = string.Concat("0", mes);
                    if (dia.Length == 1) dia = string.Concat("0", dia);

                    rpt.fechaInicio = string.Concat(anho, mes, dia);

                    anho = Convert.ToString(ff.Year);
                    mes = Convert.ToString(ff.Month);
                    dia = Convert.ToString(ff.Day);

                    if (mes.Length == 1) mes = string.Concat("0", mes);
                    if (dia.Length == 1) dia = string.Concat("0", dia);

                    rpt.fechaFinal = string.Concat(anho, mes, dia);
                }

                result = vldalc.consultarPagosOld(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

        public clbeCliente registrarConciliacion(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new clbeCliente();
                vldalc = new cldalcCuentaCorriente();

                if (rpt.action != 2)
                {
                    result.msgError = "Ingresar la Operación";
                    goto goto_out;
                }

                if (string.IsNullOrEmpty(rpt.usuario))
                {
                    result.msgError = "Ingresar el Usuario";
                    goto goto_out;
                }

                if (string.IsNullOrEmpty(rpt.diasAprobacion))
                {
                    result.msgError = "Ingresar los dias a conciliar";
                    goto goto_out;
                }
                    
                result = vldalc.registrarConciliacion(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString(); 
            }

        goto_out:
            return result;

        }
        
        public List<clbeCliente> consultarRegistroConciliacion(ref clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();

                if (rpt.action != 1)
                {
                    rpt.msgError = "Ingrese la Operación";
                    goto goto_out;
                }

                if (string.IsNullOrEmpty(rpt.fechaInicio))
                {
                    rpt.msgError = "Ingrese la fecha Inicio";
                    goto goto_out;
                }
                                
                if (string.IsNullOrEmpty(rpt.fechaFinal))
                {
                    rpt.msgError = "Ingrese la fecha final";
                    goto goto_out;
                }

                if (DateTime.Compare(Convert.ToDateTime(rpt.fechaInicio), Convert.ToDateTime(rpt.fechaFinal)) > 0)
                {
                    rpt.msgError = "La fecha de inicio no puede ser mayor que la fecha final";
                    goto goto_out;
                }
                else
                {
                    DateTime fi = Convert.ToDateTime(rpt.fechaInicio);
                    DateTime ff = Convert.ToDateTime(rpt.fechaFinal);
                    string anho = string.Empty;
                    string mes = string.Empty;
                    string dia = string.Empty;

                    anho = Convert.ToString(fi.Year);
                    mes = Convert.ToString(fi.Month);
                    dia =  Convert.ToString(fi.Day);

                    if (mes.Length == 1)    mes = string.Concat("0",mes);
                    if (dia.Length == 1)    dia = string.Concat("0",dia);

                    rpt.fechaInicio = string.Concat(anho, mes, dia);

                    anho = Convert.ToString(ff.Year);
                    mes = Convert.ToString(ff.Month);
                    dia = Convert.ToString(ff.Day);

                    if (mes.Length == 1)    mes = string.Concat("0", mes);
                    if (dia.Length == 1)    dia = string.Concat("0", dia);

                    rpt.fechaFinal = string.Concat(anho, mes, dia);
                }

                result = vldalc.consultarRegistroConciliacion(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

        public List<clbeCliente> consultarEstatusAfiliacion(ref clbeCliente rpt)
            {

                List<clbeCliente> result = null;
                if (rpt == null)
                    goto goto_out;

                try
                {
                    result = new List<clbeCliente>();
                    vldalc = new cldalcCuentaCorriente();

                    if (string.IsNullOrEmpty(rpt.nombreBanco))
                        goto goto_out;

                    if (string.IsNullOrEmpty(rpt.fechaInicio))
                    {
                        rpt.msgError = "Ingresar la fecha de inicio";
                        goto goto_out;
                    }

                    if (string.IsNullOrEmpty(rpt.fechaFinal))
                    {
                        rpt.msgError = "Ingresar la fecha final";
                        goto goto_out;
                    }

                    if (string.IsNullOrEmpty(rpt.estado))
                        goto goto_out;

                    if (string.IsNullOrEmpty(rpt.cicloFacturacion))
                        goto goto_out;

                    if (DateTime.Compare(Convert.ToDateTime(rpt.fechaInicio), Convert.ToDateTime(rpt.fechaFinal)) > 0)
                    {
                        rpt.msgError = "Error : La fecha de inicio no puede ser mayor que la fecha final";
                        goto goto_out;
                    }

                    result = vldalc.consultarEstatusAfiliacion(ref rpt);

                }
                catch (Exception ex)
                {
                    log.Error(String.Concat( rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                    result = new List<clbeCliente>(); rpt.msgError = ex.Message.ToString();
                }

            goto_out:
                return result;

            }

        public clbeCliente ingresoPagosLdi(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            vldalc = new cldalcCuentaCorriente();

            try
            {
                result.respuesta = -1;

                if (string.IsNullOrEmpty(rpt.codigo))
                {
                    result.msgError = "Ingrese el código del cliente";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.nroFacturaClaro))
                {
                    result.msgError = "Ingrese la factura claro asociada";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.cuentaContable))
                {
                    result.msgError = "Ingrese la cuenta contable";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.idTransaccion))
                {
                    result.msgError = "Ingrese el Nro referencia";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.nombreBanco))
                {
                    result.msgError = "Ingrese la referencia de pago";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.fechaPago))
                {
                    result.msgError = "Ingrese la fecha de pago";
                    goto salir;
                }
                if (decimal.Compare(rpt.importePago,0) == 0)
                {
                    result.msgError = "Ingrese el monto";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.usuario))
                {
                    result.msgError = "Ingrese el usuario";
                    goto salir;
                }

                result = vldalc.ingresoPagosLdi(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            salir:
            return result;
        }

        public clbeCliente anulacionPagosLdi(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            vldalc = new cldalcCuentaCorriente();

            try
            {
                if (string.IsNullOrEmpty(rpt.codigo))
                {
                    result.msgError = "No existe código del cliente";
                    goto salir;
                }

                if (string.IsNullOrEmpty(rpt.idTransaccion))
                {
                    result.msgError = "No existe Nro referencia";
                    goto salir;
                }

                if (string.IsNullOrEmpty(rpt.nroReciboOld))
                {
                    result.msgError = "No existe ID pago";
                    goto salir;
                }

                if (string.IsNullOrEmpty(rpt.usuario))
                {
                    result.msgError = "Ingrese el usuario";
                    goto salir;
                }

                rpt.importePago = 0;

                result = vldalc.anulacionPagosLdi(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ",ex.Message.ToString()));
                result = new clbeCliente();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            salir:
            return result;
        }

        public List<clbeCliente> consultarPostPagoCabezera(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();

                if (!(string.Compare(rpt.flag, "C") == 0 || string.Compare(rpt.flag, "T") == 0))
                    goto goto_out;

                if (string.IsNullOrEmpty(rpt.numeroCuenta))
                    goto goto_out;

                result = vldalc.consultarPostPagoCabezera(rpt);

                if (result == null)
                    result = new List<clbeCliente>();
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net," | ", ex.Message.ToString()));
                result = null;
            }
        goto_out:
            return result;

        }

        public List<clbeCliente> consultarPostPagoDetalle(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();

                if (!(string.Compare(rpt.flag, "C") == 0 || string.Compare(rpt.flag, "T") == 0))
                    goto goto_out;

                if (string.IsNullOrEmpty(rpt.numeroCuenta))
                    goto goto_out;

                result = vldalc.consultarPostPagoDetalle(rpt);

                if (result == null)
                    result = new List<clbeCliente>();
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }
        goto_out:
            return result;

        }

//nhuaringa Acc cobranza
        public clbeCliente CambioOFFSETmanuala0(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            vldalc = new cldalcCuentaCorriente();

            try
            {
                result.rpta = "-1";

                if (string.IsNullOrEmpty(rpt.CodSegmento))
                {
                    result.msgError = "Ingrese el código del segmento";
                    goto salir;
                }                
                if (string.IsNullOrEmpty(rpt.usuario))
                {
                    result.msgError = "Ingrese el usuario";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.flag))
                {
                    result.msgError = "Ha ocurrido un error con el flag";
                    goto salir;
                }
                
                result = vldalc.CambioOFFSETmanuala0(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.rpta = "1";
                result.msgError = ex.Message.ToString();
            }

        salir:
            return result;
        }

        public clbeCliente EscaleraCobranzaMigracionEsp(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            vldalc = new cldalcCuentaCorriente();

            try
            {
                result.rpta = "-1";

                if (string.IsNullOrEmpty(rpt.campana))
                {
                    result.msgError = "Ingrese la campaña";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.fechaInicio))
                {
                    result.msgError = "Ingrese la fecha de inicio";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.fechaFinal))
                {
                    result.msgError = "Ingrese la fecha final";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.usuario))
                {
                    result.msgError = "Ingrese el usuario";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.flag))
                {
                    result.msgError = "Ha ocurrido un error con el flag";
                    goto salir;
                }
                result = vldalc.EscaleraCobranzaMigracionEsp(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.rpta = "1";
                result.msgError = ex.Message.ToString();
            }

        salir:
            return result;
        }

        public clbeCliente mailsmasivos(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            vldalc = new cldalcCuentaCorriente();

            try
            {
                result.rpta = "-1";

                if (string.IsNullOrEmpty(rpt.CodSegmento ))
                {
                    result.msgError = "Ingrese el código del segmento";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.fechaInicio))
                {
                    result.msgError = "Ingrese la fecha de inicio";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.fechaFinal))
                {
                    result.msgError = "Ingrese la fecha final";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.fechaVencimiento))
                {
                    result.msgError = "Ingrese la fecha de inicio";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.saldodoc))
                {
                    result.msgError = "Ingrese la fecha de inicio";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.tipoCliente ))
                {
                    result.msgError = "Ingrese la fecha de inicio";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.usuario))
                {
                    result.msgError = "Ingrese el usuario";
                    goto salir;
                }
                if (string.IsNullOrEmpty(rpt.flag))
                {
                    result.msgError = "Ha ocurrido un error con el flag";
                    goto salir;
                }
                result = vldalc.mailsmasivos(rpt);
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeCliente();
                result.rpta = "1";
                result.msgError = ex.Message.ToString();
            }

        salir:
            return result;
        }

        public List<clbeCliente> consultarSegmento()
        {
            List<clbeCliente> result = null;
            
            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();


                result = vldalc.consultarSegmento();

            }
            catch (Exception ex)
            {
                //log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();
              
            }

        goto_out:
            return result;

        }

        public List<clbeCliente> consultarCampana()
        {
            List<clbeCliente> result = null;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();


                result = vldalc.consultarCampana();

            }
            catch (Exception ex)
            {
                //log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new List<clbeCliente>();

            }

        goto_out:
            return result;

        }

//nhuaringa Recarga Virtual

        public List<clbeCliente> ExistenPagosCargados(clbeCliente rpt)
        {
            List<clbeCliente> result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCuentaCorriente();
                if (string.IsNullOrEmpty(rpt.fechaPago))
                    goto goto_out;
              
                if (string.IsNullOrEmpty(rpt.nroReferencia))
                    goto goto_out;

                result = vldalc.ExistenPagosCargados(rpt);

                if (result == null)
                    result = new List<clbeCliente>();
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }
        goto_out:
            return result;

        }

        #endregion

    }
}
