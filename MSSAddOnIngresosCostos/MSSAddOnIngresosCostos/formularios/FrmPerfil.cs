using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.formularios
{
    public class FrmPerfil : IForm
    {
        SAPbouiCOM.Form oForm;
        //SAPbouiCOM.Matrix mtxperfil;
        SAPbouiCOM.DBDataSource DSPerfil;
        public FrmPerfil(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmPerfil, "RGPERFIL");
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
                if(itemEvent.BeforeAction)
                {
                    if (itemEvent.ItemUID.Equals("1") && oForm.Mode == SAPbouiCOM.BoFormMode.fm_UPDATE_MODE)
                    {
                        //dsperfil.InsertRecord(dsperfil.Size);
                        //dsperfil.SetValue("code", dsperfil.Size - 1, string.Empty);
                        //mtxperfil.LoadFromDataSource();

                        var codigonuevo = DSPerfil.GetValue("Code", 0);
                        var nroentrada = DSPerfil.GetValue("DocEntry", 0);

                        SAPbobsCOM.Recordset oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        oRS.DoQuery("SELECT \"Code\" FROM \"@MSSRG_PERFIL\" WHERE \"DocEntry\" = " + nroentrada);
                        if(oRS.RecordCount > 0)
                        {
                            var codigoactual = oRS.Fields.Item("Code").Value;
                            if (!codigonuevo.Equals(codigoactual))
                            {
                                BarraEstado.mostrarError("No se puede actualizar el codigo");
                                response = false;
                            }
                        }
                    }

                }
                else
                {

                }
            }
            catch(Exception ex)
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

        public void iniciarValoresPorDefecto()
        {
            //throw new NotImplementedException();
            //dsperfil.Clear(); //borrar fila editable que viene por defecto
            //mtxperfil.LoadFromDataSource();//refrescar matriz
        }

        public void instanciarObjetosUI() //aqui se instancian los objetos
        {
            //throw new NotImplementedException();
            //mtxperfil = oForm.Items.Item("Item_0").Specific;
            DSPerfil = oForm.DataSources.DBDataSources.Item("@MSSRG_PERFIL");
        }

        public void buscarRegistro(string code)
        {
            oForm.Mode = SAPbouiCOM.BoFormMode.fm_FIND_MODE;
            SAPbouiCOM.EditText edtext = oForm.Items.Item("Item_0").Specific;
            edtext.Value = code;
            oForm.Items.Item("1").Click();
        }
    }
}
