using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    [Serializable]
    public class listaOpcional
    {
        public listaOpcional()
        {
        }
        private string _clave;
        private string _valor;

        public string clave
        {
            set { _clave = value; }
            get { return _clave; }
        }

        public string valor
        {
            set { _valor = value; }
            get { return _valor; }
        }
    }
}
