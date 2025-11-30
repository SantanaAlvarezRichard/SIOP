using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace Claro.SIOP.Entidades
{
    public class clbeUsuario
    {
        public clbeUsuario()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        private string _resultado;
        private string _id;
        private string _login;
        private string _nombre;
        private string _apellidos;
        private string _nombre_completo;
        private string _area_usuario;
        private string _id_area;
        private string _perfil;
        private string _email;
        private ArrayList _opciones_seguridad;

        public string Resultado
        {
            set { _resultado = value; }
            get { return _resultado; }
        }

        public string AreaID
        {
            set { _id_area = value; }
            get { return _id_area; }
        }

        public string UsuarioId
        {
            set { _id = value; }
            get { return _id; }
        }

        public string Login
        {
            set { _login = value; }
            get { return _login; }
        }

        public string Nombre
        {
            set { _nombre = value; }
            get { return _nombre; }
        }

        public string Apellidos
        {
            set { _apellidos = value; }
            get { return _apellidos; }
        }

        public string NombreCompleto
        {
            set { _nombre_completo = value; }
            get
            {
                if (_nombre != "" && _apellidos != "")
                    _nombre_completo = _nombre + " " + _apellidos;
                return _nombre_completo;
            }
        }

        public string AreaUsuario
        {
            set { _area_usuario = value; }
            get { return _area_usuario; }
        }
        public string Perfil
        {
            set { _perfil = value; }
            get { return _perfil; }
        }

        public string Email
        {
            set { _email = value; }
            get { return _email; }
        }

        public ArrayList OpcionesSeguridad
        {

            set { _opciones_seguridad = value; }
            get { return _opciones_seguridad; }
        }
    }
}
