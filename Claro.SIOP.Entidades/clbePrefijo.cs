using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbePrefijo
    {
        public int pIdPrefijo { get; set; }
        public string pDescripcionPref { get; set; }
        public int pIdEntidades { get; set; }
        public string pDescripcionEntid { get; set; }
        public int pIdTipoPago { get; set; }
        public string pDescripcionTipPago { get; set; }
        public string pValor { get; set; }
        public int pEstado { get; set; }
        public string pFechaCrea { get; set; }
        public string pUsuarioCrea { get; set; }
        public string pFechaMod { get; set; }
        public string pUsuarioMod { get; set; }
    }
}
