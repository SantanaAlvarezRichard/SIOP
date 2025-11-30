using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeConsultaDatosClienteRequest
    {
        public clbeConsultaDatosClienteRequest()
        {
        }
        private string _adrType;
        private long _csId;
        private string _csIdPub;
        private string _key;
        private string _value;

        public string adrType
        {
            set { _adrType = value; }
            get { return _adrType; }
        }
        public long csId
        {
            set { _csId = value; }
            get { return _csId; }
        }
        public string csIdPub
        {
            set { _csIdPub = value; }
            get { return _csIdPub; }
        }

        public string key
        {
            set { _key = value; }
            get { return _key; }
        }

        public string value
        {
            set { _value = value; }
            get { return _value; }
        }
    }
}
