using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Common;

namespace Claro.SIOP.Datos
{
    public class cldalcCOBIL
    {
        private static string _BD_COBIL = Funciones.extraerConfiguracion("BD_COBIL");
        private static string _BM_INTERFACE_PKG = string.Empty;

        public static string BD_BDCOBIL
        {
            get { return _BD_COBIL; }
        }

        public static string BM_INTERFACE_PKG
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaCOBIL") != "")
                    _BM_INTERFACE_PKG = Funciones.extraerConfiguracion("EsquemaCOBIL") + ".BM_INTERFACE_PKG";
                else
                    _BM_INTERFACE_PKG = "BM_INTERFACE_PKG";
                return _BM_INTERFACE_PKG;
            }
        }

    }
}
