using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeCiclo
    {
        private string _ciclo;
        private string _cicloID;
        private string _descripcion;
        private string _diaFac;
        private string _validoDesde;
        
        public clbeCiclo()
		{
            _ciclo = string.Empty;
            _cicloID = string.Empty;
            _descripcion = string.Empty;
            _diaFac = string.Empty;
            _validoDesde = string.Empty;
		}

        public string ciclo
        {
            get
            {
                if ((_ciclo != null))
                {
                    return _ciclo;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if ((value != null))
                {
                    _ciclo = value;
                }
                else
                {
                    _ciclo = string.Empty;
                }
            }
        }

        public string cicloID
        {
            get
            {
                if ((_cicloID != null))
                {
                    return _cicloID;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if ((value != null))
                {
                    _cicloID = value;
                }
                else
                {
                    _cicloID = string.Empty;
                }
            }
        }

        public string descripcion
        {
            get
            {
                if ((_descripcion != null))
                {
                    return _descripcion;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if ((value != null))
                {
                    _descripcion = value;
                }
                else
                {
                    _descripcion = string.Empty;
                }
            }
        }

        public string diaFac
        {
            get
            {
                if ((_diaFac != null))
                {
                    return _diaFac;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if ((value != null))
                {
                    _diaFac = value;
                }
                else
                {
                    _diaFac = string.Empty;
                }
            }
        }

        public string validoDesde
        {
            get
            {
                if ((_validoDesde != null))
                {
                    return _validoDesde;
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if ((value != null))
                {
                    _validoDesde = value;
                }
                else
                {
                    _validoDesde = string.Empty;
                }
            }
        }

        
    }
 }
