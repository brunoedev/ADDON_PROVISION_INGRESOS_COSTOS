using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.formularios
{
    public class FrmConfiguracion : IForm
    {
        SAPbouiCOM.Form oForm;
        public const string frmConfigID = "CONFIG";
        SAPbouiCOM.DBDataSource DSConfig;

        public FrmConfiguracion(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmConfiguracion, frmConfigID);
            if (oForm != null)
            {
                oForm.Visible = true;
                dictionary.Add(oForm.UniqueID, this);
                BarraEstado.mostrarMensajeExito("formulario creado con exito");
                instanciarObjetosUI();
                iniciarValoresPorDefecto();
            }
        }

        public bool HandleFormDataEvents(SAPbouiCOM.BusinessObjectInfo oBusinessObjectInfo)
        {
            return true;
        }

        public bool HandleItemEvents(SAPbouiCOM.ItemEvent itemEvent)
        {
            var response = true;
            try
            {
                if (itemEvent.BeforeAction)
                {
                    if (itemEvent.ItemUID.Equals("1"))
                    {
                        PrepararData();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
            return response;
        }

        public bool HandleMenuDataEvents(SAPbouiCOM.MenuEvent menuEvent)
        {
            return true;
        }

        public bool HandleRightClickEvent(SAPbouiCOM.ContextMenuInfo menuInfo)
        {
            return true;
        }

        private void PrepararData()
        {
            DSConfig.SetValue("Code", 0, "CONFIG");
            DSConfig.SetValue("Name", 0, "CONFIG");
        }

        public void iniciarValoresPorDefecto()
        {
            var hdCode = oForm.Items.Item("hdCode");

            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_ADD_MODE)
            {
                SAPbobsCOM.Recordset oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery("SELECT *FROM \"@MSSIC_CONFIG\"");
                if (oRS.RecordCount > 0)
                {
                    oForm.Mode = SAPbouiCOM.BoFormMode.fm_FIND_MODE;
                    hdCode.Visible = true;
                    hdCode.Specific.Value = "CONFIG";
                    oForm.Items.Item("1").Click(SAPbouiCOM.BoCellClickType.ct_Regular);
                    hdCode.Visible = false;
                }

                Comunes.LiberarObjetoGenerico(oRS);
            }
        }

        public void instanciarObjetosUI()
        {
            DSConfig = oForm.DataSources.DBDataSources.Item("@MSSIC_CONFIG");
        }
    }
}
