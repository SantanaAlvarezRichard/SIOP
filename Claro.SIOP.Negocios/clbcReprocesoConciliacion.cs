using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Claro.SIOP.Datos;
using Claro.SIOP.Entidades;
using log4net;


namespace Claro.SIOP.Negocios
{
    public class clbcReprocesoConciliacion
    {
        public List<clbeReprocesoConciliacion> Lista_SIOPSI_LEE_CONFIGARCHIVO(int _idEntidad, string _idServicio, string _fecha)
        {
            return new cldalcReprocesoConciliacion().Lista_SIOPSI_LEE_CONFIGARCHIVO(_idEntidad, _idServicio, _fecha);
        }

        public string ObtenerRuta(int _idEntidad, string _idServicio)
        {
            return new cldalcReprocesoConciliacion().ObtenerRuta(_idEntidad, _idServicio);            
        }

        public List<clbeReprocesoConciliacion> ListarRutaArchivos(int _idEntidad, string _idServicio)
        {
            return new cldalcReprocesoConciliacion().ListarRutaArchivos(_idEntidad, _idServicio);            
        }

        public List<clbeReprocesoConciliacion> ConsultarArchivosConsiliacion(string _fechaIni, string _fechaFin, string _servicio, string _entidad, Int32 _indexCombo)
        {
            return new cldalcReprocesoConciliacion().ConsultarArchivosConciliacion(_fechaIni, _fechaFin, _servicio, _entidad, _indexCombo);
        }

        public void INSERT_ARCHIVOCARGA(clbeReprocesoConciliacion r)
        {
            new cldalcReprocesoConciliacion().INSERT_ARCHIVOCARGA(r); 
        }

        public void INSERT_ARCHIVOCARGA_RV(clbeReprocesoConciliacion r)
        {
            new cldalcReprocesoConciliacion().INSERT_ARCHIVOCARGA_RV(r); 
        }

        public List<clbeReprocesoConciliacion> ConsultarDetalleArchivos_POPUP(string _nombreArch, string _descripServicio, string _descripEntidad, string _descripEstado)
        {
            return new cldalcReprocesoConciliacion().ConsultarDetalleArchivos_POPUP(_nombreArch, _descripServicio, _descripEntidad, _descripEstado);
        }

        public List<clbeReprocesoConciliacion> ExportaComparacion(Int32 _idArchivo, Int32 _idEntidad, string _idServicio, string _fechaPag)
        {
            return new cldalcReprocesoConciliacion().ExportaComparacion(_idArchivo, _idEntidad,_idServicio, _fechaPag);
        }

        public void EliminarArchivoCargaPendiente(Int32 _idArchivoCarga, Int32 _idEstado, Int32 _idOrigen, string _user)
        {
            new cldalcReprocesoConciliacion().EliminarArchivoCargaPendiente(_idArchivoCarga, _idEstado, _idOrigen, _user);
        }

        //public List<clbeReprocesoConciliacion> GenaraListaReporte(clbeReprocesoConciliacion r)
        //{
        //    return new cldalcReprocesoConciliacion().GenaraListaReporte(r);
        //}
        public List<clbeReprocesoConciliacion> GenaraListaReporte(Int32 _pIdEntidad, string _pIdServicio, string _pFechaInicial, string _pFechaFinal, Int32 _pLote, string _pEstComp)
        {
            return new cldalcReprocesoConciliacion().GenaraListaReporte(_pIdEntidad, _pIdServicio, _pFechaInicial, _pFechaFinal, _pLote, _pEstComp);
        }

        public List<clbeReprocesoConciliacion> ExisteArchivoCargado(string _idServicio, Int32 _idEntidad, string _nomArchivo, Int32 _idOrigen, Int32 _idEstado)
        {
            return new cldalcReprocesoConciliacion().ExisteArchivoCargado(_idServicio, _idEntidad, _nomArchivo, _idOrigen, _idEstado);
        }

        public void EliminarArchivoCargado(string _idServicio, Int32 _idEntidad, string _nomArchivo, Int32 _idOrigen, Int32 _idEstado, string _user)
        {
            new cldalcReprocesoConciliacion().EliminarArchivoCargado(_idServicio, _idEntidad, _nomArchivo, _idOrigen, _idEstado, _user);
        }


#region "OAC"

        public List<clbeReprocesoConciliacion> ConsultarArchivosConciliacionOAC(string _fechaIni, string _fechaFin, string _entidad, string _estado)
        {
            return new cldalcReprocesoConciliacion().ConsultarArchivosConciliacionOAC(_fechaIni, _fechaFin, _entidad, _estado);
        }

        public List<clbeReprocesoConciliacion> ExisteArchivoCargadoOAC(Int32 _idEntidad, string _nomArchivo, Int32 _idEstado)
        {
            return new cldalcReprocesoConciliacion().ExisteArchivoCargadoOAC(_idEntidad, _nomArchivo, _idEstado);
        }

        public Int32 RegistroArchivoCargadoOAC(clbeReprocesoConciliacion r)
        {
            return new cldalcReprocesoConciliacion().RegistroArchivoCargadoOAC(r);
        }

        public void EliminarArchivoCargadoOAC(Int32 _idCargaArchivo)
        {
            new cldalcReprocesoConciliacion().EliminarArchivoCargadoOAC(_idCargaArchivo);
        }

        public Int32 ValidaArchivo(string _nomArchivo, string _idEntidad,string _tipoProceso)
        {
            return new cldalcReprocesoConciliacion().ValidaArchivo(_nomArchivo, _idEntidad, _tipoProceso);
        }


        public void RegistraReprocesoyTipoPago(clbeReprocesoConciliacion r)
        {
            cldalcReprocesoConciliacion vldalc = new cldalcReprocesoConciliacion(); 
            try 
	        {
                r.pIdReproceso = vldalc.RegistraReproceso(r);

                foreach (var item in r.arrayTipoPago)
                {
                    r.pIdTipoPago = Convert.ToInt32(item);
                    vldalc.RegistraReprocesoTipoPago(r);
                }
            }
            catch (Exception ex)
            {
	            throw ex;
            }
        }

        public List<clbeReprocesoConciliacion> ConsultarTiposPagPorReproceso(clbeReprocesoConciliacion r)
        {
            return new cldalcReprocesoConciliacion().ConsultarTiposPagPorReproceso(r);
        }

        public Int32 generarCodReproceso()
        {
            return new cldalcReprocesoConciliacion().generarCodReproceso();
        }

#endregion
    }
}
