using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeRelacionEntidadRec
    {
        public string pRelacionEntidadRecID { get; set; }
        public string pIdEntidad { get; set; }
        public string pDescripEntidad { get; set; }
        public string pIdServicio { get; set; }
        public string pDescripServicio { get; set; }
        public string pFechaCorte { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaMod { get; set; }
        public int pOpcion { get; set; }
        public int pNivelID { get; set; }
        public string pNivel { get; set; }
        public int pCampoID { get; set; }
        public string pCampo { get; set; }
        public int pAgrupador { get; set; }
        public string pFechaCre { get; set; }
        public string pUsuarioMod { get; set; }
    }
}
