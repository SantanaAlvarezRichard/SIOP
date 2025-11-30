using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcCiclo
    {

        public cldalcCiclo vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcCiclo));

        public List<clbeCiclo> consultarCiclosCobiling(clbeCliente rpt)
        {

            List<clbeCiclo> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcCiclo();
                result = new List<clbeCiclo>();

                //if (String.IsNullOrEmpty(rpt.cadenaLog4Net))
                //    goto Salir;

                result = vldalc.consultarCiclosCobiling(rpt);

                if (result == null) result = new List<clbeCiclo>();
            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Ciclos Cobiling Error: ", ex.Message)));
                result = null;
            }

        //Salir:
            return result;
        }

        public List<clbeCiclo> consultarCiclosCobilingConTodos(clbeCliente rpt)
        {

            List<clbeCiclo> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcCiclo();
                result = new List<clbeCiclo>();

                result = vldalc.consultarCiclosCobiling(rpt);

                if (result == null)
                {
                    result = new List<clbeCiclo>();
                }
                else
                {
                    clbeCiclo PagoLDI = new clbeCiclo();
                    PagoLDI.descripcion = "Todos";
                    PagoLDI.ciclo = "00";
                    result.Insert(0, PagoLDI);
                }
            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net," - [Error] : ",ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeCiclo> consultarCiclosCobilingConNiguno(clbeCliente rpt)
        {

            List<clbeCiclo> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcCiclo();
                result = new List<clbeCiclo>();

                if (String.IsNullOrEmpty(rpt.cadenaLog4Net))
                    goto Salir;

                result = vldalc.consultarCiclosCobiling(rpt);

                if (result == null)
                {
                    result = new List<clbeCiclo>();
                }
                else
                {
                    clbeCiclo PagoLDI = new clbeCiclo();
                    PagoLDI.descripcion = "00";
                    PagoLDI.ciclo = "[Ninguno]";
                    result.Insert(0, PagoLDI);
                }

            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Ciclos Cobiling Error: ", ex.Message)));
                result = null;
            }

        Salir:
            return result;
        }

    
        public List<clbeCiclo> consultarCiclosBSCS(clbeCliente rpt)
        {

            List<clbeCiclo> result = null;
            if (rpt == null)
                return result;

            try
            {
                vldalc = new cldalcCiclo();
                result = new List<clbeCiclo>();

                result = vldalc.consultarCiclosBSCS(rpt);

                if (result == null)
                {
                    result = new List<clbeCiclo>();
                }
                else
                {
                    clbeCiclo entidad = new clbeCiclo();
                    entidad.ciclo = "00";
                    entidad.descripcion = "Todos";
                    result.Sort(ordenarCiclo);
                    result.Insert(0, entidad);
                }

            }
            catch (Exception ex)
            {
                log.Info(String.Format(String.Concat("[", rpt.cadenaLog4Net, "] - Ciclos BSCS Error: ", ex.Message.ToString())));
                result = null;
            }  
            return result;
        }

        public int ordenarCiclo(clbeCiclo x, clbeCiclo y)
        {
            return String.Compare(x.ciclo, y.ciclo);
        }

    }
}
