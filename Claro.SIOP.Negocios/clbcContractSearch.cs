using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;

namespace Claro.SIOP.Negocios
{
    public class clbcContractSearch
    {
        public void ContractSearch(string sNum,ref string cuenta,ref string cContr, ref string strResponseCode, ref string strResponseMsg)
        {

            new cldalContractSearch().ContractSearch(sNum,ref cuenta,ref cContr, ref strResponseCode, ref strResponseMsg);
        }
    }
}
