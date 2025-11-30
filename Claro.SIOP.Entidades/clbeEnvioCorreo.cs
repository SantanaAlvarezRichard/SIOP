using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeEnvioCorreo
    {
        public string strRemitente { get; set; }
        public string strDestinatario { get; set; }
        public string strAsunto { get; set; }
        public string strMensaje { get; set; }
        public string strHtmlFlag { get; set; }
        public List<clbeArchivoAdjunto> lstArchivoAdjunto { get; set; }
    }

    public class clbeArchivoAdjunto
    {
        public string strNombre { get; set; }
        public string strCabecera { get; set; }
        public byte[] byteArchivo { get; set; }
    }
}
