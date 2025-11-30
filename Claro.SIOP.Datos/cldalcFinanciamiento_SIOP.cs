using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.DAAB;
using System.Data;
using log4net;
using Claro.SIOP.Entidades;
using Claro.SIOP.Common;

namespace Claro.SIOP.Datos
{
    public class cldalcFinanciamiento_SIOP : IDisposable
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(cldalcMontoAjuste));

        #region SIOPDB
        //RF1-RF2
        public bool FINANSU_ANULA_FINAN_SIOP(string PI_FINAN_ID,
                                             string PI_CODI_CLI,
                                             string PI_ESTADO,
                                             string PI_COMENTARIO_ANUL,
                                             string PI_USUA_ANUL,
                                             string PI_TIPO_ANUL,
                                             out int PO_CANT_ANUL,
                                             out int PO_CODIGO_RESP,
                                             out string PO_MENS_RESP)
        {
            bool retorno = false;
            PO_CODIGO_RESP = 0;
            PO_MENS_RESP = string.Empty;
            PO_CANT_ANUL = 0;

            try
            {

                logger.Info("Iniciando Método FINANSU_ANULA_FINAN_SIOP - Clase cldalcFinanciamiento_SIOP");
                logger.Info("---------------------------------------------------------");

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FINAN_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_CODI_CLI" ,DbType.String ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_ESTADO" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_COMENTARIO_ANUL" ,DbType.String, 500 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_USUA_ANUL" ,DbType.String, 40 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_TIPO_ANUL" ,DbType.String, 20 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("PO_CANT_ANUL" ,DbType.Int32, ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = PI_FINAN_ID;
                arrParam[1].Value = PI_CODI_CLI;
                arrParam[2].Value = PI_ESTADO;
                arrParam[3].Value = PI_COMENTARIO_ANUL;
                arrParam[4].Value = PI_USUA_ANUL;
                arrParam[5].Value = PI_TIPO_ANUL;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".FINANSU_ANULA_FINAN_SIOP";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PI_FINAN_ID    : " + PI_FINAN_ID);
                logger.Info("INPUT - PI_CODI_CLI   : " + PI_CODI_CLI);
                logger.Info("INPUT - PI_ESTADO   : " + PI_ESTADO);
                logger.Info("INPUT - PI_COMENTARIO_ANUL    : " + PI_COMENTARIO_ANUL);
                logger.Info("INPUT - PI_USUA_ANUL   : " + PI_USUA_ANUL);
                logger.Info("INPUT - PI_TIPO_ANUL   : " + PI_TIPO_ANUL);
                
                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _can_anula = obRequest.Parameters[6];
                PO_CANT_ANUL = Funciones.CheckInt(_can_anula.Value);

                dynamic _cod_respuesta = obRequest.Parameters[7];
                PO_CODIGO_RESP = Funciones.CheckInt(_cod_respuesta.Value);

                dynamic _mensaje = obRequest.Parameters[8];
                PO_MENS_RESP = Funciones.CheckStr(_mensaje.Value);

                logger.Info("----------------------------------------------------------------------------");
                logger.Info("OUTPUT - PO_CANT_ANUL   : " + PO_CANT_ANUL);
                logger.Info("OUTPUT - PO_CODIGO_RESP   : " + PO_CODIGO_RESP);
                logger.Info("OUTPUT - PO_MENS_RESP   : " + PO_MENS_RESP);
                logger.Info("----------------------------------------------------------------------------");

                retorno = true;

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSU_ANULA_FINAN_SIOP";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return retorno;

        }

        public bool FINANSU_ACTUALIZA_CUOTAS_FIN(string PI_FINAN_ID,
                                                 string CUOTA_KEY,
                                                 string PI_ESTADO,
                                                 out int PO_CODIGO_RESP,
                                                 out string PO_MENS_RESP)
        {
            bool retorno = false;
            PO_CODIGO_RESP = 0;
            PO_MENS_RESP = string.Empty;

            try
            {

                logger.Info("Iniciando Método FINANSU_ACTUALIZA_CUOTAS_FIN - Clase cldalcFinanciamiento_SIOP");
                logger.Info("---------------------------------------------------------");

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FINAN_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("CUOTA_KEY" , DbType.Int32, ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_ESTADO" ,DbType.String, 25 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("PO_CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = PI_FINAN_ID;
                arrParam[1].Value = CUOTA_KEY;
                arrParam[2].Value = PI_ESTADO;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".FINANSU_ACTUALIZA_CUOTAS_FIN";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PI_FINAN_ID    : " + PI_FINAN_ID);
                logger.Info("INPUT - CUOTA_KEY    : " + CUOTA_KEY);
                logger.Info("INPUT - PI_ESTADO   : " + PI_ESTADO);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cod_respuesta = obRequest.Parameters[3];
                PO_CODIGO_RESP = _cod_respuesta.Value;

                dynamic _mensaje = obRequest.Parameters[4];
                PO_MENS_RESP = _mensaje.Value;

                logger.Info("----------------------------------------------------------------------------");
                logger.Info("OUTPUT - PO_CODIGO_RESP   : " + PO_CODIGO_RESP);
                logger.Info("OUTPUT - PO_MENS_RESP   : " + PO_MENS_RESP);
                logger.Info("----------------------------------------------------------------------------");

                retorno = true;

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSU_ACTUALIZA_CUOTAS_FIN";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return retorno;

        }

        public List<clbeFinanCuota> FINANSS_LISTA_CUOTAS(string PI_FINAN_ID,
                                                         out int PO_CODIGO_RESP,
                                                         out string PO_MENS_RESP)
        {
            List<clbeFinanCuota> oLista = new List<clbeFinanCuota>();
            PO_CODIGO_RESP = 0;
            PO_MENS_RESP = string.Empty;

            try
            {

                logger.Info("Iniciando Método FINANSS_LISTA_CUOTAS - Clase cldalcFinanciamiento_SIOP");
                logger.Info("---------------------------------------------------------");

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_FINAN_ID" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PO_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output),

                                                    new DAABRequest.Parameter("PO_CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = PI_FINAN_ID;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".FINANSS_LISTA_CUOTAS";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PI_FINAN_ID    : " + PI_FINAN_ID);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    dynamic _cod_respuesta = obRequest.Parameters[2];
                    PO_CODIGO_RESP = _cod_respuesta.Value;

                    dynamic _mensaje = obRequest.Parameters[3];
                    PO_MENS_RESP = _mensaje.Value;

                    logger.Info("----------------------------------------------------------------------------");
                    logger.Info("OUTPUT - PO_CODIGO_RESP   : " + PO_CODIGO_RESP);
                    logger.Info("OUTPUT - PO_MENS_RESP   : " + PO_MENS_RESP);
                    logger.Info("----------------------------------------------------------------------------");

                    int SIOPTN_NRO_CUO = dr.GetOrdinal("SIOPTN_NRO_CUO");
                    int SIOPTV_NRO_DOC = dr.GetOrdinal("SIOPTV_NRO_DOC");
                    int SIOPTN_MONT_CUO = dr.GetOrdinal("SIOPTN_MONT_CUO");
                    int SIOPTD_FEC_EMI = dr.GetOrdinal("SIOPTD_FEC_EMI");
                    int SIOPTD_FEC_VEN = dr.GetOrdinal("SIOPTD_FEC_VEN");
                    int SIOPTD_FEC_PAG = dr.GetOrdinal("SIOPTD_FEC_PAG");
                    int SIOPTV_ESTADO = dr.GetOrdinal("SIOPTV_ESTADO");
                    int SIOPTN_CTC_ID = dr.GetOrdinal("SIOPTN_CTC_ID");
                    int SIOPTN_KEY = dr.GetOrdinal("SIOPTN_KEY");

                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);

                        clbeFinanCuota oCuota = new clbeFinanCuota();

                        oCuota.SIOPTN_NRO_CUO = Funciones.CheckInt(dr.GetValue(SIOPTN_NRO_CUO).ToString());
                        oCuota.SIOPTV_NRO_DOC = Funciones.CheckStr(dr.GetValue(SIOPTV_NRO_DOC).ToString());
                        oCuota.SIOPTN_MONT_CUO = Funciones.CheckDbl(dr.GetValue(SIOPTN_MONT_CUO).ToString());
                        oCuota.SIOPTD_FEC_EMI = Funciones.CheckStr(dr.GetValue(SIOPTD_FEC_EMI).ToString());
                        oCuota.SIOPTD_FEC_VEN = Funciones.CheckStr(dr.GetValue(SIOPTD_FEC_VEN).ToString());
                        oCuota.SIOPTD_FEC_PAG = Funciones.CheckStr(dr.GetValue(SIOPTD_FEC_PAG).ToString());
                        oCuota.SIOPTV_ESTADO = Funciones.CheckStr(dr.GetValue(SIOPTV_ESTADO).ToString());
                        oCuota.SIOPTN_CTC_ID = Funciones.CheckInt(dr.GetValue(SIOPTN_CTC_ID).ToString());
                        oCuota.SIOPTN_KEY = Funciones.CheckInt(dr.GetValue(SIOPTN_KEY).ToString());

                        oLista.Add(oCuota);
                    }
                    dr.Close();
                }

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSS_LISTA_CUOTAS";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return oLista;

        }

        //RF2
        public List<clbeFinanciamientoSIOP> FINANSS_LISTA_FINAN_SIOP(int PI_DATO,
                                                                     string PI_VALOR,
                                                                     out int PO_CODIGO_RESP,
                                                                     out string PO_MENS_RESP)
        {
            List<clbeFinanciamientoSIOP> oLista = new List<clbeFinanciamientoSIOP>();
            PO_CODIGO_RESP = 0;
            PO_MENS_RESP = string.Empty;

            try
            {

                logger.Info("Iniciando Método FINANSS_LISTA_FINAN_SIOP - Clase cldalcFinanciamiento_SIOP");
                logger.Info("---------------------------------------------------------");

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_DATO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PI_VALOR" ,DbType.String, 20 ,ParameterDirection.Input),
                                                    
                                                    new DAABRequest.Parameter("PO_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = PI_DATO;
                arrParam[1].Value = PI_VALOR;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".FINANSS_LISTA_FINAN_SIOP";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PI_DATO    : " + PI_DATO);
                logger.Info("INPUT - PI_VALOR    : " + PI_VALOR);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    dynamic _cod_respuesta = obRequest.Parameters[3];
                    PO_CODIGO_RESP = _cod_respuesta.Value;

                    dynamic _mensaje = obRequest.Parameters[4];
                    PO_MENS_RESP = _mensaje.Value;

                    logger.Info("----------------------------------------------------------------------------");
                    logger.Info("OUTPUT - PO_CODIGO_RESP   : " + PO_CODIGO_RESP);
                    logger.Info("OUTPUT - PO_MENS_RESP   : " + PO_MENS_RESP);
                    logger.Info("----------------------------------------------------------------------------");

                    int SIOPTV_NUME_DOC = dr.GetOrdinal("SIOPTV_NUME_DOC");
                    int SIOPTV_CODI_CLI = dr.GetOrdinal("SIOPTV_CODI_CLI");
                    int SIOPTN_FINAN_ID = dr.GetOrdinal("SIOPTN_FINAN_ID");
                    int SIOPTD_FECH_REG = dr.GetOrdinal("SIOPTD_FECH_REG");
                    int SIOPTV_ESTA_FIN = dr.GetOrdinal("SIOPTV_ESTA_FIN");

                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];

                    while (dr.Read())
                    {
                        dr.GetValues(oValues);

                        clbeFinanciamientoSIOP oCuota = new clbeFinanciamientoSIOP();

                        oCuota.SIOPTV_NUME_DOC = Funciones.CheckStr(dr.GetValue(SIOPTV_NUME_DOC).ToString());
                        oCuota.SIOPTV_CODI_CLI = Funciones.CheckStr(dr.GetValue(SIOPTV_CODI_CLI).ToString());
                        oCuota.SIOPTN_FINAN_ID = Funciones.CheckInt(dr.GetValue(SIOPTN_FINAN_ID).ToString());
                        oCuota.SIOPTD_FECH_REG = Funciones.CheckStr(dr.GetValue(SIOPTD_FECH_REG).ToString());
                        oCuota.SIOPTV_ESTA_FIN = Funciones.CheckStr(dr.GetValue(SIOPTV_ESTA_FIN).ToString());
                        oLista.Add(oCuota);
                    }
                    dr.Close();
                }

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSS_LISTA_FINAN_SIOP";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return oLista;

        }
        //RF2
        public clbeFinanciamientoSIOPDet FINANSS_BUSCA_FINAN_SIOP(int PI_IDFINANCIAMIENTO,
                                                                  out int PO_CODIGO_RESP,
                                                                  out string PO_MENS_RESP)
        {
            clbeFinanciamientoSIOPDet objSiop = null;
            PO_CODIGO_RESP = 0;
            PO_MENS_RESP = string.Empty;

            try
            {

                logger.Info("Iniciando Método FINANSS_BUSCA_FINAN_SIOP - Clase cldalcFinanciamiento_SIOP");
                logger.Info("---------------------------------------------------------");

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDFINANCIAMIENTO" ,DbType.Int32 ,ParameterDirection.Input),
                                                    
                                                    new DAABRequest.Parameter("PO_CUR_SALIDA" ,DbType.Object,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = PI_IDFINANCIAMIENTO;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".FINANSS_BUSCA_FINAN_SIOP";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PI_IDFINANCIAMIENTO    : " + PI_IDFINANCIAMIENTO);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    dynamic _cod_respuesta = obRequest.Parameters[2];
                    PO_CODIGO_RESP = _cod_respuesta.Value;

                    dynamic _mensaje = obRequest.Parameters[3];
                    PO_MENS_RESP = _mensaje.Value;

                    logger.Info("----------------------------------------------------------------------------");
                    logger.Info("OUTPUT - PO_CODIGO_RESP   : " + PO_CODIGO_RESP);
                    logger.Info("OUTPUT - PO_MENS_RESP   : " + PO_MENS_RESP);
                    logger.Info("----------------------------------------------------------------------------");

                    int SIOPTN_FINAN_ID = dr.GetOrdinal("SIOPTN_FINAN_ID");
                    int SIOPTV_CLIENTE = dr.GetOrdinal("SIOPTV_CLIENTE");
                    int SIOPTV_NUME_DOC = dr.GetOrdinal("SIOPTV_NUME_DOC");
                    int SIOPTD_FECH_REG = dr.GetOrdinal("SIOPTD_FECH_REG");

                    int FECHA_EMISION = dr.GetOrdinal("FECHA_EMISION");
                    int IMPORTE_FINANCIADO = dr.GetOrdinal("IMPORTE_FINANCIADO");
                    int IMPORTE_CUOTAINICIAL = dr.GetOrdinal("IMPORTE_CUOTAINICIAL");
                    int TOTAL_CUOTAS = dr.GetOrdinal("TOTAL_CUOTAS");
                    int IMPORTE_CUOTA = dr.GetOrdinal("IMPORTE_CUOTA");
                    int NRO_CUOTADESBLOQUEO = dr.GetOrdinal("NRO_CUOTADESBLOQUEO");
                    int COD_EMPLEADO = dr.GetOrdinal("COD_EMPLEADO");
                    int SIOPTV_ESTA_FIN = dr.GetOrdinal("SIOPTV_ESTA_FIN");
                    int CANT_ANULACIONES = dr.GetOrdinal("CANT_ANULACIONES");
                    int SIOPTV_COMENTARIO_ANUL = dr.GetOrdinal("SIOPTV_COMENTARIO_ANUL");
                    int SIOPTV_CODI_CLI = dr.GetOrdinal("SIOPTV_CODI_CLI"); 

                    int oColCount = dr.FieldCount;

                    object[] oValues = new object[oColCount];

                    if (dr.Read())
                    {
                        dr.GetValues(oValues);

                        objSiop = new clbeFinanciamientoSIOPDet();

                        objSiop.SIOPTN_FINAN_ID = Funciones.CheckInt(dr.GetValue(SIOPTN_FINAN_ID).ToString());
                        objSiop.SIOPTV_CLIENTE = Funciones.CheckStr(dr.GetValue(SIOPTV_CLIENTE).ToString());
                        objSiop.SIOPTV_NUME_DOC = Funciones.CheckStr(dr.GetValue(SIOPTV_NUME_DOC).ToString());
                        objSiop.SIOPTD_FECH_REG = Funciones.CheckStr(dr.GetValue(SIOPTD_FECH_REG).ToString());

                        objSiop.FECHA_EMISION = Funciones.CheckStr(dr.GetValue(FECHA_EMISION).ToString());
                        objSiop.IMPORTE_FINANCIADO = Funciones.CheckDbl(dr.GetValue(IMPORTE_FINANCIADO).ToString());
                        objSiop.IMPORTE_CUOTAINICIAL = Funciones.CheckDbl(dr.GetValue(IMPORTE_CUOTAINICIAL).ToString());
                        objSiop.TOTAL_CUOTAS = Funciones.CheckStr(dr.GetValue(TOTAL_CUOTAS).ToString());
                        objSiop.IMPORTE_CUOTA = Funciones.CheckDbl(dr.GetValue(IMPORTE_CUOTA).ToString());
                        objSiop.NRO_CUOTADESBLOQUEO = Funciones.CheckStr(dr.GetValue(NRO_CUOTADESBLOQUEO).ToString());
                        objSiop.COD_EMPLEADO = Funciones.CheckStr(dr.GetValue(COD_EMPLEADO).ToString());

                        objSiop.SIOPTV_COMENTARIO_ANUL = Funciones.CheckStr(dr.GetValue(SIOPTV_COMENTARIO_ANUL).ToString());
                        objSiop.SIOPTV_ESTA_FIN = Funciones.CheckStr(dr.GetValue(SIOPTV_ESTA_FIN).ToString());
                        objSiop.CANT_ANULACIONES = Funciones.CheckInt(dr.GetValue(CANT_ANULACIONES).ToString());
                        objSiop.SIOPTV_CODI_CLI = Funciones.CheckStr(dr.GetValue(SIOPTV_CODI_CLI).ToString());

                    }
                    dr.Close();
                }

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSS_BUSCA_FINAN_SIOP";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return objSiop;

        }

        public bool FINANSS_LISTA_AJUSTES_FIN(string PI_IDFINANCIAMIENTO,
                                              out string PO_AJUSTES,
                                              out int PO_CODIGO_RESP,
                                              out string PO_MENS_RESP)
        {
            bool retorno = false;
            PO_AJUSTES = string.Empty;
            PO_CODIGO_RESP = 0;
            PO_MENS_RESP = string.Empty;

            try
            {

                logger.Info("Iniciando Método FINANSS_LISTA_AJUSTES_FIN - Clase cldalcFinanciamiento_SIOP");
                logger.Info("---------------------------------------------------------");

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_IDFINANCIAMIENTO" ,DbType.Int32 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("PO_AJUSTES" , DbType.String, 10000, ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = PI_IDFINANCIAMIENTO;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".FINANSS_LISTA_AJUSTES_FIN";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PI_IDFINANCIAMIENTO    : " + PI_IDFINANCIAMIENTO);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cadena_ajuste = obRequest.Parameters[1];
                PO_AJUSTES = Funciones.CheckStr(_cadena_ajuste.Value);

                dynamic _cod_respuesta = obRequest.Parameters[2];
                PO_CODIGO_RESP = Funciones.CheckInt(_cod_respuesta.Value);

                dynamic _mensaje = obRequest.Parameters[3];
                PO_MENS_RESP = Funciones.CheckStr(_mensaje.Value);

                logger.Info("----------------------------------------------------------------------------");
                logger.Info("OUTPUT - PO_AJUSTES   : " + PO_AJUSTES);
                logger.Info("OUTPUT - PO_CODIGO_RESP   : " + PO_CODIGO_RESP);
                logger.Info("OUTPUT - PO_MENS_RESP   : " + PO_MENS_RESP);
                logger.Info("----------------------------------------------------------------------------");

                retorno = true;

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSS_LISTA_AJUSTES_FIN";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return retorno;

        }

        public bool FINANSS_BUSCA_CUSTOMER_FIN(string PI_CUSTOMERID,
                                               out int PO_CANT_ANUL,
                                               out int PO_CODIGO_RESP,
                                               out string PO_MENS_RESP)
        {
            bool retorno = false;
            PO_CANT_ANUL = 0;
            PO_CODIGO_RESP = 0;
            PO_MENS_RESP = string.Empty;

            try
            {

                logger.Info("Iniciando Método FINANSS_BUSCA_CUSTOMER_FIN - Clase cldalcFinanciamiento_SIOP");
                logger.Info("---------------------------------------------------------");

                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PI_CUSTOMERID" ,DbType.Int32 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("PO_CANT_ANUL" , DbType.String, 10000, ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_CODIGO_RESP" ,DbType.Int32 ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("PO_MENS_RESP" ,DbType.String ,ParameterDirection.Output)
												   };

                arrParam[0].Value = PI_CUSTOMERID;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_FINAN_OAC + ".FINANSS_BUSCA_CUSTOMER_FIN";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PI_CUSTOMERID    : " + PI_CUSTOMERID);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cadena_CantAnul = obRequest.Parameters[1];
                PO_CANT_ANUL = Funciones.CheckInt(_cadena_CantAnul.Value);

                dynamic _cod_respuesta = obRequest.Parameters[2];
                PO_CODIGO_RESP = Funciones.CheckInt(_cod_respuesta.Value);

                dynamic _mensaje = obRequest.Parameters[3];
                PO_MENS_RESP = Funciones.CheckStr(_mensaje.Value);

                logger.Info("----------------------------------------------------------------------------");
                logger.Info("OUTPUT - PO_CANT_ANUL   : " + PO_CANT_ANUL);
                logger.Info("OUTPUT - PO_CODIGO_RESP   : " + PO_CODIGO_RESP);
                logger.Info("OUTPUT - PO_MENS_RESP   : " + PO_MENS_RESP);
                logger.Info("----------------------------------------------------------------------------");

                retorno = true;

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSS_BUSCA_CUSTOMER_FIN";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return retorno;

        }

        #endregion

        #region OAC

        public bool FINANSS_VERIFICA_ESTADO_CUOTA(string PV_CUSTOMER_ID,
                                                  string PV_NRO_DOC,
                                                  out string XV_ESTADO_FIN,
                                                  out string XV_STATUS,
                                                  out string XV_MESSAGE)
        {
            bool proceso = false;
            XV_ESTADO_FIN = string.Empty;
            XV_STATUS = string.Empty;
            XV_MESSAGE = string.Empty;
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PV_CUSTOMER_ID" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PV_NRO_DOC" ,DbType.String, 25 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("XV_ESTADO_FIN" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("XV_STATUS" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("XV_MESSAGE" ,DbType.String ,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = PV_CUSTOMER_ID;
                arrParam[1].Value = PV_NRO_DOC;

                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_FINAN_SIOP_OAC + ".FINANSS_VERIFICA_ESTADO_CUOTA";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PV_CUSTOMER_ID    : " + PV_CUSTOMER_ID);
                logger.Info("INPUT - PV_NRO_DOC   : " + PV_NRO_DOC);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _estado = obRequest.Parameters[2];
                XV_ESTADO_FIN = Funciones.CheckStr(_estado.Value);

                dynamic _cod_respuesta = obRequest.Parameters[3];
                XV_STATUS = Funciones.CheckStr(_cod_respuesta.Value);

                dynamic _mensaje = obRequest.Parameters[4];
                XV_MESSAGE = Funciones.CheckStr(_mensaje.Value);

                logger.Info("----------------------------------------------------------------------------");
                logger.Info("OUTPUT - XV_ESTADO_FIN   : " + XV_ESTADO_FIN);
                logger.Info("OUTPUT - XV_STATUS   : " + XV_STATUS);
                logger.Info("OUTPUT - XV_MESSAGE   : " + XV_MESSAGE);
                logger.Info("----------------------------------------------------------------------------");

                proceso = true;


            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSS_VERIFICA_ESTADO_CUOTA";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return proceso;
        }
        //RF1-RF4
        public bool FINANSU_ANULA_FINAN_OAC(string PV_CUSTOMER_ID,
                                            string PV_ID_FIN,
                                            string PV_ADJ_FIN,
                                            out string XV_STATUS,
                                            out string XV_MESSAGE)
        {
            bool proceso = false;
            XV_STATUS = string.Empty;
            XV_MESSAGE = string.Empty;
            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("PV_CUSTOMER_ID" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PV_ID_FIN" ,DbType.String, 25 ,ParameterDirection.Input),
                                                    new DAABRequest.Parameter("PV_ADJ_FIN" ,DbType.String, 1000 ,ParameterDirection.Input),

                                                    new DAABRequest.Parameter("XV_STATUS" ,DbType.String ,ParameterDirection.Output),
                                                    new DAABRequest.Parameter("XV_MESSAGE" ,DbType.String ,ParameterDirection.Output)
                                                   };
                arrParam[0].Value = PV_CUSTOMER_ID;
                arrParam[1].Value = PV_ID_FIN;
                arrParam[2].Value = PV_ADJ_FIN;

                cldalcOACDatos obj = new cldalcOACDatos(cldalcOAC.BD_OAC);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcOAC.PKG_FINAN_SIOP_OAC + ".FINANSU_ANULA_FINAN_OAC";
                obRequest.Parameters.AddRange(arrParam);

                logger.Info("------------------   PARAMETROS DE ENTRADA    -------------------");
                logger.Info("COMMAND    : " + obRequest.Command);
                logger.Info("INPUT - PV_CUSTOMER_ID    : " + PV_CUSTOMER_ID);
                logger.Info("INPUT - PV_ID_FIN   : " + PV_ID_FIN);
                logger.Info("INPUT - PV_ADJ_FIN   : " + PV_ADJ_FIN);

                obRequest.Factory.ExecuteNonQuery(ref obRequest);

                dynamic _cod_respuesta = obRequest.Parameters[3];
               // if (_cod_respuesta == System.DBNull.Value)
                    XV_STATUS = Funciones.CheckStr(_cod_respuesta.Value);

                dynamic _mensaje = obRequest.Parameters[4];
               // if (_mensaje == System.DBNull.Value)
                    XV_MESSAGE = Funciones.CheckStr(_mensaje.Value);

                logger.Info("----------------------------------------------------------------------------");
                logger.Info("OUTPUT - XV_STATUS   : " + XV_STATUS);
                logger.Info("OUTPUT - XV_MESSAGE   : " + XV_MESSAGE);
                logger.Info("----------------------------------------------------------------------------");

                proceso = true;

            }
            catch (Exception ex)
            {
                string ubicacion = "cldalcFinanciamiento_SIOP - FINANSU_ANULA_FINAN_OAC";
                logger.Error(ubicacion + " | " + ex.Message.ToString());
            }

            return proceso;
        }



        #endregion

        public void Dispose()
        {
            throw new NotImplementedException();
        }


    }
}
