using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.formularios
{
    public class FrmConsultaConductor :IForm
    {
        private SAPbouiCOM.Form mForm;
        private SAPbouiCOM.UserDataSource udsCodigoConductor, udsFechaDesde, udsFechaHasta;
        private SAPbouiCOM.DataTable dtGrilla;
        private SAPbouiCOM.Grid detGrilla;

        public FrmConsultaConductor(Dictionary<string, IForm> dictionary)
        {
            mForm = Comunes.createForm(Properties.Resources.frmConsultaConductor, "submnCapa3");
            if (mForm != null)
            {
                mForm.Visible = true;
                dictionary.Add(mForm.UniqueID, this);
                instanciarObjetosUI();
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
            var result = true;
            if (itemEvent.ItemUID.Equals("Item_6"))
            {
                if (itemEvent.BeforeAction)
                {
                    if (string.IsNullOrEmpty(udsFechaDesde.Value))
                    {
                        result = false;
                        BarraEstado.mostrarError("Debe ingresar una fecha desde.");
                    }
                    else if (string.IsNullOrEmpty(udsFechaHasta.Value))
                    {
                        result = false;
                        BarraEstado.mostrarError("Debe ingresar una fecha hasta.");
                    }
                }
                else
                {
                    string fechaIni = udsFechaDesde.Value;
                    string fechaFin = udsFechaHasta.Value;
                    string query = $"SELECT * FROM \"@MSS_CONDUC\" where TO_VARCHAR(\"CreateDate\", 'DD/MM/YYYY') >= '{fechaIni}' " +
                        $"and TO_VARCHAR(\"CreateDate\", 'DD/MM/YYYY') <= '{fechaFin}'";
                    dtGrilla.ExecuteQuery(query);
                    //detGrilla.
                }
            }
            return result;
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
            udsCodigoConductor = mForm.DataSources.UserDataSources.Item("UD_0");
            udsFechaDesde = mForm.DataSources.UserDataSources.Item("UD_1");
            udsFechaHasta = mForm.DataSources.UserDataSources.Item("UD_2");
            dtGrilla = mForm.DataSources.DataTables.Item("DT_0");
            detGrilla = mForm.Items.Item("Item_7").Specific;
        }
    }
}
