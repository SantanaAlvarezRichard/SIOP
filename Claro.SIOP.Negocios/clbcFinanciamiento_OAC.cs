using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;
using System.Data;

namespace Claro.SIOP.Negocios
{
    public class clbcFinanciamiento_OAC
    {


        private static readonly ILog log = LogManager.GetLogger(typeof(clbcMontoAjuste));
        
        public List<clbeOAC_Documento> consultarDocumentos_a_Financiar_OAC(string aplicacion, string idcliente, string tipo_servicio, ref string mensaje)
        {

            List<clbeOAC_Documento> result = null;

            try
            {
                result = new List<clbeOAC_Documento>();
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                result = vldalc.consultarDocumentos_a_Financiar_OAC(aplicacion, idcliente, tipo_servicio, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - consultarDocumentos_a_Financiar_OAC | " + ex.Message.ToString());
            }

            return result;
        }
        
        public void consultarReglasFinanciamiento_NoRoaming(string tipo_producto, decimal monto_deuda, int numero_cuotas, decimal porcentaje_monto_inicial, ref string regla, ref string mensaje, ref Int32 flag_encontrado)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.consultarReglasFinanciamiento_NoRoaming(tipo_producto,monto_deuda,numero_cuotas,porcentaje_monto_inicial, ref regla, ref mensaje, ref flag_encontrado);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - consultarReglasFinanciamiento_NoRoaming | " + ex.Message.ToString());
            }

        }

        public void consultarReglasFinanciamiento_Roaming(DateTime CAN_ALT1, int CAN_ALT2, int CAN_ALT3, int CAN_ALT4, ref decimal descuento, ref int max_cuotas, ref decimal cuota_min_inicial, ref Int32 flag_encontrado)
        {
            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.consultarReglasFinanciamiento_Roaming(CAN_ALT1, CAN_ALT2, CAN_ALT3, CAN_ALT4, ref descuento, ref max_cuotas, ref cuota_min_inicial, ref flag_encontrado);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - consultarReglasFinanciamiento_Roaming | " + ex.Message.ToString());
            }
        }
        
        public void registrar_Financiamiento_OAC(clbeOAC_Financiamiento Financiamiento, ref Int32 cod_financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.registrar_Financiamiento_OAC(Financiamiento, ref cod_financiamiento, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - registrar_Financiamiento_OAC | " + ex.Message.ToString());
            }

        }

        public void registrar_Documento_OAC(clbeOAC_Documento Documento, ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.registrar_Documento_OAC(Documento, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - registrar_Documento_OAC | " + ex.Message.ToString());
            }

        }

        public List<clbeOAC_Financiamiento> consultar_Financiamiento_OAC(string nro_documento, ref Int32 cod_respuesta, ref string mensaje)
        {

            List<clbeOAC_Financiamiento> result = null;

            try
            {
                result = new List<clbeOAC_Financiamiento>();
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                result = vldalc.consultar_Financiamiento_OAC(nro_documento, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - consultar_Financiamiento_OAC | " + ex.Message.ToString());
            }

            return result;
        }

        public void VALIDAR_CANT_FINAN(string nro_documento, ref Int32 cod_respuesta, ref string mensaje, ref Int32 cant_registrados_sga, ref Int32 cant_vigentes_sga, ref Int32 cant_registrados_bscs, ref Int32 cant_vigentes_bscs, ref Int32 cant_vigentes_per_masivo_sga, ref Int32 cant_vigentes_per_corporativo_sga, ref Int32 cant_vigentes_per_masivo_bscs, ref Int32 cant_vigentes_per_corporativo_bscs)
        {
            try
            {
                
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.VALIDAR_CANT_FINAN(nro_documento, ref cod_respuesta, ref mensaje, ref cant_registrados_sga, ref cant_vigentes_sga,ref cant_registrados_bscs, ref cant_vigentes_bscs, ref cant_vigentes_per_masivo_sga, ref cant_vigentes_per_corporativo_sga, ref cant_vigentes_per_masivo_bscs, ref cant_vigentes_per_corporativo_bscs);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - clbcFinanciamiento_OAC - consultar_Financiamiento_OAC | " + ex.Message.ToString());
            }

        }

        public List<clbeOAC_Documento> consultar_Documento_OAC(Int32 cod_financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {

            List<clbeOAC_Documento> result = null;

            try
            {
                result = new List<clbeOAC_Documento>();
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                return vldalc.consultar_Documento_OAC(cod_financiamiento, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - consultar_Documento_OAC | " + ex.Message.ToString());
            }

            return result;
        }

        public void modificar_Financiamiento_OAC(clbeOAC_Financiamiento Financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.modificar_Financiamiento_OAC(Financiamiento, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - modificar_Financiamiento_OAC | " + ex.Message.ToString());
            }

        }

        public void eliminar_Documento_OAC(Int32 cod_financiamiento, ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.eliminar_Documento_OAC(cod_financiamiento, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - eliminar_Documento_OAC | " + ex.Message.ToString());
            }

        }

        public DataTable consultar_Parametros_OAC(ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                return vldalc.consultar_Parametros_OAC(ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - consultar_Documento_OAC | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
                return null;
            }

        }

        public List<clbeOAC_Financiamiento> consultarDatosCliente_OAC(ref clbeOAC_Financiamiento rpt, Int32 Flag_busqueda)
        {

            List<clbeOAC_Financiamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeOAC_Financiamiento>();
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                result = vldalc.consultarDatosCliente_OAC(ref rpt, Flag_busqueda);
            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - consultarDatosCliente_OAC | " + ex.Message.ToString());
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public DataTable consultar_DetalleDocumento_OAC(Int32 financiamiento_id, ref Int32 NroCuotas, ref Int32 NroDocumentos, ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {
                
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                return vldalc.consultar_DetalleDocumento_OAC(financiamiento_id, ref NroCuotas, ref NroDocumentos, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - clbcFinanciamiento_OAC.cs - consultar_DetalleDocumento_OAC | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
                return null;
            }

        }

        public DataTable consultar_DetalleCuotas_OAC(Int32 financiamiento_id, ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {

                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                return vldalc.consultar_DetalleCuotas_OAC(financiamiento_id, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - clbcFinanciamiento_OAC.cs - consultar_DetalleCuotas_OAC | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
                return null;
            }

        }

        public DataTable consultar_Registros_x_Revisar()
        {

            try
            {

                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                return vldalc.consultar_Registros_x_Revisar();

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - clbcFinanciamiento_OAC.cs - consultar_Registros_x_Revisar | " + ex.Message.ToString());
                return null;
            }

        }

        public void Activar_RegistroEnRevision(Int32 IDFinanciamiento, ref string cod_respuesta, ref string mensaje)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.Activar_RegistroEnRevision(IDFinanciamiento, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - Activar_RegistroEnRevision | " + ex.Message.ToString());
            }

        }

        public DataTable consultar_metricas_OAC(string origen,string idCliente,DateTime fechainicio, DateTime fechafin, string motivo, ref Int32 cod_respuesta, ref string mensaje)
        {

            try
            {

                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                return vldalc.consultar_metricas_OAC(origen,idCliente,fechainicio, fechafin, motivo, ref cod_respuesta, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - clbcFinanciamiento_OAC.cs - consultar_metricas_OAC | " + ex.Message.ToString());
                cod_respuesta = -1;
                mensaje = ex.Message;
                return null;
            }

        }
        
        public void verificar_Documento_Roaming(Int32 id_cliente, string nro_documento, ref string resultado)
        {

            try
            {
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();

                vldalc.verificar_Documento_Roaming(id_cliente, nro_documento, ref resultado);

            }
            catch (Exception ex)
            {
                log.Error("Claro.SIOP.Negocios - clbcFinanciamiento_OAC - verificar_Documento_Roaming | " + ex.Message.ToString());
            }

        }

        public List<clbeFinanciamiento> consultarReporteFinanciamiento(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeFinanciamiento>();
                cldalcFinanciamiento_OAC vldalc = new cldalcFinanciamiento_OAC();
                vldalc = new cldalcFinanciamiento_OAC();

                result = vldalc.consultarReporteFinanciamientoOAC(ref rpt);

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
