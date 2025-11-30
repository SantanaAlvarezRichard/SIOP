using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;
namespace Claro.SIOP.Negocios

{
    public class clbcFinanciamiento
    {
        public cldalcFinanciamiento vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcFinanciamiento));

        public clbeFinanciamiento registrarNuevoFinanciamiento(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                //if (rpt.action != 2)
                //{
                //    result.msgError = "Ingresar la Operación";
                //    goto goto_out;
                //}

                //if (string.IsNullOrEmpty(rpt.usuario))
                //{
                //    result.msgError = "Ingresar el Usuario";
                //    goto goto_out;
                //}

                //if (string.IsNullOrEmpty(rpt.diasAprobacion))
                //{
                //    result.msgError = "Ingresar los dias a conciliar";
                //    goto goto_out;
               // }

                result = vldalc.registrarNuevoFinanciamiento(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

        public clbeFinanciamiento ActualizaEstadoFinanciamiento(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();
                result = vldalc.ActualizaEstadoFinanciamiento(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeFinanciamiento();
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

        public List<clbeFinanciamiento> consultarDatosFinanciamientoActivo(ref clbeFinanciamiento rpt)
        {
                        
            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeFinanciamiento>();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarDatosFinanciamientoActivo(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public List<clbeFinanciamiento> consultarDatosFinanciamientoEstados(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeFinanciamiento>();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarDatosFinanciamientoEstados(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public clbeFinanciamiento actualizaFinanciamiento(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.actualizaFinanciamiento(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();

            }

            return result;

        }

        public clbeFinanciamiento actualizaEnvioCuotas(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.actualizaEnvioCuotas(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();

            }
            return result;
        }

        public clbeFinanciamiento Obtener_Par_NroCuenta(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.Obtener_Par_NroCuenta(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento Consulta_Existe_Monto(clbeFinanciamiento rpt)
        {
            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;
            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.Consulta_Existe_Monto(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeFinanciamiento> consultarDatosFinanciamientoInactivo(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeFinanciamiento>();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarDatosFinanciamientoInactivo(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }


        public List<clbeFinanciamiento> consultarDatosFinanciamientoDesconectado(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeFinanciamiento>();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarDatosFinanciamientoDesconectado(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }


        public List<clbeFinanciamiento> consultarDatosFinanciamientoCompara(ref clbeFinanciamiento rpt)
        {

            List<clbeFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeFinanciamiento>();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarDatosFinanciamientoCompara(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }


        public clbeFinanciamiento consultarCuentasIncompletasBloqueo(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarCuentasIncompletasBloqueo(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 0;
                result.msgError = ex.Message.ToString();

            }

            return result;

        }


        public clbeFinanciamiento consultarEstadoBloqueo(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarEstadoBloqueo(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = -2;
                result.msgError = ex.Message.ToString();

            }

            return result;

        }

        public clbeFinanciamiento consultarEstadoDesBloqueo(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarEstadoDesBloqueo(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = -2;
                result.msgError = ex.Message.ToString();

            }

            return result;

        }

        public clbeFinanciamiento consultarEstadoOCC(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarEnvioCuotasOCC(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();

            }

            return result;

        }

        public clbeFinanciamiento consultarCuentaCliente(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.consultarCuentaCliente(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }

            return result;
        }

        public clbeFinanciamiento Obtiene_CuotasPagadas(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.Obtiene_CuotasPagadas(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();

            }

            return result;

        }

        public clbeFinanciamiento Obtiene_Par_Tipo_OCC(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();

                result = vldalc.Obtiene_Par_Tipo_OCC(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();

            }

            return result;

        }

        public clbeFinanciamiento Consulta_Existe_Lineas(clbeFinanciamiento rpt)
        {

            clbeFinanciamiento result = null;
            if (rpt == null)
                return result;
            try
            {
                result = new clbeFinanciamiento();
                vldalc = new cldalcFinanciamiento();
                result = vldalc.Consulta_Existe_Lineas(rpt);
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = -1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }
   
    }
}
