using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeArchPlantilla
    {
        public string pCabArchivoID { get; set; }
        public string pIdEntidad { get; set; }
        public string pDescripEntidad { get; set; }
        public string pIdServicio { get; set; }
        public string pDescripServicio { get; set; }
        public string pNombreArchivo { get; set; }
        public string pRuta { get; set; }
        public string pRutaWindows { get; set; }
        public string pTipoArchivo { get; set; }
        public int pEstado { get; set; }
        public string pUsuario { get; set; }
        public string pFechaMod { get; set; }
        public string pUsuarioMod { get; set; }
        public string pFechaCre { get; set; }

        public string pFormatoFec { get; set; }
        public string pFormatoFecReg { get; set; }
        public string pFlagHora { get; set; }
        public string pFlagFechaCab { get; set; }
        public string pCtaCorr { get; set; }

        /*Nuevos*/
        public string pExtension { get; set; }
        public string pTipMon { get; set; }
        public string pFlgidt { get; set; }
        public string pFlgDet { get; set; }
        public string pLDet { get; set; }
        public string pFlgTipoEstructura { get; set; }
        public string pSeparadorDec { get; set; }
        public string pCantidadDec { get; set; }
        public string pCodSrvWstmx { get; set; }
        public string pCampoComparador { get; set; }

        public string pTipoPago { get; set; }

    }
}
