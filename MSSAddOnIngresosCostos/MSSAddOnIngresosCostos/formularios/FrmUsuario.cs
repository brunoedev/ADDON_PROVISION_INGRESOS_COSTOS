using MSSAddOnIngresosCostos.entity;
using MSSAddOnIngresosCostos.funciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.formularios
{
    public class FrmUsuario : IForm
    {
        public const string frmUsuarioID = "RGUSUARIO";
        int rowselect;

        SAPbouiCOM.Form oForm;
        SAPbouiCOM.DBDataSource DSUsuario;
        SAPbouiCOM.DBDataSource DSAlmacen;
        SAPbouiCOM.Matrix MtxAlmacen;
        //SAPbouiCOM.ComboBox CboPerfil;
        SAPbouiCOM.UserDataSource DSPerfilDescripcion;
        //SAPbouiCOM.UserDataSource DSAlmacenDescripcion;

        public FrmUsuario(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmUsuario, frmUsuarioID);
            if (oForm != null)
            {
                oForm.Visible = true;
                dictionary.Add(oForm.UniqueID, this);
                BarraEstado.mostrarMensajeExito("formulario Usuario creado con exito");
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
                    if (itemEvent.ItemUID.Equals("1") && oForm.Mode == SAPbouiCOM.BoFormMode.fm_UPDATE_MODE)
                    {
                        var codigonuevo = DSUsuario.GetValue("Code", 0);
                        var nroentrada = DSUsuario.GetValue("DocEntry", 0);

                        SAPbobsCOM.Recordset oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        oRS.DoQuery("SELECT \"Code\" FROM \"@MSSRG_USUARIO\" WHERE \"DocEntry\" = " + nroentrada);
                        if (oRS.RecordCount > 0)
                        {
                            var codigoactual = oRS.Fields.Item("Code").Value;
                            if (!codigonuevo.Equals(codigoactual))
                            {
                                BarraEstado.mostrarError("No se puede actualizar el codigo");
                                response = false;
                            }
                        }
                    }

                    if (itemEvent.ItemUID.Equals("Item_16"))
                    {
                        DSAlmacen.InsertRecord(DSAlmacen.Size);
                        DSAlmacen.SetValue("U_MSSRG_CODALM", DSAlmacen.Size - 1, string.Empty);
                        DSAlmacen.SetValue("U_MSSRG_DESALM", DSAlmacen.Size - 1, string.Empty);
                        MtxAlmacen.LoadFromDataSource();
                    }

                    if (itemEvent.ItemUID.Equals("Item_4"))
                    {
                        List<int> indexes = new List<int>();
                        for (int i = 1; i <= MtxAlmacen.RowCount; i++)
                        {
                            if (MtxAlmacen.IsRowSelected(i))
                                indexes.Add(i);
                        }

                        if (indexes.Count > 0)
                        {
                            int counter = 0;
                            while (counter <= indexes.Count)
                            {
                                for (int i = 1; i <= MtxAlmacen.RowCount; i++)
                                {
                                    if (MtxAlmacen.IsRowSelected(i))
                                    {
                                        MtxAlmacen.DeleteRow(i);
                                        break;
                                    }
                                }

                                counter++;
                            }

                            if (oForm.Mode == SAPbouiCOM.BoFormMode.fm_OK_MODE)
                                oForm.Mode = SAPbouiCOM.BoFormMode.fm_UPDATE_MODE;

                            MtxAlmacen.FlushToDataSource();
                        }
                    }

                    if (itemEvent.ItemUID.Equals("Item_14"))
                    {
                        FrmPerfil formPerfil = new FrmPerfil(Aplicacion.addonForms);
                        formPerfil.buscarRegistro(DSUsuario.GetValue("U_MSSRG_PERFIL",0));
                        response = false;
                    }
                }
                else
                {
                    if (itemEvent.ItemUID.Equals("Item_5") && itemEvent.EventType == SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST)
                    {
                        var selectedObject = ((SAPbouiCOM.IChooseFromListEvent)itemEvent).SelectedObjects;
                        if(selectedObject != null)
                        {
                            DSPerfilDescripcion.Value = selectedObject.GetValue("Name",0);
                        }
                    }

                    if (itemEvent.ItemUID.Equals("Item_15") && itemEvent.EventType == SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST)
                    {
                        //MtxAlmacen.FlushToDataSource();
                        var selectedObject = ((SAPbouiCOM.IChooseFromListEvent)itemEvent).SelectedObjects;
                        if (selectedObject != null)
                        {
                            //DSAlmacenDescripcion.Value = selectedObject.GetValue("WhsName", 0);
                            //MtxAlmacen.SetCellWithoutValidation(0, "U_MSSRG_DESALM", selectedObject.GetValue("WhsName", 0));
                            //(MtxAlmacen.Columns.Item(1).Cells.Item(1).Specific).value = selectedObject.GetValue("WhsName", 0);
                            //MtxAlmacen.Columns.Item("U_MSSRG_DESALM").Cells.Item(1).Specific.Value = "RRR";
                            //DSAlmacen.SetValue("U_MSSRG_DESALM", itemEvent.Row-1, selectedObject.GetValue("WhsName", 0));
                            // MtxAlmacen.LoadFromDataSource();
                            DSAlmacen.SetValue("U_MSSRG_CODALM", itemEvent.Row - 1, selectedObject.GetValue("WhsCode", 0).ToString().Trim());
                            DSAlmacen.SetValue("U_MSSRG_DESALM", itemEvent.Row - 1, selectedObject.GetValue("WhsName", 0).ToString().Trim());
                            MtxAlmacen.LoadFromDataSource();
                        }
                    }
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
            var result = true;
            try
            {
                MtxAlmacen.FlushToDataSource();

                if (menuEvent.MenuUID.Equals(MenuAddOn.Menu_AgregarLinea))
                {
                    DSAlmacen.InsertRecord(DSAlmacen.Size);
                    DSAlmacen.SetValue("U_MSSRG_CODALM", DSAlmacen.Size - 1, string.Empty);
                    MtxAlmacen.LoadFromDataSource();
                }

                if (menuEvent.MenuUID.Equals(MenuAddOn.Menu_EliminarLinea))
                {
                    //List<int> indexes = new List<int>();
                    //for (int i = 1; i <= MtxAlmacen.RowCount; i++)
                    //{
                    //    if (MtxAlmacen.IsRowSelected(i))
                    //        indexes.Add(i);
                    //}

                    //if (indexes.Count > 0)
                    //{
                    //    for (int i = 1; i <= MtxAlmacen.RowCount; i++)
                    //    {
                    //        if (MtxAlmacen.IsRowSelected(i))
                    //        {
                    //            MtxAlmacen.DeleteRow(i);
                    //            break;
                    //        }
                    //    }

                    //    MtxAlmacen.FlushToDataSource();
                    //}

                    DSAlmacen.RemoveRecord(rowselect -1);
                    MtxAlmacen.LoadFromDataSource();
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }

            return result;
        }

        public bool HandleRightClickEvent(SAPbouiCOM.ContextMenuInfo menuInfo)
        {
            bool result = true;
            try
            {
                rowselect = menuInfo.Row;
                SAPbouiCOM.MenuItem omenuitem = Aplicacion.SBO_Application.Menus.Item("1280"); //id del meno Datos
                SAPbouiCOM.Menus omenus = omenuitem.SubMenus;

                if (menuInfo.ItemUID.Equals("Item_15") && menuInfo.ColUID.Equals("#") && oForm.Mode != SAPbouiCOM.BoFormMode.fm_FIND_MODE && menuInfo.BeforeAction)
                {
                    SAPbouiCOM.MenuCreationParams oCreatePackage = Aplicacion.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams);
                    
                    if(!omenus.Exists(MenuAddOn.Menu_AgregarLinea))
                    {
                        oCreatePackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
                        oCreatePackage.UniqueID = MenuAddOn.Menu_AgregarLinea;
                        oCreatePackage.String = "Agregar Linea";
                        oCreatePackage.Position = 100;
                        oCreatePackage.Enabled = true;
                        omenus.AddEx(oCreatePackage);
                    }

                    if (!omenus.Exists(MenuAddOn.Menu_EliminarLinea))
                    {
                        oCreatePackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
                        oCreatePackage.UniqueID = MenuAddOn.Menu_EliminarLinea;
                        oCreatePackage.String = "Eliminar Linea";
                        oCreatePackage.Position = 101;
                        oCreatePackage.Enabled = true;
                        omenus.AddEx(oCreatePackage);
                    }
                }
                else if (menuInfo.ItemUID.Equals("Item_15") && !menuInfo.BeforeAction)
                {

                    if(omenus.Exists(MenuAddOn.Menu_AgregarLinea))
                    {
                        omenus.RemoveEx(MenuAddOn.Menu_AgregarLinea);
                    }

                    if (omenus.Exists(MenuAddOn.Menu_EliminarLinea))
                    {
                        omenus.RemoveEx(MenuAddOn.Menu_EliminarLinea);
                    }
                }
            }
            catch(Exception ex)
            {
                result = false;
                BarraEstado.mostrarError(ex.Message);
            }
            
            return result;
        }

        public void iniciarValoresPorDefecto()
        {
            //throw new NotImplementedException();
            DSAlmacen.Clear();
            DSAlmacen.InsertRecord(DSAlmacen.Size);
            DSAlmacen.SetValue("U_MSSRG_CODALM", DSAlmacen.Size - 1, string.Empty);
            DSAlmacen.SetValue("U_MSSRG_DESALM", DSAlmacen.Size - 1, string.Empty);
            MtxAlmacen.LoadFromDataSource();
            MtxAlmacen.AutoResizeColumns();
            //DSPerfilDescripcion.Value = "";
            //cargar combo
            //var res = new List<UsuarioPerfil>();
            //SAPbobsCOM.Recordset mRS = null;

            //mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            //mRS.DoQuery("SELECT \"DocEntry\", \"Code\", \"Name\" from \"@MSSRG_PERFIL\" order by \"DocEntry\"");

            //if (mRS.RecordCount > 0)
            //{
            //    while (!mRS.EoF)
            //    {
            //        CboPerfil.ValidValues.Add(mRS.Fields.Item("Code").Value.ToString().Trim(), mRS.Fields.Item("Name").Value.ToString().Trim());
            //        mRS.MoveNext();
            //    }
            //}
        }

        public void instanciarObjetosUI()
        {
            //throw new NotImplementedException();
            MtxAlmacen = oForm.Items.Item("Item_15").Specific;
            //CboPerfil = oForm.Items.Item("Item_19").Specific;
            DSUsuario = oForm.DataSources.DBDataSources.Item("@MSSRG_USUARIO");
            DSAlmacen = oForm.DataSources.DBDataSources.Item("@MSSRG_USUARIO1");
            DSPerfilDescripcion = oForm.DataSources.UserDataSources.Item("UD_0");
            //DSAlmacenDescripcion = oForm.DataSources.UserDataSources.Item("UD_1");
        }
    }
}
