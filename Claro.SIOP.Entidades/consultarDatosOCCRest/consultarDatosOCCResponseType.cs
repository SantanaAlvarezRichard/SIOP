using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    [Serializable]
    public class consultarDatosOCCResponseType
    {

        public consultarDatosOCCResponseType()
        {
        }
        private responseAudit _responseAudit;
        private responseData _responseData;
        
        public responseAudit responseAudit
        {
            set { _responseAudit = value; }
            get { return _responseAudit; }
        }

        public responseData responseData
        {
            set { _responseData = value; }
            get { return _responseData; }
        }
        
    }
}
