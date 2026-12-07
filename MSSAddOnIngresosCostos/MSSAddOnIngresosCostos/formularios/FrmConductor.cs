using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.formularios
{
    public class FrmConductor : IForm
    {
        private SAPbouiCOM.Form mForm;

        public FrmConductor(Dictionary<string, IForm> dictionary)
        {
            mForm = Comunes.createForm(Properties.Resources.frmConductor, "submnCapa2");
            if (mForm != null)
            {
                mForm.Visible = true;
                dictionary.Add(mForm.UniqueID, this);
            }
            else
                BarraEstado.mostrarError("No se pudo crear el formulario");
        }

        public bool HandleFormDataEvents(SAPbouiCOM.BusinessObjectInfo oBusinessObjectInfo)
        {
            return true;
        }

        public bool HandleItemEvents(SAPbouiCOM.ItemEvent itemEvent)
        {
            return true;
        }

        public bool HandleMenuDataEvents(SAPbouiCOM.MenuEvent menuEvent)
        {
            return true;
        }

        public bool HandleRightClickEvent(SAPbouiCOM.ContextMenuInfo menuInfo)
        {
            return true;
        }

        public void iniciarValoresPorDefecto()
        {
            
        }

        public void instanciarObjetosUI()
        {
            
        }
    }
}
