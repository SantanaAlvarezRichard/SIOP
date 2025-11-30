using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;

namespace Claro.SIOP.Negocios
{
    public class clbcConsultaLineaCuenta
    {
        //Proy-40018     
        public void ConsultaCuenta(string strTipoConsulta, string strValor, ref string strResponseCode, ref string strResponseMsg) {
            new cldalcBWConsultaLineaCuenta().ConsultaCuenta(strTipoConsulta ,strValor, ref strResponseCode, ref strResponseMsg);
        }
    }
}
