using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using System.Data;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcParametro
    {
        public cldalcParametro vldalc;
		private cldalcParametros vlda_objParam;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcParametro));

        public List<clbeParametro> consultarParametros(ref clbeParametro rpt)
        {

            List<clbeParametro> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeParametro>();
                vldalc = new cldalcParametro();

                result = vldalc.consultarParametros(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public List<clbeParametro> consultarParametroEstado(ref clbeParametro rpt)
        {

            List<clbeParametro> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeParametro>();
                vldalc = new cldalcParametro();

                result = vldalc.consultarParametroEstado(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public List<clbeParamFinanciamiento> consultarParam(ref clbeParamFinanciamiento rpt)
        {
            List<clbeParamFinanciamiento> result = null;
            if (rpt == null)
                return result;
            try
            {
                result = new List<clbeParamFinanciamiento>();
                vldalc = new cldalcParametro();

                result = vldalc.consultarParam(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public clbeParamFinanciamiento registrarParamFinanciamiento(clbeParamFinanciamiento rpt)
        {
            clbeParamFinanciamiento result = null;

            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeParamFinanciamiento();
                vldalc = new cldalcParametro();
                result = vldalc.registrarParamFinanciamiento(rpt);

            }
            catch (Exception ex)
            {
                // log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeParamFinanciamiento();
                // result.respuesta = 1;
                // result.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }

		public List<clbeParametroDet> listaParametros(clbeParametro objParm, string pCadenaLog4Net)
        {

            List<clbeParametroDet> result = null;

            if (objParm == null)
                return result;

            try
            {
                result = new List<clbeParametroDet>();
                vlda_objParam = new cldalcParametros();

                result = vlda_objParam.listaParametros(objParm, pCadenaLog4Net);

                if (result == null)
                    result = new List<clbeParametroDet>();
            }
            catch (Exception ex)
            {
                log.Error(String.Concat("[", pCadenaLog4Net, "] Error: ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
		
		public clbeParamFinanciamiento actualizaParamFinanciamiento(clbeParamFinanciamiento rpt)
        {
            clbeParamFinanciamiento result = null;

            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeParamFinanciamiento();
                vldalc = new cldalcParametro();
                result = vldalc.actualizaParamFinanciamiento(rpt);

            }
            catch (Exception ex)
            {
                // log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeParamFinanciamiento();
                // result.respuesta = 1;
                // result.msgError = ex.Message.ToString();
            }

        goto_out:
            return result;

        }


        //SISREC
        public List<clbeParametro> consultaPaginaModulo(string p_clave_pagina)
        {

            List<clbeParametro> result = null;
            if (p_clave_pagina == null)
                return result;

            try
            {
                result = new List<clbeParametro>();
                vldalc = new cldalcParametro();

                result = vldalc.consultaPaginaModulo(p_clave_pagina);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(ex.Message.ToString()));
            }

            return result;

        }

		public void EliminarParametro(Int32 vCodParametro, ref Int32 lIntCod, ref String lStrMsg)
        {
            cldalcParametro lObjParametro = new cldalcParametro();
            lObjParametro.EliminarParamFinanciamiento(vCodParametro, ref lIntCod, ref lStrMsg);
        }

        //INICIATIVA 556
        public List<clbeParametroDet> listaParametrosOCC(clbeParametro objParm, string pCadenaLog4Net)
        {

            List<clbeParametroDet> result = null;

            if (objParm == null)
                return result;

            try
            {
                result = new List<clbeParametroDet>();
                vlda_objParam = new cldalcParametros();

                result = vlda_objParam.listaParametrosOCC(objParm, pCadenaLog4Net);

                if (result == null)
                    result = new List<clbeParametroDet>();
            }
            catch (Exception ex)
            {
                log.Error(String.Concat("[", pCadenaLog4Net, "] Error: ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
        
    }
}
