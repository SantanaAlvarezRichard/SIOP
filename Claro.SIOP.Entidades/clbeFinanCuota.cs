using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class clbeFinanCuota
    {

        public int SIOPTN_NRO_CUO { get; set; }
        public string SIOPTV_NRO_DOC { get; set; }
        public double SIOPTN_MONT_CUO { get; set; }
        public string SIOPTD_FEC_EMI { get; set; }
        public string SIOPTD_FEC_VEN { get; set; }
        public string SIOPTD_FEC_PAG { get; set; }
        public string SIOPTV_ESTADO { get; set; }
        public int SIOPTN_CTC_ID { get; set; }
        public int SIOPTN_KEY { get; set; }

    }
}
