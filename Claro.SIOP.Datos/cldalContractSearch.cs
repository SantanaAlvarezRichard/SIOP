using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using log4net;
using System.Configuration;
using Claro.SIOP.WS.CON_CONTRACTS_SEARCH_WS;

namespace Claro.SIOP.Datos
{
    public class cldalContractSearch
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcBWConsultaLineaCuenta));
        private WS.CON_CONTRACTS_SEARCH_WS.ContractsSearchServiceSoap11QSService oOCC = new WS.CON_CONTRACTS_SEARCH_WS.ContractsSearchServiceSoap11QSService();
        public cldalContractSearch()
        {
            oOCC.Url = ConfigurationManager.AppSettings["rutaContractSearch"];
            oOCC.Credentials = System.Net.CredentialCache.DefaultCredentials;
            oOCC.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["timeOut_cldalContractSearch"]);
        }
        public void ContractSearch(string sNum,ref string cuenta,ref string cContr, ref string Respuesta, ref string Resultado_operacion)
        {
            log.Info("Inicio");
            log.Info("[ContractSearch]");
            log.InfoFormat("[Servicio]: rutaInsertaOCCBSCSIX :{0}", ConfigurationManager.AppSettings["rutaInsertaOCCBSCSIX"]);
            WS.CON_CONTRACTS_SEARCH_WS.contractsSearchRequest objRequest = new WS.CON_CONTRACTS_SEARCH_WS.contractsSearchRequest();
            WS.CON_CONTRACTS_SEARCH_WS.contractsSearchResponse objResponse = new WS.CON_CONTRACTS_SEARCH_WS.contractsSearchResponse();
            contractsListpartResponse oCursor = new contractsListpartResponse();
            try
            {
                
                inputAttributes oInputAttributes = new inputAttributes();
                sessionChangeRequest oSessionChangeRequest = new sessionChangeRequest();
                valuesListpartRequest[] oValues = null;
                valuesListpartRequest oValuesListpartRequest = null;
                oValues = new valuesListpartRequest[1];

                oValuesListpartRequest = new valuesListpartRequest
                {
                    key = ConfigurationManager.AppSettings["sessionChangeRequest_key_Seach_Contracts"],
                    value = ConfigurationManager.AppSettings["sessionChangeRequest_value_Seach_Contracts"]
                };

                oValues[0] = oValuesListpartRequest;
                oSessionChangeRequest.values = oValues;
                oInputAttributes.searcher = ConfigurationManager.AppSettings["searcher"];
                oInputAttributes.dirnum = ConfigurationManager.AppSettings["searcherPrefijoOCC"]+sNum;                
                objRequest.inputAttributes = oInputAttributes;
                objRequest.sessionChangeRequest = oSessionChangeRequest;
                log.InfoFormat("[Parametros]: searcher :{0},sNum :{1}", ConfigurationManager.AppSettings["searcher"], sNum);
                objResponse = oOCC.contractsSearch(objRequest);

                if (objResponse.contracts != null)
                {
                    oCursor = objResponse.contracts[0];
                    cuenta = oCursor.csIdPub;//CUSTNUM
                    cContr = oCursor.coIdPub;//CONTR0000 
                    

                }

               

            }
            catch (Exception ex)
            {
                Respuesta = "0";
                Resultado_operacion = "Error de anulaciòn.";
                log.ErrorFormat("Error [AnulaOccsMasivas]: {0} ", ex.Message);
            }
            finally
            {

                log.Info("Fin");
            }

        }
    }

}
