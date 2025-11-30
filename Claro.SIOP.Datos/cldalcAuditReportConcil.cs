using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcAuditReportConcil
    {
        public Int32 InsertAudit(clbeAuditReportConcil a)
        {
            DAABRequest.Parameter[] arrParam = {												
                                                new DAABRequest.Parameter("PI_USUARIO", DbType.String, ParameterDirection.Input),
												new DAABRequest.Parameter("PI_ACCION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_FORM", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_BOTON", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_DESCRIPREG", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_OBSERVACION", DbType.String, ParameterDirection.Input),
                                                new DAABRequest.Parameter("PI_MSGTECNICO", DbType.String, ParameterDirection.Input),
                                                                                                
                                                new DAABRequest.Parameter("PO_CODERROR", DbType.Int32, ParameterDirection.Output),
                                                new DAABRequest.Parameter("PO_MSGERR", DbType.String, ParameterDirection.Output)
				                               };

            arrParam[0].Value = a.pUsuario;
            arrParam[1].Value = a.pAccion;
            arrParam[2].Value = a.pForm;
            arrParam[3].Value = a.pBoton;
            arrParam[4].Value = a.pDescripReg;
            arrParam[5].Value = a.pObservacion;
            arrParam[6].Value = a.pMsgTecnico;

            Int32 _exito = 0;

            cldalcOACDatos objOACDatos = new cldalcOACDatos(cldalcOAC.BD_SIOP_OAC);
            DAABRequest obRequest = objOACDatos.CreaRequest();
            obRequest.Command = cldalcOAC.PKG_SIOP_CONCILIACION + "." + "CPAGSI_REG_AUDIT_CONC";
            obRequest.Parameters.AddRange(arrParam);
            obRequest.CommandType = CommandType.StoredProcedure;

            try
            {
                _exito = obRequest.Factory.ExecuteNonQuery(ref obRequest);
                return _exito;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar información de auditoria.");
            }
            finally
            {
                IDataParameter parSalida1, parSalida2;
                parSalida2 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 1];
                parSalida1 = (IDataParameter)obRequest.Parameters[obRequest.Parameters.Count - 2];
                obRequest.Factory.Dispose();
            }
        }
    }
}
