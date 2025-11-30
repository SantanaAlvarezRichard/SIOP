using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeObjetoGenerico : IEquatable<clbeObjetoGenerico>
    {
        private string _Codigo1;
        private string _Descripcion1;
        private string _Codigo2;
        private string _Descripcion2;
        private string _Codigo3;
        private string _Descripcion3;
        private string _Codigo4;
        private string _Descripcion4;
        private string _Codigo5;
        private string _Descripcion5;

        public clbeObjetoGenerico(string m_codigo1, string m_descripcion1) {
            this._Codigo1 = m_codigo1;
            this._Descripcion1 = m_descripcion1;
        }

        public bool Equals(clbeObjetoGenerico other)
        {
            if (this.Codigo1 == other.Codigo1 &&
                this.Codigo2 == other.Codigo2 &&
                this.Codigo3 == other.Codigo3 &&
                this.Codigo4 == other.Codigo4 &&
                this.Codigo5 == other.Codigo5 &&
                this.Descripcion1 == other.Descripcion1 &&
                this.Descripcion2 == other.Descripcion2 &&
                this.Descripcion3 == other.Descripcion3 &&
                this.Descripcion4 == other.Descripcion4 &&
                this.Descripcion5 == other.Descripcion5
                )
                return true;
            else
                return false;
        }

        public override bool Equals(Object obj)
        {
            if (obj == null) return base.Equals(obj);

            if (!(obj is clbeObjetoGenerico))
                throw new InvalidCastException("The 'obj' argument is not a Person object.");
            else
                return Equals(obj as clbeObjetoGenerico);
        }

        public override int GetHashCode()
        {
            return this.Codigo1.GetHashCode();
        }

        public static bool operator ==(clbeObjetoGenerico person1, clbeObjetoGenerico person2)
        {
            return person1.Equals(person2);
        }

        public static bool operator !=(clbeObjetoGenerico person1, clbeObjetoGenerico person2)
        {
            return (!person1.Equals(person2));
        }



        public clbeObjetoGenerico()
		{
            _Codigo1 = string.Empty; 
            _Descripcion1 = string.Empty;
            _Codigo2 = string.Empty;
            _Descripcion2 = string.Empty;
            _Codigo3 = string.Empty;
            _Descripcion3 = string.Empty;
            _Codigo4 = string.Empty;
            _Codigo5 = string.Empty;
            _Descripcion5 = string.Empty;
            
		}

        public string Codigo1
        {
            get
            {
                if ((_Codigo1 != null))
                {
                    return _Codigo1;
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
                    _Codigo1 = value;
                }
                else
                {
                    _Codigo1 = string.Empty;
                }
            }
        }

        public string Codigo2
        {
            get
            {
                if ((_Codigo2  != null))
                {
                    return _Codigo2;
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
                    _Codigo2 = value;
                }
                else
                {
                    _Codigo2 = string.Empty;
                }
            }
        }

        public string Codigo3
        {
            get
            {
                if ((_Codigo3 != null))
                {
                    return _Codigo3;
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
                    _Codigo3 = value;
                }
                else
                {
                    _Codigo3 = string.Empty;
                }
            }
        }

        public string Codigo4
        {
            get
            {
                if ((_Codigo4 != null))
                {
                    return _Codigo4;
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
                    _Codigo4 = value;
                }
                else
                {
                    _Codigo4  = string.Empty;
                }
            }
        }

        public string Codigo5
        {
            get
            {
                if ((_Codigo5 != null))
                {
                    return _Codigo5;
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
                    _Codigo5 = value;
                }
                else
                {
                    _Codigo5 = string.Empty;
                }
            }
        }

        public string Descripcion1
        {
            get
            {
                if ((_Descripcion1 != null))
                {
                    return _Descripcion1;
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
                    _Descripcion1 = value;
                }
                else
                {
                    _Descripcion1 = string.Empty;
                }
            }
        }

        public string Descripcion2
        {
            get
            {
                if ((_Descripcion2 != null))
                {
                    return _Descripcion2;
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
                    _Descripcion2 = value;
                }
                else
                {
                    _Descripcion2 = string.Empty;
                }
            }
        }

        public string Descripcion3 
        {
            get
            {
                if ((_Descripcion3 != null))
                {
                    return _Descripcion3;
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
                    _Descripcion3 = value;
                }
                else
                {
                    _Descripcion3 = string.Empty;
                }
            }
        }

        public string Descripcion4
        {
            get
            {
                if ((_Descripcion4 != null))
                {
                    return _Descripcion4;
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
                    _Descripcion4 = value;
                }
                else
                {
                    _Descripcion4 = string.Empty;
                }
            }
        }

        public string Descripcion5
        {
            get
            {
                if ((_Descripcion5 != null))
                {
                    return _Descripcion5;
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
                    _Descripcion5 = value;
                }
                else
                {
                    _Descripcion5 = string.Empty;
                }
            }
        }

        

             
    }
 }
