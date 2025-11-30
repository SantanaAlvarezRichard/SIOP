using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades.CreacionOCCs
{
    public class clbeCreacionOCCCab
    {
        public DateTime fechaProceso { get; set; }
        public int registrosOk { get; set; }
        public int registrosError { get; set; }  

        private int _idproceso;
        private string _tipoproceso;
        private string _tipo_occ;
        private string _usuario;
        private int _nro_registros;
        private string _estado;        
        private string _nombre_archivo;

        public int idproceso
        {
            get { return _idproceso; }
            set { _idproceso = value; }
        }
        public string tipoproceso
        {
            get { return _tipoproceso; }
            set { _tipoproceso = value; }
        }
        public string tipo_occ
        {
            get { return _tipo_occ; }
            set { _tipo_occ = value; }
        }
        public string usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        public int nro_registros
        {
            get { return _nro_registros; }
            set { _nro_registros = value; }
        }

        public string estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public string nombre_archivo
        {
            get { return _nombre_archivo; }
            set { _nombre_archivo = value; }
        }

    }
}
