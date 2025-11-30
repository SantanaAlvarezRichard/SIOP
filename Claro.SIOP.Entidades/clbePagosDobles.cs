using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbePagosDobles
    {
        public string Cuenta { get; set; }
        public string FechaUltimoPago { get; set; }
        public string ImporteSoles { get; set; }
        public string ImporteDolares { get; set; }
        public string CodAplicacion { get; set; }
        public string UsuarioAplicacion { get; set; } 
    }
}
