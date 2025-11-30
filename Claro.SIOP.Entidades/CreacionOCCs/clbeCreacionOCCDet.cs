using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.CreacionOCCs
{
    public class clbeCreacionOCCDet
    {
        public string estadoDes { get; set; }
        public string observacion { get; set; }   
        private int _id_detalle;
        private int _occcn_id;
        private string _trama;
        private string _cuenta;
        private long _custumerId;
        private int _cod_bscs7;
        private int _cod_bscs9;
        private string _fecha_carga; 
        private int _periodo;
        private decimal _monto;        
        private string _comentario;
        private int _estado;
        private string _origen;
        private string _usuario_registro;
        private string _usuario_actualizacion;
        private string _cod_occ;

        public int id_detalle
        {
            get { return _id_detalle; }
            set { _id_detalle = value; }
        }
        public int occcn_id
        {
            get { return _occcn_id; }
            set { _occcn_id = value; }
        }
        public string trama
        {
            get { return _trama; }
            set { _trama = value; }
        }

        public string cuenta
        {
            get { return _cuenta; }
            set { _cuenta = value; }
        }
        public long custumerId
        {
            get { return _custumerId; }
            set { _custumerId = value; }
        }
        public int cod_bscs7
        {
            get { return _cod_bscs7; }
            set { _cod_bscs7 = value; }
        }

        public int cod_bscs9
        {
            get { return _cod_bscs9; }
            set { _cod_bscs9 = value; }
        }
        public string fecha_carga
        {
            get { return _fecha_carga; }
            set { _fecha_carga = value; }
        }
        public int periodo
        {
            get { return _periodo; }
            set { _periodo = value; }
        }
        public decimal monto
        {
            get { return _monto; }
            set { _monto = value; }
        }
        public string comentario
        {
            get { return _comentario; }
            set { _comentario = value; }
        }
        public int estado
        {
            get { return _estado; }
            set { _estado = value; }
        }
        public string origen
        {
            get { return _origen; }
            set { _origen = value; }
        }
        public string usuario_registro
        {
            get { return _usuario_registro; }
            set { _usuario_registro = value; }
        }
        public string usuario_actualizacion
        {
            get { return _usuario_actualizacion; }
            set { _usuario_actualizacion = value; }
        }
        public string cod_occ
        {
            get { return _cod_occ; }
            set { _cod_occ = value; }
        }
        
    }
}
