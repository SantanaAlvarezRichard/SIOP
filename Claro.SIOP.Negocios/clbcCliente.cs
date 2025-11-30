using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcCliente
    {
        public cldalcCliente vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcCliente));


        public clbeCliente consultarClientexCelularEx(clbeCliente rpt)
        {

            clbeCliente result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeCliente();
                vldalc = new cldalcCliente();

                if (string.IsNullOrEmpty(rpt.telefono))
                    goto goto_out;

                result = vldalc.consultarClientexCelularEx(rpt);

                if (result == null)
                    result = new clbeCliente();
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

        public clbeCliente consultarRazonSocial(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeCliente();
                vldalc = new cldalcCliente();

                if (string.IsNullOrEmpty(rpt.codigo))
                {
                    result.msgError = "Ingrese el código del cliente";
                    goto goto_out;
                }

                result = vldalc.consultarRazonSocial(rpt);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - RazónSocial Error: ", ex.Message.ToString())));
                result = new clbeCliente(); result.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

        public clbeCliente consultarClienteCobilling(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            result = new clbeCliente();
            vldalc = new cldalcCliente();

            try
            {

                if (string.IsNullOrEmpty(rpt.codigo))
                {
                    rpt.msgError = "ingrese el código";
                    return result;
                }

               result = vldalc.consultarClienteCobilling(rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " - [Error] :", ex.Message.ToString()));
                result = new clbeCliente(); result.msgError = ex.Message.ToString();
            }

            return result; 
        }

        public clbeCliente consultarGetCustomerxCustCode(clbeCliente rpt)
        {
            clbeCliente result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new clbeCliente();
                vldalc = new cldalcCliente();

                if (string.IsNullOrEmpty(rpt.flag))
                {
                    result.msgError = "Ingrese el criterio de busqueda";
                    goto goto_out;
                }
                else 
                {
                    if (rpt.flag != "1" && rpt.flag != "2")
                    {
                        result.msgError = "El criterio de busqueda no existe";
                        goto goto_out;
                    }
                }

                if (string.IsNullOrEmpty(rpt.codigo))
                {
                    result.msgError = "Ingrese el código del cliente";
                    goto goto_out;
                }

                result = vldalc.consultarGetCustomerxCustCode(rpt);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - RazónSocial Error: ", ex.Message.ToString())));
                result = new clbeCliente(); result.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

 //----------------------------------------------------------------------------------
        public List<clbeCliente> consultarDatosCliente(ref clbeCliente rpt)
        {

            List<clbeCliente> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeCliente>();
                vldalc = new cldalcCliente();

                result = vldalc.consultarDatosCliente(ref rpt);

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
                result = new List<clbeCliente>();
                vldalc = new cldalcCliente();

                result = vldalc.consultarNomxCliente(ref rpt);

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
                result = new List<clbeCliente>();
                vldalc = new cldalcCliente();

                result = vldalc.consultardocIdentidadxCliente(ref rpt);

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
