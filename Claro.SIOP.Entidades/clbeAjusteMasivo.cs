using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace Claro.SIOP.Entidades
{
    public class clbeAjusteMasivo
    {
        public clbeAjusteMasivo()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        private string _Cadena;
        private string _CodProd;
        private string _sCuenta;
        private string _cadenaLog4Net;
        private int _CodCli;
        private string _NroRef;
        private Int32 _NumDoc;
        private string _FecRegis;
        private string _FecRefer;

        private DateTime _FecRegis2;
        private DateTime _FecRefer2;

        private string _Comentar;
        private string _CtaCtble;
        private int _CodDoc;
        private string _Cantidad;
        private string _Usuario;
        private int _respuesta;
        private string _msgError;
        private int _Correlativo;
        private string _Registro;
        private string _RegistroRech;
        private string _Tipo;
        private string _ValTipo;
        private string _msgRechazo;

        public string msgRechazo
        {
            set { _msgRechazo = value; }
            get { return _msgRechazo; }
        }

        public string cadenaLog4Net
        {
            set { _cadenaLog4Net = value; }
            get { return _cadenaLog4Net; }
        }

        public string ValTipo
        {
            set { _ValTipo = value; }
            get { return _ValTipo; }
        }

        public string Tipo
        {
            set { _Tipo = value; }
            get { return _Tipo; }
        }

        public int Correlativo
        {
            set { _Correlativo = value; }
            get { return _Correlativo; }
        }

        public string Registro
        {
            set { _Registro = value; }
            get { return _Registro; }
        }

        public string RegistroRech
        {
            set { _RegistroRech = value; }
            get { return _RegistroRech; }
        }

        public string Cadena
        {
            set { _Cadena = value; }
            get { return _Cadena; }
        }

        public string CodProd
        {
            set { _CodProd = value; }
            get { return _CodProd; }
        }

        public string sCuenta
        {
            set { _sCuenta = value; }
            get { return _sCuenta; }
        }

        public int CodCli
        {
            set { _CodCli = value; }
            get { return _CodCli; }
        }

        public string NroRef
        {
            set { _NroRef = value; }
            get { return _NroRef; }
        }
        
        public int NumDoc
        {
            set { _NumDoc = value; }
            get { return _NumDoc; }
        }

        public string Comentar
        {
            set { _Comentar = value; }
            get { return _Comentar; }
        }

        public string FecRegis
        {
            set { _FecRegis = value; }
            get { return _FecRegis; }
        }

        public string FecRefer
        {
            set { _FecRefer = value; }
            get { return _FecRefer; }
        }


        public DateTime FecRegis2
        {
            set { _FecRegis2 = value; }
            get { return _FecRegis2; }
        }


        public DateTime FecRefer2
        {
            set { _FecRefer2 = value; }
            get { return _FecRefer2; }
        }


        public string CtaCtble
        {
            set { _CtaCtble = value; }
            get { return _CtaCtble; }
        }

        public int CodDoc
        {
            set { _CodDoc = value; }
            get { return _CodDoc; }
        }

        public string Cantidad
        {
            set { _Cantidad = value; }
            get { return _Cantidad; }
        }

        public string Usuario
        {
            set { _Usuario = value; }
            get { return _Usuario; }
        }

        public int respuesta
        {
            get { return _respuesta; }
            set { _respuesta = value; }
        }

        public string MsgError
        {
            set { _msgError = value; }
            get { return _msgError; }
        }

    }
}
