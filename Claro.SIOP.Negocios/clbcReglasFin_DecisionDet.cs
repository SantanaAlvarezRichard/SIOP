using System;
using System.Collections.Generic;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using System.Data;
using log4net;

namespace Claro.SIOP.Negocios
{

    public class clbcReglasFin_DecisionDet
    {
        #region "Variables"

        private cldalcReglasFin_DecisionDet vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcReglasFin_DecisionDet));

        #endregion

        #region "public"

        public void registrarReglasFin_DecisionDet2(Int32 vPos_Ini, Int32 vPos_Fin, Int32 vDescuento, Int32 vMax_Cuotas, Int32 vMonto_Min_Inicial, string vUsuario, Int32 vIdReglasFin_Decisiondet, Int32 vOpcion, ref Int32 lIntCod, ref String lStrMsg, ref Int32 lIntRes)
        {
            cldalcReglasFin_DecisionDet lObjReglasFin_DecisionDet = new cldalcReglasFin_DecisionDet();
            lObjReglasFin_DecisionDet.registrarReglasFin_DecisionDet2(vPos_Ini, vPos_Fin, vDescuento, vMax_Cuotas, vMonto_Min_Inicial, vUsuario, vIdReglasFin_Decisiondet, vOpcion, ref lIntCod, ref lStrMsg, ref lIntRes);
        }
        
        
        public clbeReglasFin_DecisionDet actualizaReglasFin_DecisionDet(clbeReglasFin_DecisionDet rpt)
        {
            clbeReglasFin_DecisionDet result = null;

            if (rpt == null)
                goto goto_out;
            try
            {
                result = new clbeReglasFin_DecisionDet();
                vldalc = new cldalcReglasFin_DecisionDet();
                result = vldalc.actualizaReglasFin_DecisionDet(rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = new clbeReglasFin_DecisionDet();
            }

        goto_out:
            return result;

        }
        
        
        public List<clbeReglasFin_DecisionDet> consultarReglasDec()
        {

            List<clbeReglasFin_DecisionDet> result = null;

            try
            {
                result = new List<clbeReglasFin_DecisionDet>();
                vldalc = new cldalcReglasFin_DecisionDet();

                result = vldalc.consultarReglasDec();

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(ex.Message.ToString()));
            }

            return result;

        }
        
                
        #endregion
    }
}
