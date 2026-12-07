using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos
{

    public class SAPUDO
    {
        public SAPUDO()
        {
            columnasParaBuscar = new string[] { "Code", "Name"};
            nombreTablasDetalle = null;
            columnasFormPorDefecto = null;
            columnasFormPorDefectoDetalle = null;
            habilitarBuscar = SAPbobsCOM.BoYesNoEnum.tYES;
            habilitarFormularioPorDefecto = SAPbobsCOM.BoYesNoEnum.tNO;
            habilitarCancelar = SAPbobsCOM.BoYesNoEnum.tNO;
            habilitarCerrar = SAPbobsCOM.BoYesNoEnum.tNO;
            habilitarEliminar = SAPbobsCOM.BoYesNoEnum.tNO;
            habilitarLog = SAPbobsCOM.BoYesNoEnum.tNO;
            habilitarSeries = SAPbobsCOM.BoYesNoEnum.tNO;
            habilitarFormularioMejorado = SAPbobsCOM.BoYesNoEnum.tNO;
            reconstruirFormulario = SAPbobsCOM.BoYesNoEnum.tNO;
        }

        public string codigo { get; set; }
        public string nombre { get; set; }
        public string nombreTabla { get; set; }
        public string[] columnasParaBuscar { get; set; }
        public string[] nombreTablasDetalle { get; set; }
        public string[] columnasFormPorDefecto { get; set; }
        public string[] columnasFormPorDefectoDetalle { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarCancelar { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarCerrar { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarEliminar { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarFormularioPorDefecto { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarBuscar { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarLog { get; set; }
        public SAPbobsCOM.BoUDOObjType tipoObjeto { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarSeries { get; set; }
        public SAPbobsCOM.BoYesNoEnum habilitarFormularioMejorado { get; set; }
        public SAPbobsCOM.BoYesNoEnum reconstruirFormulario { get; set; }
    }
}
