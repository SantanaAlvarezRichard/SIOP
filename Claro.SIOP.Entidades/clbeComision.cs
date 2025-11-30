using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeComision
    {
        public int pIdCom { get; set; }
        public string pIdEntidad { get; set; }
        public string pDescripEntidad { get; set; }
        public string pIdServicio { get; set; }
        public string pDescripServicio { get; set; }
        public string pIdMedioPago { get; set; }
        public string pDescripMedioPago { get; set; }
        public string pValorComision { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaMod { get; set; }
    }
}
