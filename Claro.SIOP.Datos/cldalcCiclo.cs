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
    public class cldalcCiclo
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(cldalcCiclo));

        public List<clbeCiclo> consultarCiclosCobiling(clbeCliente rpt)
        {
            List<clbeCiclo> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCiclo>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("p_cur_salida", DbType.Object, ParameterDirection.Output) };

                cldalcSIOPDatos obj = new cldalcSIOPDatos(cldalcSIOP.BD_SIOP);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = cldalcSIOP.PKG_COBOPE_CONSULTA + ".sp_lista_ciclos_facturacion";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _BILLINGCYCLE_ID = dr.GetOrdinal("CICLO");

                    while (dr.Read())
                    {
                        clbeCiclo entidad = new clbeCiclo();
                        entidad.ciclo = dr.GetValue(_BILLINGCYCLE_ID).ToString();
                        entidad.descripcion = dr.GetValue(_BILLINGCYCLE_ID).ToString();
                        result.Add(entidad);
                    }

                    if (dr != null) dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(string.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }

        public List<clbeCiclo> consultarCiclosBSCS(clbeCliente rpt)
        {
            List<clbeCiclo> result = null;
            if (rpt == null)
                return result;

            result = new List<clbeCiclo>();

            try
            {
                DAABRequest.Parameter[] arrParam = { new DAABRequest.Parameter("c_ref_cusor", DbType.Object, ParameterDirection.Output) };

                cldalcBSCSDatos obj = new cldalcBSCSDatos(cldalcBSCS.BD_BSCS);
                DAABRequest obRequest = obj.CreaRequest();
                obRequest.CommandType = CommandType.StoredProcedure;
                obRequest.Command = "TIM.TIM021_PKG_LISTAS" + ".sp_getall_ciclos";
                obRequest.Parameters.AddRange(arrParam);

                using (IDataReader dr = obRequest.Factory.ExecuteReader(ref obRequest).ReturnDataReader)
                {

                    int _ciclo = dr.GetOrdinal("CICLO");

                    while (dr.Read())
                    {
                        clbeCiclo ent = new clbeCiclo();

                        if (!(dr.IsDBNull(_ciclo)))
                        {
                            ent.ciclo = dr.GetString(_ciclo);
                            ent.descripcion = dr.GetString(_ciclo);
                        }

                        result.Add(ent);
                    }

                    if (dr != null) dr.Close();
                }
            }


            catch (Exception ex)
            {
                log.Error(String.Concat(rpt.cadenaLog4Net, " | ", ex.Message.ToString()));
                result = null;
            }

            return result;
        }
    }
}
