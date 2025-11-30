using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;

namespace Claro.SIOP.Negocios
{
    public class clbcValidaCuentaMigradaOCC
    {

        public void ConsultaCuenta(string strTipoConsulta, string strValor, ref string strNum, ref string strcodCuenta,ref string strstrcoId, ref string strResponseCode, ref string strResponseMsg)
        {
              
            new cldalValidaCuentaMigradaOCC().ConsultaCuenta(strTipoConsulta, strValor, ref strNum, ref strcodCuenta,ref strstrcoId, ref strResponseCode, ref strResponseMsg);
        }
    }
}
