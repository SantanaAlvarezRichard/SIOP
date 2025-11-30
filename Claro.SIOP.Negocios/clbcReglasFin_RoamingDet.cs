using System;
using System.Collections.Generic;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using System.Data;
using log4net;

namespace Claro.SIOP.Negocios
{

    public class clbcReglasFin_RoamingDet
    {
        #region "Variables"

        private cldalcReglasFin_RoamingDet vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcReglasFin_RoamingDet));

        #endregion

        #region "public"


        public void registrarReglasFin_RoamingDet2(Int32 vMes_Ini, Int32 vMes_Fin, Int32 vPeso, string vUsuario, Int32 vIdReglasFin_Roaming, Int32 vIdReglasFin_Roamingdet, Int32 vOpcion, ref Int32 lIntCod, ref String lStrMsg, ref Int32 lIntRes)
        {
            cldalcReglasFin_RoamingDet lObjProveedor = new cldalcReglasFin_RoamingDet();
            lObjProveedor.registrarReglasFin_RoamingDet2(vMes_Ini, vMes_Fin, vPeso, vUsuario, vIdReglasFin_Roaming, vIdReglasFin_Roamingdet, vOpcion, ref lIntCod, ref lStrMsg, ref lIntRes);
        }


        public clbeReglasFin_RoamingDet actualizaReglasFin_RoamingDet(clbeReglasFin_RoamingDet rpt)
        {
            clbeReglasFin_RoamingDet result = null;

            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeReglasFin_RoamingDet();
                vldalc = new cldalcReglasFin_RoamingDet();
                result = vldalc.actualizaReglasFin_RoamingDet(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFin_RoamingDet();
            }

        goto_out:
            return result;

        }
        

        public void EliminarReglasFin_RoamingDet(Int32 vIdReglasFin_RoamingDet, ref Int32 lIntCod, ref String lStrMsg)
        {
            cldalcReglasFin_RoamingDet lObjReglasFin_RoamingDet = new cldalcReglasFin_RoamingDet();
            lObjReglasFin_RoamingDet.EliminarReglasFin_RoamingDet(vIdReglasFin_RoamingDet, ref lIntCod, ref lStrMsg);
        }


        public List<clbeReglasFin_RoamingDet> consultarReglas(ref clbeReglasFin_RoamingDet rpt)
        {

            List<clbeReglasFin_RoamingDet> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeReglasFin_RoamingDet>();
                vldalc = new cldalcReglasFin_RoamingDet();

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
