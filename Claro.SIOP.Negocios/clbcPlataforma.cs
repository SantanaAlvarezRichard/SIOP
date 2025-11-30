using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;

namespace Claro.SIOP.Negocios
{
    public class clbcPlataforma
    {
        public List<clbePlataforma> ListaPlataformas()
        {
            return new cldalcPlataforma().ListaPlataformas();
        }
    }
}
