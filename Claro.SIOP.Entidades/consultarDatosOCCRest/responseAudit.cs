using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    [Serializable]
    public class responseAudit
    {
        public responseAudit()
        {
        }
        private string _idTransaccion;
        private string _codigoRespuesta;
        private string _mensajeRespuesta;

        public string idTransaccion
        {
            set { _idTransaccion = value; }
            get { return _idTransaccion; }
        }
        public string codigoRespuesta
        {
            set { _codigoRespuesta = value; }
            get { return _codigoRespuesta; }
        }
        public string mensajeRespuesta
        {
            set { _mensajeRespuesta = value; }
            get { return _mensajeRespuesta; }
        }


    }
}
