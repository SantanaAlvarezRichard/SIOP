using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.Datos;

namespace Claro.SIOP.Negocios
{
    public class clbcConsultaCliente
    {

        public clbeOCC ConsultaDatosCliente(clbeConsultaDatosClienteRequest oclbeConsultaDatosClienteRequest)
        {

            cldalcWSConAddressReadBL oBj = new cldalcWSConAddressReadBL();
            return oBj.ConsultaDatosCliente(oclbeConsultaDatosClienteRequest);

        }
    }
}
