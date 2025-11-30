using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    [Serializable]
    public class HeaderRequest
    {


        private string _idTransaccion;
        private string _msgid;
        private string _userId;
        private string _timestamp;



        public string idTransaccion
        {
            set { _idTransaccion = value; }
            get { return _idTransaccion; }
        }
        public string msgid
        {
            set { _msgid = value; }
            get { return _msgid; }
        }
        public string userId
        {
            set { _userId = value; }
            get { return _userId; }
        }
        public string timestamp
        {
            set { _timestamp = value; }
            get { return _timestamp; }
        }



        public HeaderRequest()
        {
            //
            // TODO: Add constructor logic here
            //
        }
    }
}
