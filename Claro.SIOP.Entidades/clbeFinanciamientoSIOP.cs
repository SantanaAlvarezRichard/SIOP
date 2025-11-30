using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeFinanciamientoSIOP
    {
        public string SIOPTV_NUME_DOC { get; set; }
        public string SIOPTV_CODI_CLI { get; set; }
        public int SIOPTN_FINAN_ID { get; set; }
        public string SIOPTD_FECH_REG { get; set; }
        public string SIOPTV_ESTA_FIN { get; set; }
    }


    public class clbeFinanciamientoSIOPDet : clbeFinanciamientoSIOP
    {

        public string SIOPTV_CLIENTE { get; set; }
        public string FECHA_EMISION { get; set; }
        public double IMPORTE_FINANCIADO { get; set; }
        public double IMPORTE_CUOTAINICIAL { get; set; }
        public string TOTAL_CUOTAS { get; set; }
        public double IMPORTE_CUOTA { get; set; }
        public string NRO_CUOTADESBLOQUEO { get; set; }
        public string COD_EMPLEADO { get; set; }

        //Anulacion
        public string SIOPTV_COMENTARIO_ANUL { get; set; }
        public string SIOPTTN_CANTIDAD_ANUL { get; set; }
        public string SIOPTV_USUA_ANUL { get; set; }
        public string SIOPTV_FECHA_ANUL { get; set; }
        public string SIOPTV_TIPO_ANUL { get; set; }

        public string SIOPTV_ESTA_FIN { get; set; }
        public int CANT_ANULACIONES { get; set; }

        //public string SIOPTV_TIPO_DOC { get; set; }
        //public string SIOPTV_ID_CLIEN { get; set; }
        //public string SIOPTV_TIPO_PRO { get; set; }
        //public string SIOPTV_ORIGEN { get; set; }
        //public string SIOPTV_CLIENTE { get; set; }
        //public string SIOPTV_CICLO { get; set; }
        //public string SIOPTV_DIRE_CLI { get; set; }
        //public string SIOPTN_LIMI_CRE { get; set; }
        //public string SIOPTV_DEPA_NOM { get; set; }
        //public string SIOPTV_DIST_NOM { get; set; }
        //public string SIOPTV_ESTA_CUE { get; set; }
        //public string SIOPTN_MONT_DEU { get; set; }
        //public string SIOPTN_MONT_INI { get; set; }
        //public string SIOPTN_FLAG_CON { get; set; }
        //public string SIOPTN_MONT_CON { get; set; }
        //public string SIOPTN_CUOT_REV { get; set; }
        //public string SIOPTN_MONT_FIN { get; set; }
        //public string SIOPTD_FECH_BLO { get; set; }
        //public string SIOPTN_TOTA_CUO { get; set; }
        //public string SIOPTN_VALO_CUO { get; set; }
        //public string SIOPTN_COST_FIN { get; set; }
        //public string SIOPTN_CUOT_DES { get; set; }
        //public string SIOPTN_CUOT_PAG { get; set; }
        //public string SIOPTV_ESTA_FIN { get; set; }
        //public string SIOPTN_FLAG_EST { get; set; }
        //public string SIOPTV_COME_FIN { get; set; }
        //public string SIOPTN_FLAG_ROM { get; set; }
        //public string SIOPTV_PUNT_ATE { get; set; }
        //public string SIOPTV_USUA_REG { get; set; }
        
        //public string SIOPTD_FECH_MOD { get; set; }
        //public string SIOPTV_REGLA { get; set; }


    }
}
