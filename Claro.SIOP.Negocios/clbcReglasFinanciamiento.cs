using System;
using System.Collections.Generic;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using System.Data;
using log4net;

namespace Claro.SIOP.Negocios
{

    public class clbcReglasFinanciamiento
    {
        #region "Variables"

        private cldalcReglasFinanciamiento vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcReglasFinanciamiento));

        #endregion

        #region "public"
                

        public clbeReglasFinanciamiento registrarReglasFinanciamiento(clbeReglasFinanciamiento rpt)
                {
                    clbeReglasFinanciamiento result = null;

                    if (rpt == null)
                        goto goto_out;
                    try
                    {
                        result = new clbeReglasFinanciamiento();
                        vldalc = new cldalcReglasFinanciamiento();
                        result = vldalc.registrarReglasFinanciamiento(rpt);

                    }
                    catch (Exception ex)
                    {
                        log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                        result = new clbeReglasFinanciamiento();
                    }

                goto_out:
                    return result;

                }


        public clbeReglasFinanciamiento actualizaReglasFinanciamiento(clbeReglasFinanciamiento rpt)
        {
            clbeReglasFinanciamiento result = null;

            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeReglasFinanciamiento();
                vldalc = new cldalcReglasFinanciamiento();
                result = vldalc.actualizaReglasFinanciamiento(rpt);

            }
            catch (Exception ex)
            {
                 log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFinanciamiento();
            }

        goto_out:
            return result;

        }


        public void ActualizarReglasFinanciamiento(Int32 vIdRegla, string vServicios, string vTipo_Cli, Int32 vMonto_Min_Finan, Int32 vMax_Cuotas, Int32 vCuota_Min_Inicial, Int32 vCosto_Finan, string vRegla, string vUsuario, ref Int32 lIntCod, ref String lStrMsg)
        {
            cldalcReglasFinanciamiento lObjReglasFinanciamiento = new cldalcReglasFinanciamiento();
            lObjReglasFinanciamiento.ActualizarReglasFinanciamiento(vIdRegla, vServicios, vTipo_Cli, vMonto_Min_Finan, vMax_Cuotas, vCuota_Min_Inicial, vCosto_Finan, vRegla, vUsuario, ref lIntCod, ref lStrMsg);
        }

        
        public void EliminarReglasFinanciamiento(Int32 vIdReglasFinanciamiento, ref Int32 lIntCod, ref String lStrMsg)
        {
            cldalcReglasFinanciamiento lObjReglasFinanciamiento = new cldalcReglasFinanciamiento();
            lObjReglasFinanciamiento.EliminarReglasFinanciamiento(vIdReglasFinanciamiento, ref lIntCod, ref lStrMsg);
        }


        public List<clbeReglasFinanciamiento> consultarReglas(ref clbeReglasFinanciamiento rpt)
        {

            List<clbeReglasFinanciamiento> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeReglasFinanciamiento>();
                vldalc = new cldalcReglasFinanciamiento();

                result = vldalc.consultarReglas(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }
       
                
        #endregion
    }
}
