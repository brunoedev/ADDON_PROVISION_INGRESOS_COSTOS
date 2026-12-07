using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.sap
{
    public class SAPReporte
    {
        public SAPReporte(string alias, string nombre, byte[] recursoRPT, string menuUID)
        {
            this.alias = alias;
            this.nombre = nombre;
            this.recursoRPT = recursoRPT;
            eliminarSiExiste = true;
            this.menuUID = menuUID;
        }

        public string alias { get; set; }
        public string nombre { get; set; }
        public byte[] recursoRPT { get; set; }
        public bool eliminarSiExiste { get; set; }

        public string menuUID { get; set; }
    }
}
