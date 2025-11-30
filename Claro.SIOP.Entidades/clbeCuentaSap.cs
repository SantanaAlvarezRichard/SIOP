using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeCuentaSap
    {
        public string pCuentaSapID { get; set; }
        public int pCodTipoOrigen { get; set; }
        public string pTipoOrigen { get; set; }
        public int pCodOrigen { get; set; }
        public string pDescOrigen { get; set; }
        public string pCodMedioPago { get; set; }
        public string pMedioPago { get; set; }
        public string pNroCuenta { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaCre { get; set; }
        public string pUsuarioMod { get; set; }
        public string pFechaMod { get; set; }
    }
}
