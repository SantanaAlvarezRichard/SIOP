using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    public class MessageResponseConsultarOCC
    {

        public MessageResponseConsultarOCC()
        {
        }
        private consultarDatosOCCResponseType _consultarDatosOCCResponseType;
        public consultarDatosOCCResponseType consultarDatosOCCResponseType
        {
            set { _consultarDatosOCCResponseType = value; }
            get { return _consultarDatosOCCResponseType; }
        }
    }
}
