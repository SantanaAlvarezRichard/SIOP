using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeArchEstructura
    {
        public string pCabArchivoID { get; set; }
        public string pIdEntidad { get; set; }        
        public string pIdServicio { get; set; }        
        public string pArchEstructuraID { get; set; }
        public string pNombreCampo { get; set; }
        public int pPosicionIni { get; set; }
        public int pPosicionFin { get; set; }
        public int pLongitud { get; set; }
        public int pNumeroColumna { get; set; }
        public string pCodCampoEntidad { get; set; }
        public string pCampoEntidad { get; set; }
        public string pTipoDato { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaCre { get; set; }
        public string pUsuarioMod { get; set; }
        public string pFechaMod { get; set; }
        public string pStrPosicionIni { get; set; }
        public string pStrPosicionFin { get; set; }
        public string pStrNumeroColumna { get; set; }
        public string pStrLongitud { get; set; }
    }
}
