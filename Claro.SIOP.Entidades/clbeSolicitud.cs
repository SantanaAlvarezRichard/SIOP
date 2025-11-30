using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeSolicitud : IEquatable<clbeSolicitud>
    {
        private string _Nro;
        private string _Numero_Solicitud;
        private string _Tipo_Operacion;
		private string _Tipo_Afiliacion;
        private string _Codigo_Cliente;
        private string _Nro_Telefonico;
        private string _Moneda;
        private string _Fecha_Solicitud;
        private string _Fecha_Expiracion;
        private string _Numero_Cuenta;
        private string _Entidad_Bancaria;
        private string _Tipo_Cuenta;
        private string _Monto_Maximo;
        private string _Observacion;
        private string _Estado;
        private string _Origen;
        private string _Usuario;
        private int _CodErr;

        public bool Equals(clbeSolicitud other)
        {
            if (this.Nro == other.Nro &&
                this.Numero_Solicitud == other.Numero_Solicitud &&
                this.Tipo_Operacion == other.Tipo_Operacion &&
                this.Tipo_Afiliacion == other.Tipo_Afiliacion &&
                this.Codigo_Cliente == other.Codigo_Cliente &&
                this.Nro_Telefonico == other.Nro_Telefonico &&
                this.Moneda == other.Moneda &&
                this.Fecha_Expiracion == other.Fecha_Expiracion &&
                this.Fecha_Solicitud == other.Fecha_Solicitud &&    
                this.Numero_Cuenta == other.Numero_Cuenta &&
                this.Entidad_Bancaria == other.Entidad_Bancaria &&
                this.Tipo_Cuenta == other.Tipo_Cuenta &&
                this.Monto_Maximo == other.Monto_Maximo &&
                this.Observacion == other.Observacion &&
                this.Estado == other.Estado &&
                this.Origen == other.Origen &&
                this.Usuario == other.Usuario &&
                this.CodErr == other.CodErr)
                return true;
            else
                return false;
        }

        public override bool Equals(Object obj)
        {
            if (obj == null) return base.Equals(obj);

            if (!(obj is clbeSolicitud))
                throw new InvalidCastException("The 'obj' argument is not a Person object.");
            else
                return Equals(obj as clbeSolicitud);
        }

        //public override int GetHashCode()
        //{
        //    return this.SSN.GetHashCode();
        //}

        public static bool operator ==(clbeSolicitud person1, clbeSolicitud person2)
        {
            return person1.Equals(person2);
        }

        public static bool operator !=(clbeSolicitud person1, clbeSolicitud person2)
        {
            return (!person1.Equals(person2));
        }

       

        public clbeSolicitud()
		{
            _Nro = string.Empty;
            _Numero_Solicitud = string.Empty;
            _Tipo_Operacion = string.Empty;
            _Tipo_Afiliacion = string.Empty;
            _Codigo_Cliente = string.Empty;
            _Nro_Telefonico = string.Empty;
            _Moneda = string.Empty;
            _Fecha_Solicitud = string.Empty;
            _Fecha_Expiracion = string.Empty;
            _Numero_Cuenta = string.Empty;
            _Entidad_Bancaria = string.Empty;
            _Tipo_Cuenta = string.Empty;
            _Monto_Maximo = string.Empty;
            _Observacion = string.Empty;
            _Estado = string.Empty;
            _Origen = string.Empty;
            _Usuario = string.Empty;
            _CodErr = 0;
		}

        public int CodErr

        {
            get { return _CodErr; }

            set { _CodErr = value; }
        }


        public string Nro
        {
            get
            {
                if ((_Nro != null))
                {
                    return _Nro;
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
                    _Nro = value;
                }
                else
                {
                    _Nro = string.Empty;
                }
            }
        }

        public string Usuario
        {
            get
            {
                if ((_Usuario != null))
                {
                    return _Usuario;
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
                    _Usuario = value;
                }
                else
                {
                    _Usuario = string.Empty;
                }
            }
        }


        public string Fecha_Expiracion
        {
            get
            {
                if ((_Fecha_Expiracion != null))
                {
                    return _Fecha_Expiracion;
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
                    _Fecha_Expiracion = value;
                }
                else
                {
                    _Fecha_Expiracion = string.Empty;
                }
            }
        }

        public string Numero_Solicitud
        {
            get
            {
                if ((_Numero_Solicitud != null))
                {
                    return _Numero_Solicitud;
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
                    _Numero_Solicitud = value;
                }
                else
                {
                    _Numero_Solicitud = string.Empty;
                }
            }
        }

        public string Tipo_Operacion
        {
            get
            {
                if ((_Tipo_Operacion != null))
                {
                    return _Tipo_Operacion;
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
                    _Tipo_Operacion = value;
                }
                else
                {
                    _Tipo_Operacion = string.Empty;
                }
            }
        }

        public string Tipo_Afiliacion
        {
            get
            {
                if ((_Tipo_Afiliacion != null))
                {
                    return _Tipo_Afiliacion;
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
                    _Tipo_Afiliacion = value;
                }
                else
                {
                    _Tipo_Afiliacion = string.Empty;
                }
            }
        }

        public string Codigo_Cliente
        {
            get
            {
                if ((_Codigo_Cliente != null))
                {
                    return _Codigo_Cliente;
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
                    _Codigo_Cliente = value;
                }
                else
                {
                    _Codigo_Cliente = string.Empty;
                }
            }
        }

        public string Nro_Telefonico
        {
            get
            {
                if ((_Nro_Telefonico != null))
                {
                    return _Nro_Telefonico;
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
                    _Nro_Telefonico = value;
                }
                else
                {
                    _Nro_Telefonico = string.Empty;
                }
            }
        }

        public string Moneda
        {
            get
            {
                if ((_Moneda != null))
                {
                    return _Moneda;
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
                    _Moneda = value;
                }
                else
                {
                    _Moneda = string.Empty;
                }
            }
        }

        public string Fecha_Solicitud
        {
            get
            {
                if ((_Fecha_Solicitud != null))
                {
                    return _Fecha_Solicitud;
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
                    _Fecha_Solicitud = value;
                }
                else
                {
                    _Fecha_Solicitud = string.Empty;
                }
            }
        }

        public string Numero_Cuenta
        {
            get
            {
                if ((_Numero_Cuenta != null))
                {
                    return _Numero_Cuenta;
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
                    _Numero_Cuenta = value;
                }
                else
                {
                    _Numero_Cuenta = string.Empty;
                }
            }
        }

        public string Entidad_Bancaria
        {
            get
            {
                if ((_Entidad_Bancaria != null))
                {
                    return _Entidad_Bancaria;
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
                    _Entidad_Bancaria = value;
                }
                else
                {
                    _Entidad_Bancaria = string.Empty;
                }
            }
        }

        public string Tipo_Cuenta
        {
            get
            {
                if ((_Tipo_Cuenta != null))
                {
                    return _Tipo_Cuenta;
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
                    _Tipo_Cuenta = value;
                }
                else
                {
                    _Tipo_Cuenta = string.Empty;
                }
            }
        }

        public string Monto_Maximo
        {
            get
            {
                if ((_Monto_Maximo != null))
                {
                    return _Monto_Maximo;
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
                    _Monto_Maximo = value;
                }
                else
                {
                    _Monto_Maximo = string.Empty;
                }
            }
        }

        public string Observacion
        {
            get
            {
                if ((_Observacion != null))
                {
                    return _Observacion;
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
                    _Observacion = value;
                }
                else
                {
                    _Observacion = string.Empty;
                }
            }
        }


        public string Estado
        {
            get
            {
                if ((_Estado != null))
                {
                    return _Estado;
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
                    _Estado = value;
                }
                else
                {
                    _Estado = string.Empty;
                }
            }
        }


        public string Origen
        {
            get
            {
                if ((_Origen != null))
                {
                    return _Origen;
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
                    _Origen = value;
                }
                else
                {
                    _Origen = string.Empty;
                }
            }
        }

        


        

             
    }
 }
