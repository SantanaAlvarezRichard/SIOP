using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    [Serializable]
    public class responseData
    {
        public responseData()
        {
        }
        private List<datosOCC> _datosOCC;
        private List<listaOpcional> _listaOpcional;

        public List<datosOCC> datosOCC
        {
            set { _datosOCC = value; }
            get { return _datosOCC; }
        }
        public List<listaOpcional> listaOpcional
        {
            set { _listaOpcional = value; }
            get { return _listaOpcional; }
        }

    }
}
