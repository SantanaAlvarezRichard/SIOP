using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Common;
using Claro.SIOP.Datos;
using System.Data;
using System.Collections;


namespace Claro.SIOP.Negocios
{
    public class clbcPagosDoblesMasivo
    {
        public List<clbePagosDobles> consultarPagosDobles(string FechaInicio, string FechaFinal, string Cod_App, string User_App)
        {
            return new cldalcPagosDoblesMasivo().consultarPagosDobles(FechaInicio, FechaFinal, Cod_App, User_App);
        }
    }
}
