using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    #region "Variables"

    //private static readonly ILog log = LogManager.GetLogger(typeof(clbcEstadoCuenta));

    #endregion

    public class clbcFecha
    {
        public cldalcFecha vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcFecha));

        //nhuaringa recarga virtual

        public List<clbeFecha> ListadofechaArchivosxDia(ref clbeFecha rpt)
        {
            List<clbeFecha> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcFecha();
                result = new List<clbeFecha>();

                result = vldalc.ListadofechaArchivosxDia(ref rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.Respuesta = 1; rpt.MsgError = ex.Message.ToString();
            }

            return result;
        }


        public List<clbeFecha> ListarEntidadxFecha(clbeFecha rpt)
        {
            List<clbeFecha> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcFecha();
                result = new List<clbeFecha>();
                               
                result = vldalc.ListarEntidadxFecha(rpt);

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.Respuesta = 1; rpt.MsgError = ex.Message.ToString();
            }
        salir:
            return result;
        }

    }
}
