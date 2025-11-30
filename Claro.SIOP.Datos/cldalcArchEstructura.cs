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
    public class cldalcArchEstructura
    {
        // GB - MARZO 2014 ****************************************
        public List<clbeArchEstructura> BusquedaArchEstructura(clbeArchEstructura s)
        {
            List<clbeArchEstructura> listado = new List<clbeArchEstructura>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_IDARCHIVOESTRUC", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_NOMBRECAMPO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PI_TIPODATO", DbType.String, ParameterDirection.Input),
                                                     new DAABRequest.Parameter("PO_CURSOR", DbType.Object, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                     new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                                   };
                arrParam[0].Value = s.pCabArchivoID;
                arrParam[1].Value = s.pIdEntidad;
                arrParam[2].Value = s.pArchEstructuraID;
                arrParam[3].Value = s.pNombreCampo;
                arrParam[4].Value = s.pTipoDato;

                cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
                DAABRequest obRequest = objOACDatos.CreaRequest();
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_LIST_DETARCHIVO";
                obRequest.Parameters.AddRange(arrParam);
                obRequest.CommandType = CommandType.StoredProcedure;

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    while (dr.Read())
                    {
                        clbeArchEstructura ss = new clbeArchEstructura();

                        ss.pArchEstructuraID = Funciones.CheckStr(dr[0]);
                        ss.pNombreCampo = Funciones.CheckStr(dr[1]);                        
                        ss.pPosicionIni = Funciones.CheckInt(dr[2]);
                        ss.pPosicionFin = Funciones.CheckInt(dr[3]);
                        ss.pLongitud = Funciones.CheckInt(dr[4]);
                        ss.pNumeroColumna = Funciones.CheckInt(dr[5]);
                        ss.pTipoDato = Funciones.CheckStr(dr[6]);
                        ss.pCodCampoEntidad = Funciones.CheckStr(dr[7]);
                        ss.pCampoEntidad = Funciones.CheckStr(dr[8]);
                        ss.pEstado = Funciones.CheckInt(dr[9]);
                        ss.pFechaMod = "";
                        if (Funciones.CheckStr(dr[10]) != "") { ss.pFechaMod = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[10])); }
                        ss.pUsuarioMod = Funciones.CheckStr(dr[11]);
                        ss.pFechaCre = "";
                        if (Funciones.CheckStr(dr[12]) != "") { ss.pFechaCre = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Convert.ToDateTime(dr[12])); }
                        ss.pUsuario = Funciones.CheckStr(dr[13]);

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
                obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSS_COD_DETARCHIVO";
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


        public clbeAuditReportConcil Agregar(clbeArchEstructura i, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDDETARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NOMBRECAMPO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_POSINI", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_LONGITUD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NUMCOLUMNA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPODATO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CAMPOENT", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = i.pCabArchivoID;
            arrParam[1].Value = i.pIdEntidad;
            arrParam[2].Value = i.pArchEstructuraID;
            arrParam[3].Value = i.pNombreCampo;
            arrParam[4].Value = i.pPosicionIni;
            arrParam[5].Value = i.pLongitud;
            arrParam[6].Value = i.pNumeroColumna;
            arrParam[7].Value = i.pTipoDato;
            arrParam[8].Value = i.pCodCampoEntidad;
            arrParam[9].Value = i.pEstado;
            arrParam[10].Value = i.pUsuario;
            arrParam[11].Value = ip;
            arrParam[12].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REG_DETARCHIVO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar Archivo Estructura.");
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


        public clbeAuditReportConcil Modificar(clbeArchEstructura u, String ip, String hostname)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDDETARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NOMBRECAMPO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_POSINI", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_LONGITUD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_NUMCOLUMNA", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_TIPODATO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_CAMPOENT", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_ESTADO", DbType.Int32, ParameterDirection.Input),                                               
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IP", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_HOSTNAME", DbType.String, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = u.pCabArchivoID;
            arrParam[1].Value = u.pIdEntidad;
            //arrParam[2].Value = u.pIdServicio;
            arrParam[2].Value = u.pArchEstructuraID;
            arrParam[3].Value = u.pNombreCampo;
            arrParam[4].Value = u.pPosicionIni;
            arrParam[5].Value = u.pLongitud;
            arrParam[6].Value = u.pNumeroColumna;
            arrParam[7].Value = u.pTipoDato;
            arrParam[8].Value = u.pCodCampoEntidad;
            arrParam[9].Value = u.pEstado;
            arrParam[10].Value = u.pUsuario;
            arrParam[11].Value = ip;
            arrParam[12].Value = hostname;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSU_ACT_DETARCHIVO";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                obRequest.Factory.ExecuteNonQuery(ref obRequest);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar Archivo Estructura.");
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


        public clbeAuditReportConcil Eliminar(clbeArchEstructura d)
        {
            clbeAuditReportConcil audit = new clbeAuditReportConcil();

            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_IDCABARCHIVO", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDENTIDAD", DbType.Int32, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_IDDETARCHIVO", DbType.Int32, ParameterDirection.Input),

                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
                                               };
            arrParam[0].Value = d.pCabArchivoID;
            arrParam[1].Value = d.pIdEntidad;
            arrParam[2].Value = d.pArchEstructuraID;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSD_ELI_DETARCHIVO";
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
    }
}
