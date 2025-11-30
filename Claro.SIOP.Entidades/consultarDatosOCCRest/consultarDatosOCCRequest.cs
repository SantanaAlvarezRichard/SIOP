using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    public class consultarDatosOCCRequest
    {
        private consultarDatosOCCRequestType _consultarDatosOCCRequestType;

        public consultarDatosOCCRequestType consultarDatosOCCRequestType
        {
            set { _consultarDatosOCCRequestType = value; }
            get { return _consultarDatosOCCRequestType; }
        }
    }
}
