using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcEliminaOCC
    {
        public cldalcOCC vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcOCC));
        public void AnulaOccsMasivas(List<clbeOCC> lstOccs, string CustNum,ref string mensaje)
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
                    //vldalc.AnularOCC(ref occ);
                    new cldalEliminaOCC().AnulaOccsMasivas(ref occ,CustNum);
                    if (occ.Respuesta == 1) //Registros OK, Respuesta devuelta por Base de datos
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
    }
}
