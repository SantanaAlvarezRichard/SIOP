using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;


namespace Claro.SIOP.Negocios
{
    public class clbcReprocConcilCajas
    {
        public clbeReprocConcilCajas Existe_CacSrv(clbeReprocConcilCajas s)
        {
            return new cldalcReprocConcilCajas().Existe_CacSrv(s);
        }

        public clbeReprocConcilCajas Agregar_DatosCab(clbeReprocConcilCajas i)
        {
            return new cldalcReprocConcilCajas().Agregar_DatosCab(i);  
        }

        public clbeReprocConcilCajas Agregar_DatosDet(clbeReprocConcilCajas i)
        {
            return new cldalcReprocConcilCajas().Agregar_DatosDet(i);
        }

        public clbeReprocConcilCajas Modificar_DatosDet(clbeReprocConcilCajas i)
        {
            return new cldalcReprocConcilCajas().Modificar_DatosDet(i);
        }

        public clbeReprocConcilCajas Eliminar_DatosDet(clbeReprocConcilCajas i)
        {
            return new cldalcReprocConcilCajas().Eliminar_DatosDet(i);
        }

        public List<clbeReprocConcilCajas> ListaDatosCab(clbeReprocConcilCajas s)
        {
            return new cldalcReprocConcilCajas().ListaDatosCab(s);
        }

        public List<clbeReprocConcilCajas> BusquedaDatosReprocCajas(clbeReprocConcilCajas s)
        {
            return new cldalcReprocConcilCajas().BusquedaDatosReprocCajas(s);
        }
    }
}
