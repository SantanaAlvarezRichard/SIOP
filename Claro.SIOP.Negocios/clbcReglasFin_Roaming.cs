using System;
using System.Collections.Generic;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using System.Data;
using log4net;

namespace Claro.SIOP.Negocios
{

    public class clbcReglasFin_Roaming
    {
        #region "Variables"

        private cldalcReglasFin_Roaming vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcReglasFin_Roaming));

        #endregion

        #region "public"
                

        public clbeReglasFin_Roaming registrarReglasFin_Roaming(clbeReglasFin_Roaming rpt)
                {
                    clbeReglasFin_Roaming result = null;

                    if (rpt == null)
                        goto goto_out;
                    try
                    {
                        result = new clbeReglasFin_Roaming();
                        vldalc = new cldalcReglasFin_Roaming();
                        result = vldalc.registrarReglasFin_Roaming(rpt);

                    }
                    catch (Exception ex)
                    {
                        log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                        result = new clbeReglasFin_Roaming();
                    }

                goto_out:
                    return result;

                }
        
        
        public clbeReglasFin_Roaming actualizaReglasFin_Roaming(clbeReglasFin_Roaming rpt)
        {
            clbeReglasFin_Roaming result = null;

            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeReglasFin_Roaming();
                vldalc = new cldalcReglasFin_Roaming();
                result = vldalc.actualizaReglasFin_Roaming(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFin_Roaming();

            }

        goto_out:
            return result;

        }


        public void ActualizarReglasFin_Roaming(Int32 vIdRegla, string vServicios, string vTipo_Cli, Int32 vMonto_Min_Finan, Int32 vMax_Cuotas, Int32 vCuota_Min_Inicial, Int32 vCosto_Finan, string vRegla, string vUsuario, ref Int32 lIntCod, ref String lStrMsg)
        {
            cldalcReglasFin_Roaming lObjReglasFin_Roaming = new cldalcReglasFin_Roaming();

            lObjReglasFin_Roaming.ActualizarReglasFin_Roaming(vIdRegla, vServicios, vTipo_Cli, vMonto_Min_Finan, vMax_Cuotas, vCuota_Min_Inicial, vCosto_Finan, vRegla, vUsuario, ref lIntCod, ref lStrMsg);
        }


        public void EliminarReglasFin_Roaming(Int32 vIdReglasFin_Roaming, ref Int32 lIntCod, ref String lStrMsg)
        {
            cldalcReglasFin_Roaming lObjReglasFin_Roaming = new cldalcReglasFin_Roaming();
            lObjReglasFin_Roaming.EliminarReglasFin_Roaming(vIdReglasFin_Roaming, ref lIntCod, ref lStrMsg);
        }

        
        public List<clbeReglasFin_Roaming> consultarReglas(ref clbeReglasFin_Roaming rpt)
        {

            List<clbeReglasFin_Roaming> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeReglasFin_Roaming>();
                vldalc = new cldalcReglasFin_Roaming();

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
