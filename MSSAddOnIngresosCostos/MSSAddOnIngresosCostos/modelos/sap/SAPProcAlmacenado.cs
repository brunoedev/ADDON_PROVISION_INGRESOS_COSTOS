using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos
{
    public class SAPProcAlmacenado
    {
        public SAPProcAlmacenado(string nombre, string consultaHANA, string consultaSQL)
        {
            this.nombre = nombre;
            this.consultaHANA = consultaHANA;
            this.consultaSQL = consultaSQL;
        }
        public string nombre { get; set; }
        public string consultaHANA { get; set; }
        public string consultaSQL { get; set; }
    }
}