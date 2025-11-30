using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using log4net;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using Claro.SIOP.Entidades.CreacionOCCs;
using System.Configuration;
using System.Threading.Tasks;

namespace Claro.SIOP.Negocios
{

    public class clbcCreacionOCC
    {
        public cldalCreacionOCCs vldalc;
        private static readonly ILog log = LogManager.GetLogger(typeof(clbcCreacionOCC));
        public void InsertaCabecera(ref clbeCreacionOCCCab cabOCC, ref string mensaje)
        {

            try
            {

                vldalc = new cldalCreacionOCCs();
                vldalc.InsertaCabecera(ref cabOCC, ref mensaje);

            }
            catch (Exception ex)
            {
                log.Error(ex.Message.ToString());
            }

        }
        public void InsertaDetalle(ref List<clbeOCC> OCCs, int idProceso, ref string mensaje)
        {

            try
            {

                vldalc = new cldalCreacionOCCs();
                int correctos = 0;
                for (int i = 0; i < OCCs.Count; i++)
                {
                    clbeOCC occ = new clbeOCC();
                    occ = OCCs[i];
                    clbeCreacionOCCDet oDetalle = new clbeCreacionOCCDet();
                    oDetalle.occcn_id = idProceso;
                    oDetalle.trama = occ.trama;
                    oDetalle.cuenta = occ.Cuenta;
                    oDetalle.cod_bscs7 = Convert.ToInt32(ConfigurationManager.AppSettings["cod_bscs7_OCC"]);
                    oDetalle.cod_bscs9 = Convert.ToInt32(ConfigurationManager.AppSettings["cod_bscs9_OCC"]);
                    oDetalle.fecha_carga = occ.Fecha_proceso;
                    oDetalle.periodo = occ.Periodo;
                    oDetalle.monto = Convert.ToDecimal(occ.Importe);
                    oDetalle.comentario = occ.Comentario;
                    oDetalle.estado = Convert.ToInt32(ConfigurationManager.AppSettings["cod_estado_reg_OCC"]);
                    oDetalle.usuario_registro = occ.Usuario;

                    vldalc.InsertaDetalle(oDetalle, idProceso, ref mensaje);
                    if (mensaje == "0") //Registros OK, Respuesta devuelta por Base de datos
                    {
                        correctos = correctos + 1;
                    }

                }
                mensaje = "Se han procesado " + correctos + " registros de manera existosa de " + OCCs.Count + " posibles. ";

            }
            catch (Exception ex)
            {
                log.Error(ex.Message.ToString());
            }

        }
        public Task InsertarOCCs(int idProceso, string mensaje)
        {
            return new Task(()=>
        {
            try
            {

                vldalc = new cldalCreacionOCCs();
                //int correctos = 0;                
                int iNumRej = 0;
                int iNumAce = 0;
                //OBTIENE OCCs A PROCESAR
                List<clbeCreacionOCCDet> OCCs = vldalc.get_occs(idProceso);
                //Delete Rechazos
                vldalc.delete_rechazos("OCC");
                //INICIO RECORRIDO DE INSERCION DE OCCs
                for (int i = 0; i < OCCs.Count; i++)
                {

                    clbeCreacionOCCDet occ = new clbeCreacionOCCDet();
                    occ = OCCs[i];
                    clbcValidaCuentaMigradaOCC obj = new clbcValidaCuentaMigradaOCC();
                    clbcContractSearch objContract = new clbcContractSearch();
                    string cuenta = string.Empty;
                        string sNum = string.Empty;
                        string scoId = string.Empty;
                    string flag = string.Empty;
                    string criterio = ConfigurationManager.AppSettings["bsqa_por_custcode_occ"];
                    string msj = string.Empty;
                        //string strTipoConsulta, string strValorConsulta, ref string strNum, ref string strcodCuenta, ref string strstrcoId, ref string strResponseCode, ref string strResponseMsg
                        obj.ConsultaCuenta(criterio, occ.cuenta, ref sNum, ref cuenta, ref scoId, ref flag, ref msj);

                    if (flag == "1")
                    {
                            string crit = ConfigurationManager.AppSettings["bsqa_por_tel_occ"];
                            objContract.ContractSearch(sNum, ref cuenta, ref scoId, ref flag, ref msj);

                        //int iCodCliCBIO = vldalc.get_CodCli(occ.cuenta);
                        clbcInsertaOCCCBIO objCBIO = new clbcInsertaOCCCBIO();
                        clbeOCC objeto = new clbeOCC();
                        objeto.Fecha_validez = occ.fecha_carga;
                        objeto.Cod_Registro = occ.cod_bscs9;
                        objeto.Importe = Convert.ToString(occ.monto);
                        objeto.Comentario = occ.comentario;
                        objeto.coIdPub = scoId;

                            string origenBSCSIX = ConfigurationManager.AppSettings["origenBSCSIX"];

                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCSIX", "objeto.Fecha_validez", objeto.Fecha_validez));
                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCSIX", "objeto.Cod_Registro", objeto.Cod_Registro));
                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCSIX", "objeto.Importe", objeto.Importe));
                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCSIX", "objeto.Comentario", objeto.Comentario));
                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCSIX", "objeto.coIdPub", objeto.coIdPub));
                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCSIX", "cuenta", cuenta));

                            objCBIO.InsertaOCCCBIO(ref objeto, cuenta);
                        if (objeto.Respuesta != 1)
                        {
                            string sDesRech = String.Empty;                            
                                sDesRech = "Error en el registro de OCC en BSCSIX";

                                log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCSIX", "sDesRech", sDesRech));

                            iNumRej = iNumRej + 1;
                            int estadoError = Convert.ToInt32(ConfigurationManager.AppSettings["estadoError_Reg_OCC"]);
                            vldalc.insert_rechazos("OCC", iNumRej, occ.trama, sDesRech);
                                vldalc.update_estado_occ(occ.id_detalle, estadoError, sDesRech, occ.usuario_registro, origenBSCSIX);

                        }
                        else
                        {
                            iNumAce = iNumAce + 1;
                            int estadoExito = Convert.ToInt32(ConfigurationManager.AppSettings["estadoExito_Reg_OCC"]);
                            string sDesRechExito = ConfigurationManager.AppSettings["Descp_Exito_Reg_OCC"];
                                vldalc.update_estado_occ(occ.id_detalle, estadoExito, sDesRechExito, occ.usuario_registro, origenBSCSIX);
                        }
                    }
                        else
                        {
                        //INICIA AS IS
                        int iCodCli = vldalc.get_CodCli(occ.cuenta);
                        occ.custumerId = iCodCli;
                            string origenBSCS7 = ConfigurationManager.AppSettings["origenBSCS7"];
                        occ.usuario_actualizacion = occ.usuario_registro;
                        //INICIO Inserta OCC


                        log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "occ.custumerId", occ.custumerId));
                        log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "occ.cod_bscs7", occ.cod_bscs7));
                        log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "occ.fecha_carga", occ.fecha_carga));
                        log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "occ.periodo", occ.periodo));
                        log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "occ.monto", occ.monto));
                        log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "occ.comentario", occ.comentario));
              
                        int iResult = vldalc.InsertarOCC(ref occ, ref mensaje);
                        //FIN Inserta OCC
                        if (iResult < 0)
                        {
                            string sDesRech = String.Empty;

                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "iResult", iResult));
                            switch (iResult)
                            {

                                case -1: //Cliente No Existe
                                    sDesRech = "Cliente No Existe en BSCS7";
                                    break;
                                case -2: //OCC no existe para la fecha de registro
                                    sDesRech = "OCC no existe para la fecha de registro en BSCS7";
                                    break;
                                case -3: //No se pudo insertar la OCC en la tabla fees
                                    sDesRech = "No se pudo insertar OCCs BSCS7";
                                    break;
                                case -4: //Error Oracle
                                    sDesRech = "Error de Base de Datos BSCS7";
                                    break;
                                case -9: //No se pudo ejecutar el procedimiento de OCCs
                                    sDesRech = "No se pudo insertar OCCs BSCS7";
                                    break;
                            }

                            log.Info(String.Format("[{0}]-[{1}][{2}]", "Creacion OCCs BSCS7", "sDesRech", sDesRech));

                            iNumRej = iNumRej + 1;
                            int estadoError = Convert.ToInt32(ConfigurationManager.AppSettings["estadoError_Reg_OCC"]);
                            vldalc.insert_rechazos("OCC", iNumRej, occ.trama, sDesRech);
                                vldalc.update_estado_occ(occ.id_detalle, estadoError, sDesRech, occ.usuario_registro, origenBSCS7);

                        }
                        else
                        {

                            iNumAce = iNumAce + 1;
                            int estadoExito = Convert.ToInt32(ConfigurationManager.AppSettings["estadoExito_Reg_OCC"]);
                            string sDesRechExito = ConfigurationManager.AppSettings["Descp_Exito_Reg_OCC"];
                                vldalc.update_estado_occ(occ.id_detalle, estadoExito, sDesRechExito, occ.usuario_registro, origenBSCS7);
                        }
                    
                    }
                }
                mensaje = "Se han procesado " + iNumAce + " registros de manera existosa de " + OCCs.Count + " posibles. ";

            }
            catch (Exception ex)
            {
                log.Error(ex.Message.ToString());
            }
            });

        }

        public List<clbeCreacionOCCCab> ObtenerProcesosOCCs(int? idProceso, string tipoOcc, DateTime? fechaDesde, DateTime? fechaHasta, ref string codError, ref string mensaje)
        {
            try
            {
                return new cldalCreacionOCCs().ObtenerProcesosOCCs(idProceso, tipoOcc, fechaDesde, fechaHasta, ref codError, ref mensaje);
            }
            catch (Exception ex)
            {
                codError = "-1";
                mensaje = ex.Message.ToString();
                log.Error(mensaje);
                return null;
            }
        }

        public List<clbeCreacionOCCDet> ObtenerOCCs(int idProceso)
        {
            try
            {
                return new cldalCreacionOCCs().get_occs(idProceso);
            }
            catch (Exception ex)
            {                
                log.Error(ex.Message.ToString());
                return null;
            }
        }

    }
}