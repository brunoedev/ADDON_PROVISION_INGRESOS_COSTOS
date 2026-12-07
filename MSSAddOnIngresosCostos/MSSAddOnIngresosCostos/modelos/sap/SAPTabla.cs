using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos
{
    public class SAPTabla
    {
        public SAPTabla() { }
        public SAPTabla(string nombre, string descripcion, 
            SAPbobsCOM.BoUTBTableType tipo = SAPbobsCOM.BoUTBTableType.bott_NoObject)
        {
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.tipo = tipo;
        }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public SAPbobsCOM.BoUTBTableType tipo { get; set; }
    }
}
