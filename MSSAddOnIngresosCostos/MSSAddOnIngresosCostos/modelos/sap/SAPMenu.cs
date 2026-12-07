using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.sap
{
    public class SAPMenu
    {
        public SAPMenu(string menuUID, string menuPadreUID, string descripcion, int posicion = -1)
        {
            this.menuUID = menuUID;
            this.menuPadreUID = menuPadreUID;
            this.decripcion = descripcion;
            habilitado = true;
            tipo = SAPbouiCOM.BoMenuType.mt_STRING;
            this.posicion = posicion;
        }

        public SAPMenu(string menuUID, string menuPadreUID, string descripcion, SAPbouiCOM.BoMenuType tipo)
        {
            this.menuUID = menuUID;
            this.menuPadreUID = menuPadreUID;
            this.decripcion = descripcion;
            habilitado = true;
            this.tipo = tipo;
            this.posicion = -1;
        }

        public string menuUID { get; set; }
        public string menuPadreUID { get; set; }
        public string decripcion { get; set; }
        public bool habilitado { get; set; }
        public SAPbouiCOM.BoMenuType tipo { get; set; }
        public int posicion { get; set; }
        public string imagePath { get; set; }
    }
}
