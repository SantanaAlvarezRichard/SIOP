using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcLogProceso
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcLogProceso));
        private cldalcLogProceso vlda_objLogP;

        public List<clbeLogProceso> consultaLogProceso(clbeLogProceso objLogP, ref int cantRegistros, string pCadenaLog4Net)
        {

            List<clbeLogProceso> result = null;

            if (objLogP == null)
                return result;

            try
            {
                result = new List<clbeLogProceso>();
                vlda_objLogP = new cldalcLogProceso();

                //if (string.IsNullOrEmpty(objLogP.telefono))
                //    goto goto_out;

                result = vlda_objLogP.consultaLogProceso(objLogP, ref cantRegistros, pCadenaLog4Net);

                if (result == null)
                    result = new List<clbeLogProceso>();
            }
            catch (Exception ex)
            {
                log.Error(String.Concat("[", pCadenaLog4Net, "] Error: ", ex.Message.ToString()));
                result = null;
            }

            //goto_out:
            return result;

        }
    }
}
