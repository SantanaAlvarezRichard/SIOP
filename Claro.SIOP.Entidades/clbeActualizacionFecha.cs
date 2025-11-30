using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeActualizacionFecha : IEquatable<clbeActualizacionFecha>
    {
        private string _Documento;
        private string _FechaEmision;
        private string _CustomerId;
		private string _FechaAmpliacion;
        private string _Login;
        private string _ipEquipo;
        private string _ipServidor;
        private string _ExistBSCS;
        private string _ExistGVNUE;
        private DateTime _FechaIns;
        private int _CodErr;
        private string _Estado_Desc;

        private string _Estatus;
        private string _mensage;
        //JVasquez
        private string _Origen_Doc;
        private string _Tipo_Doc;
        private string _Tipo_Error;


        public bool Equals(clbeActualizacionFecha other)
        {
            if (this.Documento == other.Documento &&
                this.FechaEmision == other.FechaEmision &&
                this.CustomerId == other.CustomerId &&
                this.FechaAmpliacion == other.FechaAmpliacion)
                return true;
            else
                return false;
        }

        public override bool Equals(Object obj)
        {
            if (obj == null) return base.Equals(obj);

            if (!(obj is clbeActualizacionFecha))
                throw new InvalidCastException("The 'obj' argument is not a Person object.");
            else
                return Equals(obj as clbeActualizacionFecha);
        }

        public static bool operator ==(clbeActualizacionFecha person1, clbeActualizacionFecha person2)
        {
            return person1.Equals(person2);
        }

        public static bool operator !=(clbeActualizacionFecha person1, clbeActualizacionFecha person2)
        {
            return (!person1.Equals(person2));
        }

        public clbeActualizacionFecha()
		{
            _Documento = string.Empty;
            _FechaEmision = string.Empty;
            _CustomerId = string.Empty;
            _FechaAmpliacion = string.Empty;
            _Login = string.Empty;
            _ipEquipo = string.Empty;
            _ipServidor = string.Empty;
            _ExistBSCS = string.Empty;
            _ExistGVNUE = string.Empty;
            _FechaIns = DateTime.Now;
            _CodErr = 0;
            _Estado_Desc = string.Empty;

            _Estatus = string.Empty;
            _mensage = string.Empty;
            _Tipo_Error = string.Empty;
		}

        public int CodErr
        {
            get { return _CodErr; }

            set { _CodErr = value; }
        }

        public string Documento

        {
            get { return _Documento; }

            set { _Documento = value; }
        }

        public string FechaEmision
        {
            get { return _FechaEmision; }

            set { _FechaEmision = value; }
        }


        public string CustomerId
        {
            get { return _CustomerId; }

            set { _CustomerId = value; }
        }


        public string FechaAmpliacion
        {
            get { return _FechaAmpliacion; }

            set { _FechaAmpliacion = value; }
        }

        public string Login
        {
            get { return _Login; }

            set { _Login = value; }
        }

        public string IPEquipo
        {
            get { return _ipEquipo; }

            set { _ipEquipo = value; }
        }

        public string IPServidor
        {
            get { return _ipServidor; }

            set { _ipServidor = value; }
        }



        public string ExistBSCS
        {
            get { return _ExistBSCS; }

            set { _ExistBSCS = value; }
        }


        public string ExistGVNUE
        {
            get { return _ExistGVNUE; }

            set { _ExistGVNUE = value; }
        }

        public DateTime FechaIns
        {
            get { return _FechaIns; }

            set { _FechaIns = value; }
        }

        public string Estado_Desc
        {
            get { return _Estado_Desc; }
             
            set { _Estado_Desc = value; }
        }    


        public string Estatus
        {
            get { return _Estatus; }

            set { _Estatus = value; }
        }

        public string Message
        {
            get { return _mensage; }

            set { _mensage = value; }
        }

        //JVasquez
        public string Origen_Doc
        {
            get { return _Origen_Doc; }
            set { _Origen_Doc = value; }
        }

        public string Tipo_Doc
        {
            get { return _Tipo_Doc; }
            set { _Tipo_Doc = value; }
        }

        public string Tipo_Error
        {
            get { return _Tipo_Error; }
            set { _Tipo_Error = value; }
        }
    }
 }
