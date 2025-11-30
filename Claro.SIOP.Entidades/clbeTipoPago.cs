using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeTipoPago
    {
        public string pTipoPagoID { get; set; }
        public string pTipoPagoDescripcion { get; set; }
        public int pPlataformaID { get; set; }
        public string pPlataformaDesc { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaCre { get; set; }
        public string pUsuarioMod { get; set; }
        public string pFechaMod { get; set; }
    }
}
