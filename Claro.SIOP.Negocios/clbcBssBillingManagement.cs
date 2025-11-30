using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
namespace Claro.SIOP.Negocios
{
    public class clbcBssBillingManagement
    {
        //Proy-40018     
        public void Actualizar_FechaVenc( string currentUser, string strUser, string strClave,string strDocumento, DateTime FechaAmpliacion, ref string strResponseCode, ref string strResponseMsg)
        {
            new cldalcBWBssBillingManagement().ActualizarFecha( currentUser, strUser, strClave, strDocumento, FechaAmpliacion, ref strResponseCode, ref strResponseMsg);
        }
    }
}
