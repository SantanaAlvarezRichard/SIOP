using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeOCC
    {
        private string _cuenta;
        private string _razon_social;
        private int _nro_occ;
        private string _fac_seleccion;
        private int _periodo;
        private string _importe;
        private string _nombre_occ;
        private string _comentario;
        private string _fecha_ingreso;
        private string _cta_contable;
        private string _fecha_validez;
        private string _msg_error;
        private int _respuesta;
        private String _cadenaLog4Net;
        private string _motivo_anulacion;
        private string _resultado_operacion;
        private string _usuario;
        private string _aplicativo;
        private string _fecha_proceso;
        private long _cod_Registro;
        private int _estado;
        private string _nombres;
        private string _apellidos;
        private long _customerid;
        private string _dni;
        //INICIATIVA 556
        private string _coIdPub;
        private string _categoria;
        private string _facturada;
        //INICIATIVA 556-SIOP_4
        private string _trama;
        private int _occdn_id;
        private string _origen;
        public string Dni
        {
            get { return _dni; }
            set { _dni = value; }
        }

        public long Customerid
        {
            get { return _customerid; }
            set { _customerid = value; }
        }

        public string Apellidos
        {
            get { return _apellidos; }
            set { _apellidos = value; }
        }

        public string Nombres
        {
            get { return _nombres; }
            set { _nombres = value; }
        }

        public int Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public long Cod_Registro
        {
            get { return _cod_Registro; }
            set { _cod_Registro = value; }
        }

        public string Fecha_proceso
        {
            get { return _fecha_proceso; }
            set { _fecha_proceso = value; }
        }

        public string Aplicativo
        {
            get { return _aplicativo; }
            set { _aplicativo = value; }
        }

        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        public string Resultado_operacion
        {
            get { return _resultado_operacion; }
            set { _resultado_operacion = value; }
        }

        public string Motivo_anulacion
        {
            get { return _motivo_anulacion; }
            set { _motivo_anulacion = value; }
        }

        public String CadenaLog4Net
        {
            get { return _cadenaLog4Net; }
            set { _cadenaLog4Net = value; }
        }

        public string Cuenta
        {
            get { return _cuenta; }
            set { _cuenta = value; }
        }

        public string Razon_social
        {
            get { return _razon_social; }
            set { _razon_social = value; }
        }

        public int Nro_occ
        {
            get { return _nro_occ; }
            set { _nro_occ = value; }
        }

        public string Fac_seleccion
        {
            get { return _fac_seleccion; }
            set { _fac_seleccion = value; }
        }

        public int Periodo
        {
            get { return _periodo; }
            set { _periodo = value; }
        }

        public string Importe
        {
            get { return _importe; }
            set { _importe = value; }
        }

        public string Nombre_occ
        {
            get { return _nombre_occ; }
            set { _nombre_occ = value; }
        }

        public string Comentario
        {
            get { return _comentario; }
            set { _comentario = value; }
        }

        public string Fecha_ingreso
        {
            get { return _fecha_ingreso; }
            set { _fecha_ingreso = value; }
        }

        public string Cta_contable
        {
            get { return _cta_contable; }
            set { _cta_contable = value; }
        }

        public string Fecha_validez
        {
            get { return _fecha_validez; }
            set { _fecha_validez = value; }
        }

        public string Msg_error
        {
            get { return _msg_error; }
            set { _msg_error = value; }
        }

        public int Respuesta
        {
            get { return _respuesta; }
            set { _respuesta = value; }
        }

        //INICIATIVA 556
        public string coIdPub
        {
            get { return _coIdPub; }
            set { _coIdPub = value; }
        }
        public string categoria
        {
            get { return _categoria; }
            set { _categoria = value; }
        }
        public string facturada
        {
            get { return _facturada; }
            set { _facturada = value; }
        }
        //INICIATIVA 556-SIOP_4
        public string trama
        {
            get { return _trama; }
            set { _trama = value; }
        }
        public int occdn_id
        {
            get { return _occdn_id; }
            set { _occdn_id = value; }
        }
        public string origen
        {
            get { return _origen; }
            set { _origen = value; }
        }
    }
}
