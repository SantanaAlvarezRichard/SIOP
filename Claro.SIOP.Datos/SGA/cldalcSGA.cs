using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Common;
    
namespace Claro.SIOP.Datos
{
    public class cldalcSGA
    {
        private static string _BD_SGA = Funciones.extraerConfiguracion("BD_SGA");
        private static string _PQ_PE_SOPORTE_BIL = string.Empty;


        public static string BD_SGA
        {
            get { return _BD_SGA; }
        }

        public static string PQ_PE_SOPORTE_BIL
        {
            get
            {

                if (Funciones.extraerConfiguracion("EsquemaSGABILL") != string.Empty)
                    _PQ_PE_SOPORTE_BIL = Funciones.extraerConfiguracion("EsquemaSGABILL") + ".PQ_PE_SOPORTE_BIL";
                else
                    _PQ_PE_SOPORTE_BIL = "PQ_PE_SOPORTE_BIL";
                return _PQ_PE_SOPORTE_BIL;
            }
        }

    }	
}
