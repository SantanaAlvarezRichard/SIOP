using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    [Serializable]
    public class consultarDatosOCCRequestType
    {
        private string _cuenta;
        private string _periodo;
        private List<listaOpcional> _listaopcional;

        public string cuenta
        {
            set { _cuenta = value; }
            get { return _cuenta; }
        }

        public string periodo
        {
            set { _periodo = value; }
            get { return _periodo; }
        }

        public List<listaOpcional> listaopcional
        {
            set { _listaopcional = value; }
            get { return _listaopcional; }
        }
    }
}
