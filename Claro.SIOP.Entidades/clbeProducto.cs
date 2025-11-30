using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeProducto
    {
        public string pProductoID { get; set; }
        public string pProductoDescripcion { get; set; }
        public string pServicioID { get; set; }
        public string pServicioID_old { get; set; }
        public string pServicioDescripcion { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaMod { get; set; }
    }
}
