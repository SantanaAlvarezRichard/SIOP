using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcMontoAjuste
    {
        public cldalcMontoAjuste vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcMontoAjuste));

        public List<clbeMontoAjuste> consultarMontoAjuste(ref clbeMontoAjuste rpt)
        {

            List<clbeMontoAjuste> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeMontoAjuste>();
                vldalc = new cldalcMontoAjuste();

                result = vldalc.consultarMontoAjuste(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public List<clbeMontoAjuste> BusquedaMontoAjuste(ref clbeMontoAjuste rpt)
        {

            List<clbeMontoAjuste> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeMontoAjuste>();
                vldalc = new cldalcMontoAjuste();

                result = vldalc.BusquedaMontoAjuste(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.respuesta = 1;
                rpt.msgError = ex.Message.ToString();
            }

            return result;

        }

        public clbeMontoAjuste RegistraMontoAjuste(ref clbeMontoAjuste rpt)
        {

            clbeMontoAjuste result = null;
            if (rpt == null)
                return result;
            try
            {
                result = new clbeMontoAjuste();
                vldalc = new cldalcMontoAjuste();
                result = vldalc.RegistraMontoAjuste(rpt);
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }

        public clbeMontoAjuste ModificaMontoAjuste(ref clbeMontoAjuste rpt)
        {

            clbeMontoAjuste result = null;
            if (rpt == null)
                return result;
            try
            {
                result = new clbeMontoAjuste();
                vldalc = new cldalcMontoAjuste();
                result = vldalc.ModificaMontoAjuste(rpt);
            }
            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result.respuesta = 1;
                result.msgError = ex.Message.ToString();
            }
            return result;
        }

    }
}
