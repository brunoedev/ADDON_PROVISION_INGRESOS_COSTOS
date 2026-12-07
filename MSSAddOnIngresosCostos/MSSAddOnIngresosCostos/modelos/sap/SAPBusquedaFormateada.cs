using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos
{
    public class SAPBusquedaFormateada
    {
        public SAPBusquedaFormateada()
        {
            columnaUID = "-1";
            actualizarAuto = false;
            forzarActualizacion = false;
            campoActualizacionAuto = string.Empty;
            eliminarSiExiste = true;
        }

        public string nombreQuery { get; set; }
        public string scriptQueryHANA { get; set; }
        public string scriptQuerySQL { get; set; }
        public string categoriaQuery { get; set; }
        public string formularioUID { get; set; }
        public string elementoUID { get; set; }
        public string columnaUID { get; set; }
        public bool actualizarAuto { get; set; }
        public bool forzarActualizacion { get; set; }
        public string campoActualizacionAuto { get; set; }
        public bool eliminarSiExiste { get; set; }
    }
}
