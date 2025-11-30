using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeParametroDet
    {
        Int32 _COD_PARAMETRO;
        Int32 _COD_PARAMETRO_DET;
        string _DES_PARAMETRO_DET;
        Int32 _COD_PARAMETRO_EST;
        string _USUREG;
        string _FECREG;
        string _USUMOD;
        string _FECMOD;
        string _VALOR;
        string _COM_PARAMETRO_DET;
        
        public clbeParametroDet() 
        {
            _COD_PARAMETRO = 0;
            _COD_PARAMETRO_DET = 0;
            _DES_PARAMETRO_DET = "";
            _COD_PARAMETRO_EST = 0;
            _USUREG = "";
            _FECREG = "";
            _USUMOD = "";
            _FECMOD = "";
            _VALOR = "";
            _COM_PARAMETRO_DET = "";
        }

        public Int32 COD_PARAMETRO
        {
            get
            {
                if ((_COD_PARAMETRO != 0))
                {
                    return _COD_PARAMETRO;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if ((value != null))
                {
                    _COD_PARAMETRO = value;
                }
                else
                {
                    _COD_PARAMETRO = 0;
                }
            }
        }

        public Int32 COD_PARAMETRO_DET
        {
            get
            {
                if ((_COD_PARAMETRO_DET != 0))
                {
                    return _COD_PARAMETRO_DET;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if ((value != null))
                {
                    _COD_PARAMETRO_DET = value;
                }
                else
                {
                    _COD_PARAMETRO_DET = 0;
                }
            }
        }

        public string DES_PARAMETRO_DET
        {
            get
            {
                if ((_DES_PARAMETRO_DET != ""))
                {
                    return _DES_PARAMETRO_DET;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _DES_PARAMETRO_DET = value;
                }
                else
                {
                    _DES_PARAMETRO_DET = "";
                }
            }
        }

        public Int32 COD_PARAMETRO_EST
        {
            get
            {
                if ((_COD_PARAMETRO_EST != 0))
                {
                    return _COD_PARAMETRO_EST;
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if ((value != null))
                {
                    _COD_PARAMETRO_EST = value;
                }
                else
                {
                    _COD_PARAMETRO_EST = 0;
                }
            }
        }

        public string USUREG
        {
            get
            {
                if ((_USUREG != ""))
                {
                    return _USUREG;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _USUREG = value;
                }
                else
                {
                    _USUREG = "";
                }
            }
        }

        public string FECREG
        {
            get
            {
                if ((_FECREG != ""))
                {
                    return _FECREG;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _FECREG = value;
                }
                else
                {
                    _FECREG = "";
                }
            }
        }

        public string USUMOD
        {
            get
            {
                if ((_USUMOD != ""))
                {
                    return _USUMOD;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _USUMOD = value;
                }
                else
                {
                    _USUMOD = "";
                }
            }
        }

        public string FECMOD
        {
            get
            {
                if ((_FECMOD != ""))
                {
                    return _FECMOD;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _FECMOD = value;
                }
                else
                {
                    _FECMOD = "";
                }
            }
        }

        public string VALOR
        {
            get
            {
                if ((_VALOR != ""))
                {
                    return _VALOR;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _VALOR = value;
                }
                else
                {
                    _VALOR = "";
                }
            }
        }

        public string COM_PARAMETRO_DET
        {
            get
            {
                if ((_COM_PARAMETRO_DET != ""))
                {
                    return _COM_PARAMETRO_DET;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if ((value != null))
                {
                    _COM_PARAMETRO_DET = value;
                }
                else
                {
                    _COM_PARAMETRO_DET = "";
                }
            }
        }
    }
}
