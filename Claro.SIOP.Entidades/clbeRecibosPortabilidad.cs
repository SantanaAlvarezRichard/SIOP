using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeRecibosPortabilidad
    {        
        public string Recibo { get; set; }
        public string FechaEmision { get; set; }
        public string FechaVcto { get; set; }
        public Double MontoRecibo { get; set; }
        public Double MontoSaldoSoles { get; set; }
        public Double MontoReclamoSoles { get; set; }
        public string UsuarioReg { get; set; }

    }
}
