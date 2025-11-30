using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;

namespace Claro.SIOP.Negocios
{
    public class clbcFinanciamiento_SIOP
    {

        #region SIOP
        public bool FINANSU_ANULA_FINAN_SIOP(string PI_FINAN_ID,
                                             string PI_CODI_CLI,
                                             string PI_ESTADO,
                                             string PI_COMENTARIO_ANUL,
                                             string PI_USUA_ANUL,
                                             string PI_TIPO_ANUL,
                                             out int CANT_ANULACIONES,
                                             out int PO_CODIGO_RESP,
                                             out string PO_MENS_RESP)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSU_ANULA_FINAN_SIOP(PI_FINAN_ID,
                                                PI_CODI_CLI,
                                                PI_ESTADO,
                                                PI_COMENTARIO_ANUL,
                                                PI_USUA_ANUL,
                                                PI_TIPO_ANUL,
                                                out CANT_ANULACIONES,
                                                out PO_CODIGO_RESP,
                                                out PO_MENS_RESP);
        }

        public bool FINANSU_ACTUALIZA_CUOTAS_FIN(string PI_FINAN_ID,
                                                 string CUOTA_KEY,
                                                 string PI_ESTADO,
                                                 out int PO_CODIGO_RESP,
                                                 out string PO_MENS_RESP)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSU_ACTUALIZA_CUOTAS_FIN(PI_FINAN_ID,
                                                    CUOTA_KEY,
                                                    PI_ESTADO,
                                                    out PO_CODIGO_RESP,
                                                    out PO_MENS_RESP);
        }

        public List<clbeFinanCuota> FINANSS_LISTA_CUOTAS(string PI_FINAN_ID,
                                                         out int PO_CODIGO_RESP,
                                                         out string PO_MENS_RESP)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSS_LISTA_CUOTAS(PI_FINAN_ID,
                                            out PO_CODIGO_RESP,
                                            out PO_MENS_RESP);
        }

        public List<clbeFinanciamientoSIOP> FINANSS_LISTA_FINAN_SIOP(int PI_DATO,
                                                                     string PI_VALOR,
                                                                     out int PO_CODIGO_RESP,
                                                                     out string PO_MENS_RESP)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSS_LISTA_FINAN_SIOP(PI_DATO,
                                                PI_VALOR,
                                                out PO_CODIGO_RESP,
                                                out PO_MENS_RESP);
        }
        public clbeFinanciamientoSIOPDet FINANSS_BUSCA_FINAN_SIOP(int PI_IDFINANCIAMIENTO,
                                                                 out int PO_CODIGO_RESP,
                                                                 out string PO_MENS_RESP)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSS_BUSCA_FINAN_SIOP(PI_IDFINANCIAMIENTO,
                                                out PO_CODIGO_RESP,
                                                out PO_MENS_RESP);
        }
        public bool FINANSS_LISTA_AJUSTES_FIN(string PI_IDFINANCIAMIENTO,
                                      out string PO_AJUSTES,
                                      out int PO_CODIGO_RESP,
                                      out string PO_MENS_RESP)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSS_LISTA_AJUSTES_FIN(PI_IDFINANCIAMIENTO,
                                                 out PO_AJUSTES,
                                                 out PO_CODIGO_RESP,
                                                 out PO_MENS_RESP);
        }
        public bool FINANSS_BUSCA_CUSTOMER_FIN(string PI_CUSTOMERID,
                                               out int PO_CANT_ANUL,
                                               out int PO_CODIGO_RESP,
                                               out string PO_MENS_RESP)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSS_BUSCA_CUSTOMER_FIN(PI_CUSTOMERID,
                                                  out PO_CANT_ANUL,
                                                  out PO_CODIGO_RESP,
                                                  out PO_MENS_RESP);
        }
        #endregion

        #region OAC
        public bool FINANSS_VERIFICA_ESTADO_CUOTA(string PV_CUSTOMER_ID,
                                                 string PV_NRO_DOC,
                                                 out string XV_ESTADO_FIN,
                                                 out string XV_STATUS,
                                                 out string XV_MESSAGE)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSS_VERIFICA_ESTADO_CUOTA(PV_CUSTOMER_ID,
                                                     PV_NRO_DOC,
                                                     out XV_ESTADO_FIN,
                                                     out XV_STATUS,
                                                     out XV_MESSAGE);
        }

        public bool FINANSU_ANULA_FINAN_OAC(string PV_CUSTOMER_ID,
                                            string PV_ID_FIN,
                                            string PV_ADJ_FIN,
                                            out string XV_STATUS,
                                            out string XV_MESSAGE)
        {
            cldalcFinanciamiento_SIOP obj = new cldalcFinanciamiento_SIOP();
            return obj.FINANSU_ANULA_FINAN_OAC(PV_CUSTOMER_ID,
                                               PV_ID_FIN,
                                               PV_ADJ_FIN,
                                               out XV_STATUS,
                                               out XV_MESSAGE);
        }
        #endregion

    }
}
