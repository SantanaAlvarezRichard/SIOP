using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;

namespace Claro.SIOP.Negocios
{
    public class clbcConsultaLineaCuentaCBIO
    {

        public void ConsultaCuenta(string strTipoConsulta, string strValor,ref string strcodCuenta, ref string strResponseCode, ref string strResponseMsg)
        {
            new cldalcBWConsultaLineaCuentaCBIO().ConsultaCuenta(strTipoConsulta, strValor,ref strcodCuenta, ref strResponseCode, ref strResponseMsg);
        }
    }
}
