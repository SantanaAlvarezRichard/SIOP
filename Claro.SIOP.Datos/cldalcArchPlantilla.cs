using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;

namespace Claro.SIOP.Datos
{
    public class cldalcArchPlantilla
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeArchPlantilla> BusquedaCabArchivo(clbeArchPlantilla s)
        {
            List<clbeArchPlantilla> listado = new List<clbeArchPlantilla>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_NOMARCHIVO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_TIPOARCHIVO", DbType.String, ParameterDirection.Input),

                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pCabArchivoID;
                arrParam[1].Value = s.pNombreArchivo;
                arrParam[2].Value = s.pFlgTipoEstructura;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_ARCHPLANTILLA";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeArchPlantilla ss = new clbeArchPlantilla();

                        ss.pCabArchivoID = Funciones.CheckStr(dr[0]);
                        ss.pIdEntidad = Funciones.CheckStr(dr[1]);
                        ss.pDescripEntidad = Funciones.CheckStr(dr[2]);
                        ss.pNombreArchivo = Funciones.CheckStr(dr[3]);
                        ss.pRuta = Funciones.CheckStr(dr[4]);
                        ss.pExtension = Funciones.CheckStr(dr[5]);
                        ss.pFormatoFec = Funciones.CheckStr(dr[6]);
                        ss.pTipMon = Funciones.CheckStr(dr[7]);
                        ss.pFlgidt = Funciones.CheckStr(dr[8]);
                        ss.pFlgDet = Funciones.CheckStr(dr[9]);
                        ss.pLDet = Funciones.CheckStr(dr[10]);
                        ss.pFormatoFecReg = Funciones.CheckStr(dr[11]);
                        ss.pFlagHora = Funciones.CheckStr(dr[12]);
                        ss.pFlagFechaCab = Funciones.CheckStr(dr[13]);
                        ss.pFlgTipoEstructura = Funciones.CheckStr(dr[14]);
                        ss.pCtaCorr = Funciones.CheckStr(dr[15]);
                        ss.pSeparadorDec = Funciones.CheckStr(dr[16]);
                        ss.pCantidadDec = Funciones.CheckStr(dr[17]);
                        ss.pCodSrvWstmx = Funciones.CheckStr(dr[18]);
                        ss.pCampoComparador = Funciones.CheckStr(dr[19]);
                        ss.pRutaWindows = Funciones.CheckStr(dr[20]);
                        ss.pEstado = Funciones.CheckInt(dr[21]);                        
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[22]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[22])); }
                        ss.pUsuarioMod = Funciones.CheckStr(dr[23]);
                        ss.pFechaCre = "";
                        if (Funciones.CheckStr(dr[24]) != "") { ss.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[24])); }
                        ss.pUsuario = Funciones.CheckStr(dr[25]);

                        ss.pTipoPago = Funciones.CheckStr(dr[26]);

                        listado.Add(ss);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listado;
        }


        public Int32 ObtenerCodigo()
        {
            Int32 _cod;

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PO_COD", DbType.Int32, ParameterDirection.Output)
                                                   };

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_COD_CABARCHIVO";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic codigoSecuencial = obRequest.Parameters[0];
                _cod = Convert.ToInt32(codigoSecuencial.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _cod;
        }


        public clbeAuditReportConcil Agregar(clbeArchPlantilla i,String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NOMARCHIVO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_RUTALINUX", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_RUTAWINDOWS", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPOARCH", DbType.String, ParameterDirection.Input),                                                
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PI_FORFEC", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FORFECREG", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FLAGHORA", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FLAGFECHACAB", DbType.Int32, ParameterDirection.Input),
                                                
                                                new DAABRequest.Parameter("PI_FLAGIDT", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FLAGDETALLE", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DETALLE", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PI_CTACORR", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPMON", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPAGO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pCabArchivoID;
            arrParam[1].Value = i.pIdEntidad;
            arrParam[2].Value = i.pNombreArchivo;
            arrParam[3].Value = i.pRuta;
            arrParam[4].Value = i.pRutaWindows;
            arrParam[5].Value = i.pFlgTipoEstructura;
            arrParam[6].Value = i.pEstado;
            arrParam[7].Value = i.pUsuario;

            arrParam[8].Value = i.pFormatoFec;
            arrParam[9].Value = i.pFormatoFecReg;
            arrParam[10].Value = i.pFlagHora;
            arrParam[11].Value = i.pFlagFechaCab;

            arrParam[12].Value = i.pFlgidt;
            arrParam[13].Value = i.pFlgDet;
            arrParam[14].Value = i.pLDet;


            arrParam[15].Value = i.pCtaCorr;
            arrParam[16].Value = ip;
            arrParam[17].Value = hostname;
            arrParam[18].Value = i.pTipMon;

            arrParam[19].Value = i.pTipoPago;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REG_CABARCHIVO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar Archivo.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return audit;
        }


        public clbeAuditReportConcil Modificar(clbeArchPlantilla u,String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NOMARCHIVO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_RUTALUNUX", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_RUTAWINDOWS", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPOARCH", DbType.String, ParameterDirection.Input),                                                
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PI_FORFEC", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FORFECREG", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FLAGHORA", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FLAGFECHACAB", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PI_FLAGIDT", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FLAGDETALLE", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DETALLE", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PI_CTACORR", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPMON", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PI_TIPAGO", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = u.pCabArchivoID;
            arrParam[1].Value = u.pIdEntidad;
            arrParam[2].Value = u.pNombreArchivo;
            arrParam[3].Value = u.pRuta;
            arrParam[4].Value = u.pRutaWindows;
            arrParam[5].Value = u.pFlgTipoEstructura;
            arrParam[6].Value = u.pEstado;
            arrParam[7].Value = u.pUsuario;

            arrParam[8].Value = u.pFormatoFec;
            arrParam[9].Value = u.pFormatoFecReg;
            arrParam[10].Value = u.pFlagHora;
            arrParam[11].Value = u.pFlagFechaCab;

            arrParam[12].Value = u.pFlgidt;
            arrParam[13].Value = u.pFlgDet;
            arrParam[14].Value = u.pLDet;

            arrParam[15].Value = u.pCtaCorr;
            arrParam[16].Value = ip;
            arrParam[17].Value = hostname;
            arrParam[18].Value = u.pTipMon;

            arrParam[19].Value = u.pTipoPago;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACT_CABARCHIVO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar Archivo.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return audit;
        }


        public clbeAuditReportConcil Eliminar(Int32 id)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = id;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELIM_CABARCHIVO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar Archivo.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();

                audit.pMsgTecnico = parSalida2.Value.ToString();
                audit.pCodError = Convert.ToInt32(parSalida1.Value.ToString());
            }

            return audit;
        }


        public Int32 OpcionHora(string _valor)
        {
            Int32 _opcion;

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PO_OPCION", DbType.String, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PI_VALOR", DbType.String, ParameterDirection.Input),
                                                   };
                arrParam[1].Value = _valor;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_OBTENER_OPCION_HORA";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Factory.ExecuteReader(ref obRequest);

                dynamic codigoSecuencial = obRequest.Parameters[0];
                _opcion = Convert.ToInt32(codigoSecuencial.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _opcion;
        }



    }
}
