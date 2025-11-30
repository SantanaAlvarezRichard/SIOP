using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcAjusteMasivo
    {
        private cldalcAjusteMasivo vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcAjusteMasivo));

        public clbeAjusteMasivo ingresarAjusteMasivoxCuota(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();
            vldalc = new cldalcAjusteMasivo();

            try
            {

                if (string.IsNullOrEmpty(rpt.Cadena))
                {
                    result.respuesta = -1;
                    result.MsgError = "Ingrese el Trace";
                    goto goto_out;
                }

                result = vldalc.ingresarAjusteMasivoxCuota(rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.MsgError = ex.Message.ToString();
            }

        goto_out:
            return result;
        }

        public clbeAjusteMasivo ingresarAjusteMasivoxNotaCredito(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();
            vldalc = new cldalcAjusteMasivo();

            try
            {

                if (string.IsNullOrEmpty(rpt.Cadena))
                {
                    result.respuesta = -1;
                    result.MsgError = "Ingrese el Trace";
                    goto goto_out;
                }

                result = vldalc.ingresarAjusteMasivoxNotaCredito(rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.MsgError = ex.Message.ToString();
            }

        goto_out:
            return result;
        }

        public clbeAjusteMasivo ingresarAjusteMasivoxAnulacionCuota(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();
            vldalc = new cldalcAjusteMasivo();

            try
            {

                if (string.IsNullOrEmpty(rpt.Cadena))
                {
                    result.respuesta = -1;
                    result.MsgError = "Ingrese el Trace";
                    goto goto_out;
                }

                if (string.IsNullOrEmpty(rpt.Usuario))
                {
                    result.respuesta = -2;
                    result.MsgError = "Ingrese el Usuario";
                    goto goto_out;
                }


                result = vldalc.ingresarAjusteMasivoxAnulacionCuota(rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.MsgError = ex.Message.ToString();
            }

        goto_out:
            return result;
        }

         public clbeAjusteMasivo delete_rechazos(clbeAjusteMasivo rpt)
        {
            clbeAjusteMasivo result = null;
            if (rpt == null)
                return result;

            result = new clbeAjusteMasivo();
            vldalc = new cldalcAjusteMasivo();

            try
            {

                if (string.IsNullOrEmpty(rpt.Cadena))
                    goto goto_out;


                result = vldalc.delete_rechazos(rpt);

                if (result == null)
                    result = new clbeAjusteMasivo();
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.MsgError = ex.Message.ToString();
            }

        goto_out:
            return result;
        }

         public clbeAjusteMasivo get_codcli(clbeAjusteMasivo rpt)
         {
             clbeAjusteMasivo result = null;
             if (rpt == null)
                 return result;

             result = new clbeAjusteMasivo();
             vldalc = new cldalcAjusteMasivo();

             try
             {

                 if (string.IsNullOrEmpty(rpt.sCuenta))
                     goto goto_out;


                 result = vldalc.get_codcli(rpt);

                 if (result == null)
                     result = new clbeAjusteMasivo();
             }
             catch (Exception ex)
             {
                 log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                 result.respuesta = 1;
                 result.MsgError = ex.Message.ToString();
             }

         goto_out:
             return result;
         }

         public clbeAjusteMasivo get_numdoc(clbeAjusteMasivo rpt)
         {
             clbeAjusteMasivo result = null;
             if (rpt == null)
                 return result;

             result = new clbeAjusteMasivo();
             vldalc = new cldalcAjusteMasivo();

             try
             {

                 if (string.IsNullOrEmpty(Convert.ToString(rpt.CodCli)))
                     goto goto_out;


                 result = vldalc.get_numdoc(rpt);

                 if (result == null)
                     result = new clbeAjusteMasivo();
             }
             catch (Exception ex)
             {
                 log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                 result.respuesta = 1;
                 result.MsgError = ex.Message.ToString();
             }

         goto_out:
             return result;
         }

         public clbeAjusteMasivo insert_ajuste(clbeAjusteMasivo rpt)
         {
             clbeAjusteMasivo result = null;
             if (rpt == null)
                 return result;

             result = new clbeAjusteMasivo();
             vldalc = new cldalcAjusteMasivo();

             try
             {

                 if (string.IsNullOrEmpty(Convert.ToString(rpt.CodCli)))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.FecRegis))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.NroRef))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.FecRefer))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.Comentar))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.CtaCtble))
                     goto goto_out;

                 if (string.IsNullOrEmpty(Convert.ToString(rpt.CodDoc)))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.Cantidad))
                     goto goto_out;

                 result = vldalc.insert_ajuste(rpt);

                 if (result == null)
                     result = new clbeAjusteMasivo();
             }
             catch (Exception ex)
             {
                 log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                 result.respuesta = 1;
                 result.MsgError = ex.Message.ToString();
             }

         goto_out:
             return result;
         }

         public clbeAjusteMasivo insert_ajuste_msg(clbeAjusteMasivo rpt)
         {
             clbeAjusteMasivo result = null;
             if (rpt == null)
                 return result;

             result = new clbeAjusteMasivo();
             vldalc = new cldalcAjusteMasivo();

             try
             {

                 if (string.IsNullOrEmpty(Convert.ToString(rpt.CodCli)))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.FecRegis))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.NroRef))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.FecRefer))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.Comentar))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.CtaCtble))
                     goto goto_out;

                 if (string.IsNullOrEmpty(Convert.ToString(rpt.CodDoc)))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.Cantidad))
                     goto goto_out;

                 result = vldalc.insert_ajuste_msg(rpt);

                 if (result == null)
                     result = new clbeAjusteMasivo();
             }
             catch (Exception ex)
             {
                 log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                 result.respuesta = 1;
                 result.MsgError = ex.Message.ToString();
             }

         goto_out:
             return result;
         }

         public clbeAjusteMasivo insert_ajuste_msg_fin(clbeAjusteMasivo rpt)
         {
             clbeAjusteMasivo result = null;
             if (rpt == null)
                 return result;

             result = new clbeAjusteMasivo();
             vldalc = new cldalcAjusteMasivo();

             try
             {

                 if (string.IsNullOrEmpty(Convert.ToString(rpt.CodCli)))
                     goto goto_out;


                 if (string.IsNullOrEmpty(rpt.NroRef))
                     goto goto_out;
                 

                 if (string.IsNullOrEmpty(rpt.Comentar))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.CtaCtble))
                     goto goto_out;

                 if (string.IsNullOrEmpty(Convert.ToString(rpt.CodDoc)))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.Cantidad))
                     goto goto_out;

                 result = vldalc.insert_ajuste_msg_fin(rpt);

                 if (result == null)
                     result = new clbeAjusteMasivo();
             }
             catch (Exception ex)
             {
                 log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                 result.respuesta = 1;
                 result.MsgError = ex.Message.ToString();
             }

         goto_out:
             return result;
         }

         public clbeAjusteMasivo insert_rechazos(clbeAjusteMasivo rpt)
         {
             clbeAjusteMasivo result = null;
             if (rpt == null)
                 return result;

             result = new clbeAjusteMasivo();
             vldalc = new cldalcAjusteMasivo();

             try
             {
                 if (string.IsNullOrEmpty(rpt.CodProd))
                     goto goto_out;

                 if (string.IsNullOrEmpty(rpt.msgRechazo))
                     goto goto_out;
                 
                 result = vldalc.insert_rechazos(rpt);

                 if (result == null)
                     result = new clbeAjusteMasivo();
             }
             catch (Exception ex)
             {
                 log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                 result.respuesta = 1;
                 result.MsgError = ex.Message.ToString();
             }

         goto_out:
             return result;
         }
    }
}
