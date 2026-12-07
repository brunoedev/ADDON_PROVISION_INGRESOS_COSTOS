using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.formularios
{
    public class FrmVehiculo : IForm
    {
        SAPbouiCOM.Form mForm;
        private const string ID_BTN_ADD_LINE = "Item_12", ID_BTN_DEL_LINE = "Item_13";
        private SAPbouiCOM.DBDataSource dsDetalle;
        private SAPbouiCOM.Matrix mtxDetalle;

        public FrmVehiculo(Dictionary<string, IForm> dictionary)
        {
            mForm = Comunes.createForm(Properties.Resources.frmVehiculo, "menuVeh");
            if(mForm != null)
            {
                mForm.Visible = true;
                dictionary.Add(mForm.UniqueID, this);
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
            var result = true;

            try
            {
                if (itemEvent.BeforeAction)
                {
                    switch (itemEvent.ItemUID)
                    {
                        case ID_BTN_ADD_LINE:
                            dsDetalle.InsertRecord(dsDetalle.Size);
                            mtxDetalle.LoadFromDataSource();
                            break;
                        case ID_BTN_DEL_LINE:
                            for (int i = 1; i <= mtxDetalle.RowCount; i++)
                            {
                                if (mtxDetalle.IsRowSelected(i))
                                {
                                    mtxDetalle.DeleteRow(i);
                                    break;
                                }
                            }
                            mtxDetalle.FlushToDataSource();
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
                result = false;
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
            mtxDetalle.FlushToDataSource();
            dsDetalle.Clear();
            mtxDetalle.LoadFromDataSource();
        }

        public void instanciarObjetosUI()
        {
            dsDetalle = mForm.DataSources.DBDataSources.Item("@MSS_VEHI1");
            mtxDetalle = mForm.Items.Item("Item_8").Specific;
        }
    }
}
