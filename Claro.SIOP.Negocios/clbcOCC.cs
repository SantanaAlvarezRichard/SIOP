using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcOCC
    {
        public cldalcOCC vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcOCC));

        public clbeOCC consultarCliente(clbeOCC rpt)
        {
            clbeOCC result = null;
            if (rpt == null)
                return result;
            try
            {
                result = new clbeOCC();
                vldalc = new cldalcOCC();
                result = vldalc.consultarCliente(rpt);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.CadenaLog4Net, "] - Cliente:" + rpt.Cuenta+ " Error: ", ex.Message.ToString())));
                result = null;
            }
            return result;
        }   

        public List<clbeOCC> consultarOCCxCuenta(clbeOCC rpt)
        {
            List<clbeOCC> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeOCC>();
                vldalc = new cldalcOCC();
                result = vldalc.consultarOccxCuenta(rpt);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.CadenaLog4Net, "] - Cliente:" + rpt.Cuenta + " Error: ", ex.Message.ToString())));
                result = null;
            }
            return result;
        }

        public void AnulaOccsMasivas(List<clbeOCC> lstOccs, ref string mensaje)
        {
            clbeOCC result = null;

            try
            {
                result = new clbeOCC();
                vldalc = new cldalcOCC();
                int correctos = 0;
                for (int i = 0; i < lstOccs.Count; i++)
                {
                    clbeOCC occ = new clbeOCC();
                    occ = lstOccs[i];
                    vldalc.AnularOCC(ref occ);
                    if (occ.Respuesta==1) //Registros OK, Respuesta devuelta por Base de datos
                    {
                        correctos = correctos + 1;
                    }
                    vldalc.InsertarOCCAnulada(occ);
                }
                mensaje = "Se han procesado " + correctos + " registros de manera existosa de " + lstOccs.Count + " posibles. ";

            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", lstOccs[0].CadenaLog4Net, "] - Cliente:" + lstOccs[0].Cuenta + " Error: ", ex.Message.ToString())));
                result = null;
            }
        }

        public List<clbeOCC> consultarOCCAnuladas(clbeOCC rpt)
        {
            List<clbeOCC> result = null;
            if (rpt == null)
                return result;

            try
            {
                result = new List<clbeOCC>();
                vldalc = new cldalcOCC();
                result = vldalc.listarOccAnuladasSIOP(rpt);
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.CadenaLog4Net, "] - Consulta OCC Anulada :" +rpt.Cuenta + ".OCC:" + rpt.Nro_occ +". Error: ", ex.Message.ToString())));
                result = null;
            }
            return result; 
        }
    }
}
