using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;

namespace Claro.SIOP.Negocios
{
    
    public class clbcInsertaOCCCBIO
    {

        public void InsertaOCCCBIO(ref clbeOCC oOCC, string sCutsnum)
        {
            new cldalInsertaOCCCBIO().InsertaOCCCBIO(ref oOCC, sCutsnum);
        }
    }
}
