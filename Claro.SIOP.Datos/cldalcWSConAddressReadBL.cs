using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP;
using System.Configuration;
using log4net;
using Claro.SIOP.Common;
using Claro.SIOP.Entidades;
using Claro.SIOP.WS.WSConAddressReadCliente;
namespace Claro.SIOP.Datos
{

    public class cldalcWSConAddressReadBL
    {
        private static ILog log = LogManager.GetLogger(typeof(cldalcWSConAddressReadBL));

        #region "Métodos No Transaccionales"
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strNumeroTelefono"></param>
        /// <returns></returns>
        public clbeOCC ConsultaDatosCliente(clbeConsultaDatosClienteRequest oFiltro)
        {
            AddressReadService oServicio = new AddressReadService();
            valuesListpartRequest oValuesListpartRequest = null;
            valuesListpartRequest[] oValues = null;
            clbeOCC oclbeOCC = new clbeOCC();
            string descRespuesta;
            int IntRow = 0;
            try
            {
                oServicio.Url = ConfigurationManager.AppSettings["urlWebServiceConAddressRead"];
                oServicio.Credentials = System.Net.CredentialCache.DefaultCredentials;
                oServicio.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["timeOut_WebServiceConAddressRead"]); 
                log.InfoFormat("WS:{0}", oServicio.Url);
                log.InfoFormat("Método: {0}", "addressRead");
                log.InfoFormat("Parámetos de Entrada => adrType: {0}, csId: {1}, csIdPub: {2}, key: {3}, value: {4}", oFiltro.adrType, oFiltro.csId, oFiltro.csIdPub, oFiltro.key, oFiltro.value);
                addressReadRequest oAddressReadRequest = new addressReadRequest();
                addressReadResponse oAddressReadResponse = new addressReadResponse();
                inputAttributes oInputAttributes = new inputAttributes();
                sessionChangeRequest oSessionChangeRequest = new sessionChangeRequest();

                oValues = new valuesListpartRequest[1];

                oInputAttributes.adrType = oFiltro.adrType;
                oInputAttributes.csId = Convert.ToInt64(oFiltro.csId);
                oInputAttributes.csIdSpecified = true;
                oInputAttributes.csIdPub = "";

                oValuesListpartRequest = new valuesListpartRequest
                {
                    key = Convert.ToString(oFiltro.key),
                    value = Convert.ToString(oFiltro.value)
                };

                oValues[IntRow] = oValuesListpartRequest;
                oSessionChangeRequest.values = oValues;
                oAddressReadRequest.inputAttributes = oInputAttributes;
                oAddressReadRequest.sessionChangeRequest = oSessionChangeRequest;
                oAddressReadResponse = oServicio.addressRead(oAddressReadRequest);
                if (oAddressReadResponse != null)
                {
                    oclbeOCC.Razon_social = oAddressReadResponse.adrLname+" "+oAddressReadResponse.adrFname;
                    oclbeOCC.Cuenta = oAddressReadResponse.csIdPub;
                }
                else 
                {
                    oclbeOCC = null;
                }
            }
            catch (Exception ex)
            {
                oclbeOCC = null;
                descRespuesta = ex.Message.ToString();
                log.InfoFormat("Error en el Servicio : {0}", String.Format("{0}:{1}", "Error", descRespuesta));
            }
            finally
            {
                if (oServicio != null)
                {
                    oServicio = null;
                }

            }
            return oclbeOCC;
        }
        #endregion
    }
}
