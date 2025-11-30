using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.consultarDatosOCCRest
{
    [Serializable]
    public class datosOCC
    {
        public datosOCC()
        {
        }
        private string _cuenta;
        private string _razonSocial;
        private string _nroOCC;
        private string _factSeleccionada;
        private string _periodos;
        private string _importe;
        private string _nombreOCC;
        private string _comentario;
        private string _fecIngreso;
        private string _cuentaContable;
        private string _fecValidez;
        private string _categoria;
        private string _coidPub;

        public string cuenta
        {
            set { _cuenta = value; }
            get { return _cuenta; }
        }
        public string razonSocial
        {
            set { _razonSocial = value; }
            get { return _razonSocial; }
        }
        public string nroOCC
        {
            set { _nroOCC = value; }
            get { return _nroOCC; }
        }
        public string factSeleccionada
        {
            set { _factSeleccionada = value; }
            get { return _factSeleccionada; }
        }
        public string periodos
        {
            set { _periodos = value; }
            get { return _periodos; }
        }
        public string importe
        {
            set { _importe = value; }
            get { return _importe; }
        }
        public string nombreOCC
        {
            set { _nombreOCC = value; }
            get { return _nombreOCC; }
        }
        public string comentario
        {
            set { _comentario = value; }
            get { return _comentario; }
        }
        public string fecIngreso
        {
            set { _fecIngreso = value; }
            get { return _fecIngreso; }
        }
        public string cuentaContable
        {
            set { _cuentaContable = value; }
            get { return _cuentaContable; }
        }
        public string fecValidez
        {
            set { _fecValidez = value; }
            get { return _fecValidez; }
        }
        public string categoria
        {
            set { _categoria = value; }
            get { return _categoria; }
        }
        public string coidPub
        {
            set { _coidPub = value; }
            get { return _coidPub; }
        }

    }
}
