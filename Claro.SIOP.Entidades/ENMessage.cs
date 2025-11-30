using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Claro.SIOP.Entidades
{
    public class ENMessage
    {
        public string xxtipo { get; set; }
        public string mensaje { get; set; }

        public static ENMessage GetMessage(string tipo, string message)
        {
            ENMessage model = new ENMessage();
            model.xxtipo = tipo;
            model.mensaje = message;
            return model;
        }

    }
}
