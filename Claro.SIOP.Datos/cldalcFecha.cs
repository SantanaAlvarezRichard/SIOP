using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Entidades;
using Claro.SIOP.DAAB;
using Claro.SIOP.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using System.Data.OracleClient;
using log4net;

namespace Claro.SIOP.Datos
{
    public class cldalcFecha
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcFecha));

        //nhuaringa recarga virtual

        public List<clbeFecha> ListadofechaArchivosxDia(ref clbeFecha rpt)
        {
            List<clbeFecha> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("P_YYYYMM" ,DbType.String ,ParameterDirection.Input),
                                                       new DAABRequest.Parameter("CUR_REP", DbType.Object, ParameterDirection.Output) };

                arrParam[0].Value = rpt.YYYYMM;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_SELCARGADOSXDIA";

                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {
                    int _DIA = dr.GetOrdinal("DIA");

                    result = new List<clbeFecha>();

                    while (dr.Read())
                    {
                        clbeFecha entidad = new clbeFecha();

                        if (!(dr.IsDBNull(_DIA)))
                            entidad.FechaId = dr.GetValue(_DIA).ToString();
                        
                        result.Add(entidad);
                    }
                    dr.Close();
                    rpt.Respuesta = 0;
                }
            }
            catch (Exception ex)

            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.Respuesta = 1; rpt.MsgError = ex.Message.ToString();
            }

            return result;
        }

        public List<clbeFecha> ListarEntidadxFecha(clbeFecha rpt)
        {

            List<clbeFecha> result = null;
            if (rpt == null)
                return result;

            try
            {
                DAABRequest.Parameter[] arrParam = {
                                                    new DAABRequest.Parameter("P_FECHAREAL" ,DbType.String ,ParameterDirection.Input),
												    new DAABRequest.Parameter("CUR_REP" ,DbType.Object,ParameterDirection.Output)
												   };

                arrParam[0].Value = rpt.FechaId;

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_SIOP_CONCILIACION_RECVIRT + ".SP_ENTIDADESXFECHA";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _NOMENTIDAD = dr.GetOrdinal("NOMENTIDAD");
                    int _NOMBREARCHIVO = dr.GetOrdinal("NOMBREARCHIVO");
                    //PGF => 28/02/2013 - Nuevo campo retornado
                    int _ESTADO = dr.GetOrdinal("ESTADO");

                    result = new List<clbeFecha>();

                    while (dr.Read())
                    {

                        clbeFecha entidad = new clbeFecha();

                        if (!(dr.IsDBNull(_NOMENTIDAD)))
                            entidad.Entidad = dr.GetValue(_NOMENTIDAD).ToString();

                        if (!(dr.IsDBNull(_NOMBREARCHIVO)))
                            entidad.nomArchivo  = dr.GetValue(_NOMBREARCHIVO).ToString();

                        //PGF=>28/02/2013 - capturar nuevo campo retornado
                        if (!(dr.IsDBNull(_ESTADO)))
                            entidad.Estado  = dr.GetValue(_ESTADO).ToString();

                        result.Add(entidad);
                    }

                    dr.Close();
                    rpt.Respuesta = 0;
                }

            }
            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                rpt.Respuesta = 1; rpt.MsgError = ex.Message.ToString();
            }

            return result;
        }
    }
}
