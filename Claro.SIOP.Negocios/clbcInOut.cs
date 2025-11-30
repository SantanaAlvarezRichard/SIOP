using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;
using Claro.SIOP.SAP;
using System.Globalization;

namespace Claro.SIOP.Negocios
{
    public class clbcInOut
    {
        public cldalcInOut vldalc;
        public ClaseSAP sap;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcCiclo));
        public cldalcTransaccionPagos datosWS;
        public cldalcConsultaPagos consultaWS;

        //-------- GB 05-2014
        public List<clbeInOut> consultarInOut(int tipo, string tipofuente, int idfuente, int idservicio, int idfiltro, int idfiltroestado, DateTime fecini, DateTime fecfin, string _idATM)
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.consultarInOut(tipo, tipofuente, idfuente, idservicio, idfiltro, idfiltroestado, fecini, fecfin, _idATM);
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }
            return result;
        }

        public List<clbeInOut> consultarMotivos(int fteDest)
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.consultarMotivos(fteDest);
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }
            return result;
        }

        public clbeInOut AnularPagoSAP(clbeInOut rpt)
        {
            clbeInOut result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new clbeInOut();
                sap = new ClaseSAP();
                result = sap.AnularPagoSAP(rpt);
                if (rpt.MsgError.Contains("se contabiliz") == true)
                    result.resultado = 0;
                else
                    result.resultado = 1;
            }
            catch (Exception ex)
            {
                result = new clbeInOut();
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }
        goto_out:
            return result;
        }

        public clbeInOut ActualizaEstado(clbeInOut rpt, int motivo)
        {
            clbeInOut result = null;
            if (rpt == null)
                goto goto_out;
            decimal idcorrelativo = 0;
            int coderr = 0;
            string deterr = null;
            result = rpt;
            try
            {
                vldalc = new cldalcInOut();
                idcorrelativo = rpt.IdCor;
                vldalc.ActualizaEstado(idcorrelativo, rpt.Usuanu, motivo, Convert.ToInt32(rpt.resultado), Convert.ToString(rpt.MsgError), Convert.ToString(rpt.Observaciones), Convert.ToString(rpt.DesMotanu), ref coderr, ref deterr);
            }
            catch (Exception ex)
            {
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }
        goto_out:
            return result;
        }

        public clbeInOut IngresarPagoSAP(clbeInOut rpt)
        {
            if (rpt == null)
                goto goto_out;
            try
            {
                sap = new ClaseSAP();
                rpt = sap.IngresarPagoSAP(rpt);
                if (rpt.MsgError.Length > 29)
                    if (rpt.MsgError.Substring(0, 30) == "Pago se realizo correctamente.")
                        rpt.resultado = 0;
                    else rpt.resultado = 1;
                else
                    rpt.resultado = 1;
            }
            catch (Exception ex)
            {
                rpt = new clbeInOut();
                rpt.resultado = 1;
                rpt.MsgError = ex.Message.ToString();
            }
        goto_out:
            return rpt;
        }

        public List<clbeInOut> ReporteTPI(DateTime fecini, DateTime fecfin, int tipobusqueda)
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.reporteTPI(fecini, fecfin, tipobusqueda);
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte TPI: ", ex.Message)));
                result = null;
            }
            return result;
        }

        public List<clbeInOut> ReporteAuditoria(DateTime fecini, DateTime fecfin, String user, Int16 filtro)
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.reporteAuditoria(fecini, fecfin, user, filtro);
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte Auditoria: ", ex.Message)));
                result = null;
            }
            return result;
        }

        public clbeInOut ingresoPagoWS(clbeInOut rpt)
        {
            clbeInOut result = null;
            if (rpt == null)
                goto goto_out;

            try
            {
                result = new clbeInOut();
                datosWS = new cldalcTransaccionPagos();

                result = datosWS.crearPago(rpt);

            }
            catch (Exception ex)
            {
                result = new clbeInOut();
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }

        goto_out:
            return result;
        }

        public clbeInOut anularPagoWS(clbeInOut rpt)
        {
            clbeInOut result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeInOut();
                datosWS = new cldalcTransaccionPagos();
                result = datosWS.anularPago(rpt);
            }
            catch (Exception ex)
            {
                result = new clbeInOut();
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }

        goto_out:
            return result;
        }

        //public List<clbeInOut> consultaEstadoCuentaWS(string CliNroDocIdent, string FechaDesde, string TipoConsulta, string TipoServ) // agayoso 26/09/2013
        public List<clbeInOut> consultaEstadoCuentaWS(string CliNroDocIdent, string FechaDesde, string TipoConsulta, string TipoServ, ref string codres, ref string desres)
        {
            List<clbeInOut> result = null;
            try
            {
                result = new List<clbeInOut>();
                consultaWS = new cldalcConsultaPagos();
                //result = consultaWS.consultaEstadoCuenta(CliNroDocIdent, FechaDesde, TipoConsulta, TipoServ);// agayoso 26/09/2013
                result = consultaWS.consultaEstadoCuenta(CliNroDocIdent, FechaDesde, TipoConsulta, TipoServ, ref codres, ref desres);
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Entidades Activas Error: ", ex.Message)));
                result = null;
            }
            return result;
        }

        public String consultarSequencial(String tipo)
        {
            String sequencial = null;
            try
            {
                vldalc = new cldalcInOut();
                sequencial = vldalc.consultarSecuencial(tipo);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Obtener Secuencial para transacciones de pago.: ", ex.Message)));
                sequencial = null;
            }
            return sequencial;
        }

        public clbeInOut PagoLDI(clbeInOut rpt)
        {
            clbeInOut result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeInOut();
                vldalc = new cldalcInOut();
                result = vldalc.PagoLDI(rpt);
            }
            catch (Exception ex)
            {
                result = new clbeInOut();
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }
        goto_out:
            return result;
        }

        public clbeInOut obtenerFlagOAC()
        {
            clbeInOut result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new clbeInOut();
                result.Estado = vldalc.obtenerFlagOAC();

            }
            catch (Exception ex)
            {
                result.resultado = -1;
                result.MsgError = ex.Message.ToString();
            }
            return result;
        }

        /**
         * Nombre: ReporteSaldosFavor
         * Descripción: Envía los parámetros para el filtrado de resultados en la Tabla del Formulario Reporte de Saldos a Favor.
         * Fecha: 10/12/2014
         * Autor: Gary Velásquez
         * 
         */
        public List<clbeInOut> ReporteSaldosAFavor(int tipoBusq, String fecIni, String fecFin, string entidad,
            string idMoneda, string codOrigen, string idnPago, int estado, string estdoc)
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.reporteSaldosAFavor(tipoBusq, fecIni, fecFin, entidad, idMoneda, codOrigen, idnPago, estado, estdoc);
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte Reporte Saldos: ", ex.Message)));
                result = null;
            }
            return result;
        }

        /**
       * Nombre: InsertarSaldosAFavor
       * Descripción: Envía los parámetros para el el registro de la Consulta para ser almacenados en Base de datos.
       * Fecha: 10/12/2014
       * Autor: Gary Velásquez
       * 
       */
        public clbeInOut InsertarSaldosAFavor(clbeInOut rpt)
        {
            clbeInOut result = null;
            if (rpt == null)
                goto goto_out;

            int idReg = 0;
            int coderr = 0;
            string deterr = null;
            result = rpt;
            try
            {
                vldalc = new cldalcInOut();

                String fecPagIni = rpt.RSFFecPagoIni;
                String fecPagFin = rpt.RSFFecPagoFin;
                String fecRegPagIni = rpt.RSFFecRegPagoIni;
                String fecregPagFin = rpt.RSFFecRegPagoFin;

                String usuario = (rpt.RSFUsuario == null || rpt.RSFUsuario.Length == 0) ? "" : rpt.RSFUsuario;
                String entidad = (rpt.RSFEntidad == null || rpt.RSFEntidad.Length == 0) ? "" : rpt.RSFEntidad;
                String entidadDesc = (rpt.RSFEntidadDesc == null || rpt.RSFEntidadDesc.Length == 0) ? "" : rpt.RSFEntidadDesc;
                String idMoneda = (rpt.RSFMoneda == null || rpt.RSFMoneda.Length == 0) ? "" : rpt.RSFMoneda;
                String idMonedaDesc = (rpt.RSFMonedaDesc == null || rpt.RSFMonedaDesc.Length == 0) ? "" : rpt.RSFMonedaDesc;
                String codOrigen = (rpt.RSFOrigen == null || rpt.RSFOrigen.Length == 0) ? "" : rpt.RSFOrigen;
                String codOrigenDesc = (rpt.RSFOrigenDesc == null || rpt.RSFOrigenDesc.Length == 0) ? "" : rpt.RSFOrigenDesc;
                String estdoc = (rpt.RSFEstDoc == null || rpt.RSFEstDoc.Length == 0) ? "" : rpt.RSFEstDoc;
                String estdocDesc = (rpt.RSFEstDocDesc == null || rpt.RSFEstDocDesc.Length == 0) ? "" : rpt.RSFEstDocDesc;
                String idnPago = (rpt.RSFIdnPago == null || rpt.RSFIdnPago.Length == 0) ? "" : rpt.RSFIdnPago;
                int estado = Convert.ToInt16((rpt.RSFEstado == null || rpt.RSFEstado.Length == 0) ? "0" : rpt.RSFEstado);

                vldalc.InsertarSaldosAFavor(fecPagIni, fecPagFin, fecRegPagIni, fecregPagFin,
                           usuario, entidad, idMoneda, codOrigen, idnPago,
                           estado, estdoc, entidadDesc, idMonedaDesc, codOrigenDesc, estdocDesc, ref idReg, ref  coderr, ref  deterr);
            }
            catch (Exception ex)
            {
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }
        goto_out:
            return result;
        }


        /**
       * Nombre: EliminarSaldosAFavor
       * Descripción: Elminado lògico de una Consulta del formulario Saldos a Favor
       * Fecha: 18/12/2014
       * Autor: Gary Velásquez
       * 
       */
        public clbeInOut EliminarSaldosAFavor(int idRegConsulta, String flagActivo)
        {
            clbeInOut result = null;
            if (idRegConsulta == null)
                goto goto_out;

            int coderr = 0;
            string deterr = null;
            try
            {
                vldalc = new cldalcInOut();

                vldalc.EliminarSaldosAFavor(idRegConsulta, flagActivo,
                    ref  coderr, ref  deterr);
            }
            catch (Exception ex)
            {
                result.resultado = 1;
                result.MsgError = ex.Message.ToString();
            }
        goto_out:
            return result;
        }

        /**
         * Nombre: ListaOrigenFacturador
         * Descripción: Lista los resultados de la consulta para llenar el Combo Origen facturación del reporte Saldos a Favor.
         * Fecha: 11/12/2014
         * Autor: Gary Velásquez
         * 
         */
        public List<clbeInOut> ListaOrigenFacturador()
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.listarOrigenFacturador();
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte Reporte Saldos - Combo Facrurador: ", ex.Message)));
                result = null;
            }
            return result;
        }


        /**
         * Nombre: ListaEstado de Documentos
         * Descripción: Lista los resultados de la consulta para llenar el Combo Estado de Documentos del reporte Saldos a Favor.
         * Fecha: 15/12/2014
         * Autor: Henry Huamani
         * 
         */

        public List<clbeInOut> ListaEstadoDocumento()
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.listarEstadoDocumento();
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte Reporte Saldos - Combo Facrurador: ", ex.Message)));
                result = null;
            }
            return result;
        }


        /**
         * Nombre: ListaEntidades
         * Descripción: Lista los resultados de la consulta para llenar el Combo Lista Entidades del reporte Saldos a Favor.
         * Fecha: 26/01/2015
         * Autor: Gary Velásquez
         * 
         */


        public List<clbeInOut> ListaEntidades()
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.ListaEntidades();
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte Reporte Saldos - Combo Entidades: ", ex.Message)));
                result = null;
            }
            return result;
        }

        /**
       * Nombre: ListaMonedas
       * Descripción: Lista los resultados de la consulta para llenar el Combo Monedas del reporte Saldos a Favor.
       * Fecha: 15/12/2014
       * Autor: Gary Velásquez
       * 
       */
        public List<clbeInOut> ListaMonedas()
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.ListaMoneda();
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte Reporte Saldos - Combo Monedas: ", ex.Message)));
                result = null;
            }
            return result;
        }

        /**
       * Nombre: ListaEstados
       * Descripción: Lista los resultados de la consulta para llenar el Combo Estados del reporte Saldos a Favor.
       * Fecha: 08/01/2015
       * Autor: Gary Velásquez
       * 
       */
        public List<clbeInOut> ListaEstados()
        {
            List<clbeInOut> result = null;
            try
            {
                vldalc = new cldalcInOut();
                result = new List<clbeInOut>();
                result = vldalc.ListaEstados();
                if (result == null) result = new List<clbeInOut>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", "-", "] - Reporte Reporte Saldos - Combo Monedas: ", ex.Message)));
                result = null;
            }
            return result;
        }

        // GB - MARZO 2014 ****************************************
        public List<clbeInOut> ListarAtmActivos()
        {
            return new cldalcInOut().ListarAtmActivos();
        }

    }
}
