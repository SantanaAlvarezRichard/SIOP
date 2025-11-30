using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Common;

namespace Claro.SIOP.Datos
{
    public class cldalcGWP
    {
        private static string _BD_GWP = Funciones.extraerConfiguracion("BD_GWP");

        private static string _PKG_PORTA_COBRANZA = string.Empty;

        public static string BD_GWP
        {
            get { return _BD_GWP; }
        }

        public static string PKG_PORTA_COBRANZA
        {
            get
            {
                if (Funciones.extraerConfiguracion("EsquemaGWP") != "")
                    _PKG_PORTA_COBRANZA = Funciones.extraerConfiguracion("EsquemaGWP") + ".PKG_PORTABILIDAD_COBRANZA";
                else
                    _PKG_PORTA_COBRANZA = "PKG_PORTABILIDAD_COBRANZA";
                return _PKG_PORTA_COBRANZA;
            }
        }

    }
}
