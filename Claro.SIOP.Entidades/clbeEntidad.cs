using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeEntidad
    {
        public int pEntidadID { get; set; }
        public string pEntidadDescripcion { get; set; }
        public int pEstado { get; set; }




        private int _entidadID;
        private string _descripcion;
        private int _estado;
        private string _codigoOAC;//AGAYOSO 18/04/2013

        public clbeEntidad()
		{
            _entidadID = 0;
            _descripcion = string.Empty;
            _estado = 0;
            _codigoOAC = string.Empty;//AGAYOSO 18/04/2013
		}

        

        public int entidadID
        {
            get
            {
                if ((_entidadID != 0))
                {
                    return _entidadID;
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
                    _entidadID = value;
                }
                else
                {
                    _entidadID = 0;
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

        public int estado
        {
            get
            {
                if ((_estado != null))
                {
                    return _estado;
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
                    _estado = value;
                }
                else
                {
                    _estado = 0;
                }
            }
        }

        public string codigoOAC
        {
            get
            {
                if ((_codigoOAC != null))
                {
                    return _codigoOAC;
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
                    _codigoOAC = value;
                }
                else
                {
                    _codigoOAC = string.Empty;
                }
            }
        }
    }
 }
