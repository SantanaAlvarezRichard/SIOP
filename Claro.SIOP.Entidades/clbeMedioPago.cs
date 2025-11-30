using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeMedioPago
    {
        public string pMedioPagoID { get; set; }
        public string pCodMedPago { get; set; }
        public string pDescripcion { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pUsuarioMod { get; set; }
        public string pFechaCre { get; set; }
        public string pFechaMod { get; set; }
    }
}
