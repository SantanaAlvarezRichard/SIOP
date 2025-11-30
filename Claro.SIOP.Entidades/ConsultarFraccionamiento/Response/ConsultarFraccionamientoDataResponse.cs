using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Claro.SIOP.Entidades.ConsultarFraccionamiento.Response
{
    [System.Serializable()]
    [DataContract]
    public class ConsultarFraccionamientoDataResponse
    {
        [DataMember(Name = "listaFraccionamientoCabecera")]
        public List<ConsultarFraccionamientoListaCabeceraResponse> listaFraccionamientoCabecera { get; set; }

        [DataMember(Name = "listaFraccionamientoDetalle")]
        public List<ConsultarFraccionamientoListaDetalleResponse> listaFraccionamientoDetalle { get; set; }        

        public ConsultarFraccionamientoDataResponse()
        {
            listaFraccionamientoCabecera = new List<ConsultarFraccionamientoListaCabeceraResponse>();
            listaFraccionamientoDetalle = new List<ConsultarFraccionamientoListaDetalleResponse>();            
        }
    }
}
