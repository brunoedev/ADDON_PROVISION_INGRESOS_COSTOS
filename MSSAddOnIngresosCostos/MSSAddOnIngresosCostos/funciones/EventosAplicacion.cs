using MSSAddOnIngresosCostos.bl;
using MSSAddOnIngresosCostos.entity;
using MSSAddOnIngresosCostos.formularios;
using MSSAddOnIngresosCostos.modelos;
using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace MSSAddOnIngresosCostos.funciones
{
    public class EventosAplicacion
    {
        internal static void application_AppEvent(BoAppEventTypes EventType)
        {
            switch (EventType)
            {
                case SAPbouiCOM.BoAppEventTypes.aet_CompanyChanged:
                    Aplicacion.SBO_Company.Disconnect();
                    Environment.Exit(0);
                    break;
                case SAPbouiCOM.BoAppEventTypes.aet_ServerTerminition:
                    Aplicacion.SBO_Company.Disconnect();
                    Environment.Exit(0);
                    break;
                case SAPbouiCOM.BoAppEventTypes.aet_ShutDown:
                    Aplicacion.SBO_Company.Disconnect();
                    Environment.Exit(0);
                    break;
            }
        }

        internal static void application_MenuEvent(ref MenuEvent pVal, out bool BubbleEvent)
        {
            var result = true;

            SAPbouiCOM.MenuItem oMenuItem;
            SAPbouiCOM.Menus oMenus;
            string menuCode = string.Empty;

            if (pVal.BeforeAction)
            {
                SAPbouiCOM.MenuCreationParams oCreationPackage = null;
                oCreationPackage = Aplicacion.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams);
                oMenuItem = Aplicacion.SBO_Application.Menus.Item("1280");
                oMenus = oMenuItem.SubMenus;

                /* if (oMenus.Exists(Constantes.Menu_AgregarLinea))
                    oMenus.RemoveEx(Constantes.Menu_AgregarLinea);

                if (oMenus.Exists(Constantes.Menu_EliminarLinea))
                    oMenus.RemoveEx(Constantes.Menu_EliminarLinea); */


                switch (pVal.MenuUID)
                {
                    case "menuPCosto":
                        new FrmPCosto(Aplicacion.addonForms);
                        break;
                    case "menuPIngreso":
                        new FrmPIngreso(Aplicacion.addonForms);
                        break;
                    case "menuRIngreso":
                        new FrmRepIngreso(Aplicacion.addonForms);
                        break;
                    case "menuRCosto":
                        new FrmRepCosto(Aplicacion.addonForms);
                        break;
                    case "menuRevAsi":
                        new FrmRevertirAsiento(Aplicacion.addonForms);
                        break;
                    case "menuConfig":
                        new FrmConfiguracion(Aplicacion.addonForms);
                        break;
                    case "menuRVenc":
                        new FrmRepVencidos(Aplicacion.addonForms);
                        break;
                    case "menuRError":
                        new FrmRepError(Aplicacion.addonForms);
                        break;
                    default:
                        break;
                }
            }
            else
            {
                /*switch (pVal.MenuUID)
                {
                    case FormName.MENU_SOCIO_NEGOCIOS:
                        FrmSocioNegocios socios = new FrmSocioNegocios(formOpen);
                        break;
                    default:
                        break;
                }  */
            }

            // Control "Crear" de la barra de herramientas || Control "Buscar" de la barra de herramientas
            if (pVal.MenuUID == MenuAddOn.Menu_Crear || pVal.MenuUID == MenuAddOn.Menu_Buscar
                || pVal.MenuUID == MenuAddOn.Registro_Datos_Anterior || pVal.MenuUID == MenuAddOn.Registro_Datos_Siguiente
                || pVal.MenuUID == MenuAddOn.Primer_Registro_Datos || pVal.MenuUID == MenuAddOn.Ultimo_Registro_Datos)
            {
                var mForm = Aplicacion.SBO_Application.Forms.ActiveForm;
                if (Aplicacion.addonForms.ContainsKey(mForm.UniqueID))
                    Aplicacion.addonForms[mForm.UniqueID].HandleMenuDataEvents(pVal);
            }

            //Controles basados en el menu "Click derecho"
            if (pVal.MenuUID == MenuAddOn.Menu_AgregarLinea || pVal.MenuUID == MenuAddOn.Menu_EliminarLinea)
            {
                if (pVal.BeforeAction)
                {
                    var mForm = Aplicacion.SBO_Application.Forms.ActiveForm;
                    if (Aplicacion.addonForms.ContainsKey(mForm.UniqueID))
                        result = Aplicacion.addonForms[mForm.UniqueID].HandleMenuDataEvents(pVal);
                }
            }

            BubbleEvent = result;
        }

        internal static void application_ItemEvent(string FormUID, ref ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_LOAD && !pVal.BeforeAction)
            {

                if (pVal.FormType == Int32.Parse("143"))
                {

                    SAPbouiCOM.Form frm = Aplicacion.SBO_Application.Forms.Item(FormUID);
                    SAPbouiCOM.Button oButton = null;
                    SAPbouiCOM.Item oItem = frm.Items.Add("-100", SAPbouiCOM.BoFormItemTypes.it_BUTTON);

                    oItem.Left = frm.Items.Item("2").Left + frm.Items.Item("2").Width + 10;
                    oItem.Width = 150;
                    oItem.Top = frm.Items.Item("2").Top;
                    oItem.Height = 20;
                    oItem.FromPane = 0;
                    oItem.ToPane = 0;

                    oButton = ((SAPbouiCOM.Button)(oItem.Specific));
                    oButton.Caption = "Generar Asiento de Provision";

                }

            }

            if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED && pVal.FormType == Int32.Parse("143") && !pVal.Before_Action && pVal.ItemUID == "-100")
            {
                SAPbouiCOM.Form frm = Aplicacion.SBO_Application.Forms.Item(FormUID);
                SAPbouiCOM.DBDataSource dBDataSource = null;
                dBDataSource = frm.DataSources.DBDataSources.Item("OPDN");

                var xd = dBDataSource.GetValue("U_MSS_IC_NRAEE", 0);

                if (string.IsNullOrEmpty(dBDataSource.GetValue("U_MSS_IC_NRAEE", 0)))
                {
                    string docentry = dBDataSource.GetValue("DocEntry", 0);

                    SAPbobsCOM.Recordset mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    mRS.DoQuery("DELETE FROM \"@MSSIC_PINGCOS\" " +
                                " WHERE \"U_MSSIC_NUMOP\" = '" + docentry + "' " +
                                " AND \"U_MSSIC_TDOCU\" = 'CEM' ");

                    //if (Aplicacion.SBO_Company.InTransaction)
                    //    Aplicacion.SBO_Company.EndTransaction(BoWfTransOpt.wf_RollBack);

                    IniciargenerarAsientoGasto(Int32.Parse(dBDataSource.GetValue("DocEntry", 0)));
                }


            }

            if (Aplicacion.addonForms.ContainsKey(FormUID))
                BubbleEvent = Aplicacion.addonForms[FormUID].HandleItemEvents(pVal);
        }
        private static void IniciargenerarAsientoGasto(int docentryentrada)
        {

            int CantidadDecimalesGeneral = Consultas.DecimalesImportes();
            string SimboloMonedaSOL = MaestraMoneda.SOL();
            string SimboloMonedaUSD = MaestraMoneda.USD();

            //int countInventariado = 0;

            //SAPbobsCOM.Recordset mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            //mRS.DoQuery("SELECT COUNT(A.\"InvntItem\") AS \"INVENTARIADO\" FROM OPDN D " +
            //                        " INNER JOIN PDN1 L ON D.\"DocEntry\" = L.\"DocEntry\" " +
            //                        " INNER JOIN OITM A ON L.\"ItemCode\" = A.\"ItemCode\"  " +
            //                        " WHERE  D.\"DocEntry\" = '" + docentryentrada + "' " +
            //                        " AND A.\"InvntItem\" = 'Y'");

            //if (mRS.RecordCount > 0)
            //{
            //    countInventariado = Convert.ToInt32(mRS.Fields.Item("INVENTARIADO").Value.ToString().Trim());
            //}

            //if (countInventariado == 0)
            //{
            GenerarAsientoGasto(docentryentrada, SimboloMonedaSOL, SimboloMonedaUSD, CantidadDecimalesGeneral);
            //}
            //else
            //{
            //    BarraEstado.mostrarMensaje("Se encontro artículo inventariable dentro de la entrada, no se generará asiento de provisión de gasto.");
            //}
        }

        internal static void application_FormDataEvent(ref BusinessObjectInfo BusinessObjectInfo, out bool BubbleEvent)
        {
            BubbleEvent = true;

            if (BusinessObjectInfo.ActionSuccess)
            {
                if (BusinessObjectInfo.EventType == BoEventTypes.et_FORM_DATA_ADD)
                {
                    if (BusinessObjectInfo.FormTypeEx == "143")
                    {
                        try
                        {
                            string xmldoc = BusinessObjectInfo.ObjectKey.ToString();
                            var XDoc = new XmlDocument();
                            XDoc.LoadXml(xmldoc);
                            int docentryentrada = Int32.Parse(XDoc.DocumentElement?.LastChild?.InnerText.ToString());

                            string estadoCancelacion = ObtenerEstadoCancelacionEntrada(docentryentrada);

                            //IniciargenerarAsientoGasto(docentryentrada);

                            if (estadoCancelacion == "N")
                            {
                                IniciargenerarAsientoGasto(docentryentrada);
                            }
                            else if (estadoCancelacion == "C")
                            {
                                int docEntryOriginal = ObtenerDocEntryOriginalDesdeCancelacion(docentryentrada);

                                if (docEntryOriginal > 0)
                                {
                                    UpdateStatusCancelacion(docEntryOriginal);
                                }
                            }
                        }
                        catch (Exception ex) { }
                        finally
                        {

                        }
                    }
                    else if (BusinessObjectInfo.FormTypeEx == "141")
                    {
                        try
                        {
                            string xmldoc = BusinessObjectInfo.ObjectKey.ToString();
                            var XDoc = new XmlDocument();
                            XDoc.LoadXml(xmldoc);
                            int docentryentrada = Int32.Parse(XDoc.DocumentElement?.LastChild?.InnerText.ToString());

                            ActualizarEntradabaseAPendiente(docentryentrada);
                        }
                        catch (Exception ex) { }
                        finally
                        {

                        }
                    }
                    else if (BusinessObjectInfo.FormTypeEx == "133")
                    {
                        try
                        {
                            string xmldoc = BusinessObjectInfo.ObjectKey.ToString();
                            var XDoc = new XmlDocument();
                            XDoc.LoadXml(xmldoc);
                            int docentryorden = Int32.Parse(XDoc.DocumentElement?.LastChild?.InnerText.ToString());

                            ActualizarOrdenbaseAPendiente(docentryorden);
                        }
                        catch (Exception ex) { }
                        finally
                        {

                        }
                    }
                }
            }

        }

        private static void UpdateStatusCancelacion(int docEntryCancelacion)
        {
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                mRS = (SAPbobsCOM.Recordset)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRS.DoQuery($@"UPDATE ""@MSSIC_PINGCOS"" 
                   SET ""U_MSSIC_ESTAD"" = 'P', 
                       ""U_MSSIC_TDOCU"" = 'CEM'
                   WHERE ""U_MSSIC_NUMOP"" IN ({docEntryCancelacion})");

                // return 0;
            }
            catch
            {
                // return 0;
            }
            finally
            {
                if (mRS != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(mRS);
                    mRS = null;
                }
            }
        }

        private static int ObtenerDocEntryOriginalDesdeCancelacion(int docEntryCancelacion)
        {
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery($@" SELECT TOP 1 ""BaseEntry""
                            FROM PDN1
                            WHERE ""DocEntry"" = {docEntryCancelacion}
                              AND ""BaseType"" = 20
                        ");

                if (mRS.RecordCount > 0)
                {
                    return Convert.ToInt32(mRS.Fields.Item("BaseEntry").Value);
                }

                return 0;
            }
            catch
            {
                return 0;
            }
            finally
            {
                if (mRS != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(mRS);
                    mRS = null;
                }
            }
        }

        private static string ObtenerEstadoCancelacionEntrada(int docEntry)
        {
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery($@" SELECT ""CANCELED""
                            FROM OPDN
                            WHERE ""DocEntry"" = {docEntry}
                        ");

                if (mRS.RecordCount > 0)
                {
                    return mRS.Fields.Item("CANCELED").Value.ToString().Trim();
                }

                return "";
            }
            catch
            {
                return "";
            }
            finally
            {
                if (mRS != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(mRS);
                    mRS = null;
                }
            }
        }

        private static string ObtenerTipoCambioDIA(string fechacontabilizacion)
        {
            string fechasel = fechacontabilizacion;
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"Rate\" FROM \"ORTT\" WHERE \"Currency\" = '" + MaestraMoneda.USD() + "' AND \"RateDate\" = '" + fechasel + "'");

            if (mRS.RecordCount > 0)
            {
                return mRS.Fields.Item("Rate").Value.ToString().Trim();
            }
            else
            {
                BarraEstado.mostrarError("No se tiene registro del tipo de cambio para la fecha seleccionada");
                return null;
            }
        }
        private static void ActualizarEntradabaseAPendiente(int docentryfactura)
        {
            SAPbobsCOM.Recordset mRS = null;
            try
            {

                mRS = (SAPbobsCOM.Recordset)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                string query = $@"SELECT DISTINCT PCH1.""BaseEntry"", PCH1.""BaseType"", OPCH.""CANCELED"" FROM ""PCH1"" JOIN OPCH ON PCH1.""DocEntry"" = OPCH.""DocEntry"" WHERE  OPCH.""DocEntry"" = {docentryfactura}";
                mRS.DoQuery(query);

                List<string> entradasList = new List<string>();

                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        if (mRS.Fields.Item("BaseType").Value.ToString().Trim() == "20")
                        {
                            entradasList.Add(mRS.Fields.Item("BaseEntry").Value.ToString().Trim());
                        }
                        mRS.MoveNext();
                    }
                }

                // Convertimos la lista a una cadena separada por comas
                string entradas = string.Join(",", entradasList);

                // Solo hacemos el update si hay entradas
                if (!string.IsNullOrEmpty(entradas))
                {
                    mRS = (SAPbobsCOM.Recordset)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    mRS.DoQuery($@"UPDATE ""@MSSIC_PINGCOS"" 
                   SET ""U_MSSIC_ESTAD"" = 'S', 
                       ""U_MSSIC_TDOCU"" = 'CEM'
                   WHERE ""U_MSSIC_NUMOP"" IN ({entradas})");
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
            finally
            {

            }
        }

        private static void ActualizarOrdenbaseAPendiente(int docentryfactura)
        {
            SAPbobsCOM.Recordset mRS = null;
            try
            {

                mRS = (SAPbobsCOM.Recordset)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                string query = $@"SELECT DISTINCT INV1.""BaseEntry"", INV1.""BaseType"", OINV.""CANCELED"" FROM ""INV1"" JOIN OINV ON INV1.""DocEntry"" = OINV.""DocEntry"" WHERE  OINV.""DocEntry"" = {docentryfactura}";
                mRS.DoQuery(query);

                List<string> ordenesList = new List<string>();

                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        if (mRS.Fields.Item("BaseType").Value.ToString().Trim() == "17")
                        {
                            ordenesList.Add(mRS.Fields.Item("BaseEntry").Value.ToString().Trim());
                        }
                        mRS.MoveNext();
                    }
                }

                // Convertimos la lista a una cadena separada por comas
                string ordenes = string.Join(",", ordenesList);

                // Solo hacemos el update si hay entradas
                if (!string.IsNullOrEmpty(ordenes))
                {
                    mRS = (SAPbobsCOM.Recordset)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    mRS.DoQuery($@"UPDATE ""@MSSIC_PINGCOS"" 
                   SET ""U_MSSIC_ESTAD"" = 'F', 
                       ""U_MSSIC_TDOCU"" = 'IEM'
                   WHERE ""U_MSSIC_NUMOP"" IN ({ordenes})");
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
            finally
            {

            }
        }

        private static void GenerarAsientoGasto(int docentryentrada, string SimboloMonedaSOL, string SimboloMonedaUSD, int CantidadDecimalesGeneral)
        {
            SAPbobsCOM.Recordset mRS = null;
            SAPbobsCOM.Recordset mRSFact = null;
            SAPbobsCOM.Recordset mRSEntrada = null;
            SAPbobsCOM.Recordset mRSUltimosCodigos = null;
            List<OperacionDE> lstoperaciones = new List<OperacionDE>();
            List<OperacionDE> lstoperacionesdetalle = new List<OperacionDE>();
            GeneralService oGeneralServiceMSSIC_PINGCOS = null;
            GeneralService oGeneralServiceMSSIC_COMENT = null;
            GeneralData oGeneralDataMSSIC_PINGCOS = null;
            GeneralData oGeneralDataMSSIC_COMENT = null;
            try
            {
                Aplicacion.SBO_Company.StartTransaction();
                List<CentroCostoDE> lstCentroCosto = new List<CentroCostoDE>();
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRS.DoQuery("SELECT \"OcrCode\", \"OcrName\" FROM \"OOCR\"");

                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        CentroCostoDE centro = new CentroCostoDE();
                        centro.code = mRS.Fields.Item("OcrCode").Value.ToString().Trim();
                        centro.descripcion = mRS.Fields.Item("OcrName").Value.ToString().Trim();
                        lstCentroCosto.Add(centro);
                        mRS.MoveNext();
                    }
                }
                string fechacontabilizacionentrada = "";
                string monedaentrada = "";
                string tipocambio = "";

                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRSFact = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRSEntrada = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRSUltimosCodigos = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                string queryobtenerentrada = string.Format(@" SELECT ""DocRate"" , YEAR(""DocDate"") as ""ANIO"", MONTH(""DocDate"") as ""MES"", ""DocCur"", ""UserSign"", ""CardCode"" FROM OPDN WHERE ""DocEntry"" = {0} ", docentryentrada);

                mRSEntrada.DoQuery(queryobtenerentrada);

                if (monedaentrada == MaestraMoneda.SOL())
                { tipocambio = ObtenerTipoCambioDIA(fechacontabilizacionentrada); }
                else tipocambio = mRSEntrada.Fields.Item("DocRate").Value.ToString();
                lstoperacionesdetalle = OperacionesXSJS.ListaOperacionesXSJSxEntrada(mRSEntrada.Fields.Item("ANIO").Value.ToString(), mRSEntrada.Fields.Item("MES").Value.ToString(),
                    mRSEntrada.Fields.Item("DocCur").Value.ToString(), "C", mRSEntrada.Fields.Item("UserSign").Value.ToString(), mRSEntrada.Fields.Item("CardCode").Value.ToString(), SimboloMonedaSOL, lstCentroCosto, docentryentrada.ToString());

                if (lstoperacionesdetalle.Count() > 0)
                {
                    lstoperaciones = lstoperacionesdetalle
                        .GroupBy(l => l.docentrydoc)
                        .Select(cl => new OperacionDE
                        {
                            code = cl.First().code,
                            periodo = cl.First().periodo,
                            registro = cl.First().registro,
                            docentrydoc = cl.First().docentrydoc,
                            numdoc = cl.First().numdoc,
                            tipodoc = cl.First().tipodoc,
                            clieprov = cl.First().clieprov,
                            razonsocial = cl.First().razonsocial,
                            moneda = cl.First().moneda,
                            fechadoc = cl.First().fechadoc,
                            fechaconta = cl.First().fechaconta,
                            fechadev = cl.First().fechadev,
                            monto_sol = cl.Sum(x => x.monto_sol),
                            base_imp_sol = cl.Sum(x => x.base_imp_sol),
                            saldo_sol = cl.Sum(c => c.saldo_sol),
                            igv_sol = cl.Sum(c => c.igv_sol),
                            igv_saldo_sol = cl.Sum(c => c.igv_saldo_sol),
                            monto_usd = cl.Sum(x => x.monto_usd),
                            base_imp_usd = cl.Sum(x => x.base_imp_usd),
                            saldo_usd = cl.Sum(c => c.saldo_usd),
                            igv_usd = cl.Sum(x => x.igv_usd),
                            igv_saldo_usd = cl.Sum(c => c.igv_saldo_usd),
                            procesado = cl.First().procesado,
                            estado = cl.First().estado,
                            asiento = cl.First().asiento,
                            //asientorev = cl.First().asientorev,
                            comentario = cl.First().comentario,
                            usuario_doc = cl.First().usuario_doc,
                            comentariodoc = cl.First().comentariodoc,
                            DocStatus = cl.First().DocStatus,
                            CANCELED = cl.First().CANCELED

                        }).ToList();

                    if (lstoperaciones.Count > 0)
                    {
                        int transidasiento = 0;
                        foreach (OperacionDE item in lstoperaciones)
                        {
                            item.monto_sol = lstoperaciones.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.monto_sol);
                            item.base_imp_sol = lstoperaciones.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.base_imp_sol);
                            item.igv_sol = lstoperaciones.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.igv_sol);
                            item.monto_usd = lstoperaciones.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.monto_usd);
                            item.base_imp_usd = lstoperaciones.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.base_imp_usd);
                            item.igv_usd = lstoperaciones.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.igv_usd);

                            transidasiento = GenerarAsientos(ArmarAsientos(lstoperacionesdetalle, SimboloMonedaSOL, tipocambio, SimboloMonedaUSD, CantidadDecimalesGeneral, lstoperaciones), lstoperaciones, SimboloMonedaSOL, SimboloMonedaUSD);

                            if (transidasiento == 0 && Aplicacion.SBO_Company.InTransaction)
                                Aplicacion.SBO_Company.EndTransaction(BoWfTransOpt.wf_RollBack);

                            if (transidasiento != 0)
                            {
                                oGeneralServiceMSSIC_PINGCOS = (GeneralService)Aplicacion.SBO_Company.GetCompanyService().GetGeneralService("MSSIC_PINGCOS");
                                oGeneralDataMSSIC_PINGCOS = (GeneralData)oGeneralServiceMSSIC_PINGCOS.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_PERIO", item.periodo);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MONED", item.moneda);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_NASIE", transidasiento.ToString());
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_PROIC", "C");
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_NUMOP", item.docentrydoc);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_NUMDO", item.numdoc);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_TDOCU", item.tipodoc);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_CCLPR", item.clieprov);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_NCLPR", item.razonsocial);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_FEDOC", item.fechadoc.ToString());
                                //oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_FVUE", item.fechaVuelo.ToString());
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_FECONT", item.fechaconta.ToString());
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_FEDEV", item.fechadev.ToString());

                                if (item.moneda == SimboloMonedaSOL)
                                {
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MONTON", item.monto_sol.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_BASEIN", item.base_imp_sol.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SALDON", item.saldo_sol.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MOIGVN", item.igv_sol.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SAIGVN", item.igv_saldo_sol.ToString());
                                }
                                else
                                {
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MONTON", item.monto_usd.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_BASEIN", item.base_imp_usd.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SALDON", item.saldo_usd.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MOIGVN", item.igv_usd.ToString());
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SAIGVN", item.igv_saldo_usd.ToString());
                                }

                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_PROCE", item.procesado);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_ESTAD", item.estado);
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_COMEN", item.comentario ?? "");
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_USUDO", item.usuario_doc);
                                //oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_COMDOC", item.comentariodoc ?? "");

                                string comentario = item.comentariodoc ?? string.Empty;
                                oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_COMDOC", comentario.Length > 249 ? comentario.Substring(0, 249) : comentario);

                                //DETALLE
                                foreach (OperacionDE detalle in lstoperacionesdetalle.Where(o => o.docentrydoc == item.docentrydoc))
                                {
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_CODART", detalle.itemcode);
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DESART", detalle.itemdescripcion);
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_TIPMOV", detalle.tipomovimiento);
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_CTACON", detalle.AcctCode);
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DIMEN1", detalle.OcrCode ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DIMEN2", detalle.OcrCode2 ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DIMEN3", detalle.OcrCode3 ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DIMEN4", detalle.OcrCode4 ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DIMEN5", detalle.OcrCode5 ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DESDIM", detalle.OcrDescripcion ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DESDIM2", detalle.OcrDescripcion2 ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DESDIM3", detalle.OcrDescripcion3 ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DESDIM4", detalle.OcrDescripcion4 ?? "");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_DESDIM5", detalle.OcrDescripcion5 ?? "");

                                    if (item.moneda == SimboloMonedaSOL)
                                    {
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MONTON", detalle.monto_sol.ToString());
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_BASEIN", detalle.base_imp_sol.ToString());
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MOIGVN", detalle.igv_sol.ToString());

                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SALDON", detalle.saldo_sol.ToString());
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SAIGVN", detalle.igv_saldo_sol.ToString());
                                    }
                                    else
                                    {
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MONTON", detalle.monto_usd.ToString());
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_BASEIN", detalle.base_imp_usd.ToString());
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_MOIGVN", detalle.igv_usd.ToString());

                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SALDON", detalle.saldo_usd.ToString());
                                        oGeneralDataMSSIC_PINGCOS.SetProperty("U_MSSIC_SAIGVN", detalle.igv_saldo_usd.ToString());
                                    }

                                    mRSUltimosCodigos.DoQuery(@"select MAX(TO_INT(""Code"")) + 1 from ""@MSSIC_PINGCOS""");
                                    oGeneralDataMSSIC_PINGCOS.SetProperty("Code", mRSUltimosCodigos.Fields.Item(0).Value.ToString());
                                    oGeneralServiceMSSIC_PINGCOS.Add(oGeneralDataMSSIC_PINGCOS);
                                }

                                //comentarios
                                if (item.comentario != "" && item.estado == ListValues.EST_SINP)
                                {
                                    oGeneralServiceMSSIC_COMENT = (GeneralService)Aplicacion.SBO_Company.GetCompanyService().GetGeneralService("MSSIC_COMENT");
                                    oGeneralDataMSSIC_COMENT = (GeneralData)oGeneralServiceMSSIC_PINGCOS.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

                                    oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_NUMOP", item.docentrydoc);
                                    oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_TDOCU", item.tipodoc);
                                    oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_CCLPR", item.clieprov);
                                    oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_FEDOC", item.fechadoc.ToString("yyyyMMdd"));

                                    if (item.moneda == SimboloMonedaSOL)
                                    {
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_MONTO", item.monto_sol.ToString());
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_BASEI", item.base_imp_sol.ToString());
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_IGV", item.igv_sol.ToString());
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_SALDO", item.saldo_sol.ToString());
                                    }
                                    else
                                    {
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_MONTO", item.monto_usd.ToString());
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_BASEI", item.base_imp_usd.ToString());
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_IGV", item.igv_usd.ToString());
                                        oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_SALDO", item.saldo_usd.ToString());
                                    }

                                    oGeneralDataMSSIC_COMENT.SetProperty("U_MSSIC_COMEN", item.comentario);

                                    mRSUltimosCodigos.DoQuery(@"select count(*) + 1 from ""@MSSIC_COMENT""");
                                    oGeneralDataMSSIC_COMENT.SetProperty("Code", mRSUltimosCodigos.Fields.Item(0).Value.ToString());
                                    oGeneralServiceMSSIC_COMENT.Add(oGeneralDataMSSIC_COMENT);
                                }

                            }

                        }

                        if (transidasiento != 0)
                        {
                            string actualizarasientoentrada = string.Format(@" UPDATE OPDN SET ""U_MSS_IC_NRAEE"" = {1} WHERE ""DocEntry"" = {0} ", docentryentrada, transidasiento);
                            mRSEntrada.DoQuery(actualizarasientoentrada);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError(ex.Message);
            }
            finally
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(BoWfTransOpt.wf_Commit);
            }
        }

        private static int GenerarAsientos(List<AsientoContableDE> lstAsientos, List<OperacionDE> lstoperaciones, string SimboloMonedaSOL, string SimboloMonedaUSD)
        {
            try
            {
                BarraEstado.mostrarMensaje("Se esta generando los asientos, este proceso puede demorar... por favor espere");
                bool proceso = true;

                if (lstAsientos.Count > 0)
                {
                    IEnumerable<string> lstnumdoc = lstAsientos.Select(o => o.iddocumento).Distinct();

                    foreach (string item in lstnumdoc)
                    {


                        OperacionDE oper = lstoperaciones.Find(o => o.docentrydoc == item);
                        string fechadoc = oper.fechaconta.ToString("yyyyMMdd");
                        SAPbobsCOM.JournalEntries JournalEntries = null;
                        JournalEntries = null;

                        JournalEntries = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                        JournalEntries.ReferenceDate = Comunes.SetFechaHora(fechadoc, "0000");
                        JournalEntries.TransactionCode = "PRVG";
                        JournalEntries.DueDate = Comunes.SetFechaHora(fechadoc, "0000");
                        JournalEntries.TaxDate = Comunes.SetFechaHora(fechadoc, "0000");
                        JournalEntries.Memo = "Asiento de Provision de Gasto";
                        JournalEntries.Reference = oper.clieprov.ToString();
                        JournalEntries.Reference2 = oper.numdoc.ToString();
                        JournalEntries.UserFields.Fields.Item("U_MSS_IC_PROIC").Value = "Y";
                        JournalEntries.UserFields.Fields.Item("U_MSS_IC_TASIC").Value = ListValues.TA_APC;
                        //JournalEntries.UserFields.Fields.Item("U_MSS_IC_INCIGV").Value = IncluyeIGV ? "Y" : "N";

                        foreach (AsientoContableDE asiento in lstAsientos.Where(o => o.iddocumento == item).OrderBy(x => x.linea).ToList())
                        {
                            int numlinea = asiento.linea;
                            JournalEntries.Lines.SetCurrentLine(numlinea);
                            JournalEntries.Lines.AccountCode = asiento.cuentasociada;
                            if (asiento.linea == 0)
                            {
                                //JournalEntries.Lines.ShortName = asiento.codclienteprov;
                            }

                            if (asiento.moneda == SimboloMonedaSOL)
                            {
                                //JournalEntries.Lines.FCCurrency = asiento.moneda;
                                JournalEntries.Lines.Debit = Convert.ToDouble(asiento.debitoMN);
                                JournalEntries.Lines.Credit = Convert.ToDouble(asiento.creditoMN);
                                //JournalEntries.Lines.DebitSys = Convert.ToDouble(asiento.debitoME);//CONSULTAR
                                //JournalEntries.Lines.CreditSys = Convert.ToDouble(asiento.creditoME);//CONSULTAR
                            }
                            else if (asiento.moneda == SimboloMonedaUSD)
                            {
                                JournalEntries.Lines.FCCurrency = SimboloMonedaUSD;
                                JournalEntries.Lines.Debit = Convert.ToDouble(asiento.debitoMN);
                                JournalEntries.Lines.Credit = Convert.ToDouble(asiento.creditoMN);
                                JournalEntries.Lines.FCDebit = Convert.ToDouble(asiento.debitoME);
                                JournalEntries.Lines.FCCredit = Convert.ToDouble(asiento.creditoME);
                                //JournalEntries.Lines.DebitSys = Convert.ToDouble(asiento.debitoME);//CONSULTAR
                                //JournalEntries.Lines.CreditSys = Convert.ToDouble(asiento.creditoME);//CONSULTAR
                            }
                            JournalEntries.Lines.CostingCode = asiento.centrocosto1;
                            JournalEntries.Lines.CostingCode2 = asiento.centrocosto2;
                            JournalEntries.Lines.CostingCode3 = asiento.centrocosto3;
                            JournalEntries.Lines.CostingCode4 = asiento.centrocosto4;
                            JournalEntries.Lines.CostingCode5 = asiento.centrocosto5;
                            JournalEntries.Lines.ProjectCode = asiento.proyecto;
                            JournalEntries.Lines.Reference1 = asiento.referencia1;
                            JournalEntries.Lines.Reference2 = asiento.referencia2;
                            JournalEntries.Lines.AdditionalReference = asiento.referencia3;
                            JournalEntries.Lines.LineMemo = asiento.comentario;

                            JournalEntries.Lines.UserFields.Fields.Item("U_MSS_RUCSN").Value = asiento.lictradnum;
                            JournalEntries.Lines.UserFields.Fields.Item("U_MSS_NOMSN").Value = asiento.cardname;

                            JournalEntries.Lines.UserFields.Fields.Item("U_MSS_IC_LINUM").Value = asiento.baselinea;
                            JournalEntries.Lines.Add();
                        }
                        string xml = JournalEntries.GetAsXML();
                        if (JournalEntries.Add() != 0)
                        {
                            string error = Aplicacion.SBO_Company.GetLastErrorDescription();
                            BarraEstado.mostrarError(error + " - " + oper.docentrydoc);
                            if (Aplicacion.SBO_Company.InTransaction)
                                Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                            proceso = false;
                            return 0;
                        }
                        else
                        {
                            string docEntry = Aplicacion.SBO_Company.GetNewObjectKey();
                            BarraEstado.mostrarMensajeExito($"Se creó el asiento con éxito {docEntry}");
                            return Int32.Parse(docEntry);
                        }
                    }

                    //Aplicacion.SBO_Application.StatusBar.SetText("Se creó el(los) asiento(s) con éxito", BoMessageTime.bmt_Medium, BoStatusBarMessageType.smt_Success);
                }
                return 0;
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
                return 0;
            }

        }
        private static List<AsientoContableDE> ArmarAsientos(List<OperacionDE> lstoperacionesel, string SimboloMonedaSOL, string tipodecambio, string SimboloMonedaUSD, int CantidadDecimalesGeneral, List<OperacionDE> lstoperacionresumido)
        {
            List<OperacionDE> lstOperSel = new List<OperacionDE>();
            SAPbobsCOM.Recordset mRSUltimosCodigos = null;
            List<AsientoContableDE> lstAsientos = new List<AsientoContableDE>();
            ConfiguracionDE cuentacontable = FrmPCosto.CargarCuentas();

            try
            {
                if (lstoperacionresumido.Count > 0 && cuentacontable != null)
                {
                    foreach (OperacionDE oper in lstoperacionresumido)
                    {
                        bool IncluyeIGV = false;
                        mRSUltimosCodigos = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                        SAPbobsCOM.Recordset mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        mRS.DoQuery("SELECT \"U_MSSIC_IGVCOS\" FROM \"@MSSIC_CONFIG\"");

                        if (mRS.RecordCount > 0)
                        {
                            IncluyeIGV = mRS.Fields.Item("U_MSSIC_IGVCOS").Value.ToString().Trim() == "Y" ? true : false;
                        }

                        lstOperSel = new List<OperacionDE>();
                        lstOperSel = lstoperacionresumido.Where(o => o.docentrydoc == oper.docentrydoc).ToList();

                        AsientoContableDE AsientoDet;
                        Decimal TipoCambio = 0;
                        Decimal montoSOL = 0;
                        Decimal igvSOL = 0;
                        Decimal montobrutoSOL = 0;
                        Decimal montoUSD = 0;
                        Decimal igvUSD = 0;
                        Decimal montobrutoUSD = 0;
                        int lineaasientodet = 0;

                        String monedaOper = lstOperSel.Select(o => o.moneda).FirstOrDefault();
                        TipoCambio = Comunes.SetDecimal(tipodecambio);

                        if (monedaOper == SimboloMonedaSOL)
                        {
                            montoSOL = lstOperSel.Sum(o => o.saldo_sol);
                            igvSOL = lstOperSel.Sum(o => o.igv_saldo_sol);
                            montobrutoSOL = montoSOL - igvSOL;

                            if (IncluyeIGV)
                            {
                                montoSOL = montoSOL + igvSOL;
                            }
                        }
                        else if (monedaOper == SimboloMonedaUSD)
                        {
                            montoUSD = lstOperSel.Sum(o => o.saldo_usd);
                            igvUSD = lstOperSel.Sum(o => o.igv_saldo_usd);
                            igvSOL = igvUSD * TipoCambio;

                            //decimal summonto = lstoperacionesel.Where(o => o.docentrydoc == oper.docentrydoc).Sum(o => o.saldo_usd);
                            //decimal montosoles = decimal.Round(summonto * Tipodecambio, CantidadDecimalesGeneral);
                            decimal montototallineasol = lstoperacionesel.Where(o => o.docentrydoc == oper.docentrydoc).Sum(o => decimal.Round(o.saldo_usd * TipoCambio, CantidadDecimalesGeneral));

                            if (IncluyeIGV)
                            {
                                montoUSD = montoUSD + igvUSD;
                                montoSOL = montototallineasol + igvSOL;
                            }
                            else
                            {
                                montoSOL = montototallineasol;
                            }

                            montobrutoUSD = montoUSD - igvUSD;
                            montobrutoSOL = montoSOL - igvSOL;
                        }
                        else
                        {
                            BarraEstado.mostrarError("Error al detectar la Moneda");
                            return null;
                        }

                        //CUENTA CONTABLE

                        mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        mRS.DoQuery($"SELECT \"LicTradNum\", \"CardName\" FROM \"OCRD\" WHERE \"CardCode\" = '{lstOperSel.Select(o => o.clieprov).FirstOrDefault()}'");
                        string lictradnum = "";
                        string cardname = "";
                        if (mRS.RecordCount > 0)
                        {
                            lictradnum = mRS.Fields.Item("LicTradNum").Value.ToString().Trim();
                            cardname = mRS.Fields.Item("CardName").Value.ToString().Trim();
                        }

                        AsientoDet = new AsientoContableDE();
                        AsientoDet.linea = lineaasientodet;
                        AsientoDet.codclienteprov = lstOperSel.Select(o => o.clieprov).FirstOrDefault();
                        AsientoDet.iddocumento = oper.docentrydoc;
                        AsientoDet.lictradnum = lictradnum;
                        AsientoDet.cardname = cardname;
                        AsientoDet.tipodoc = lstOperSel.Select(o => o.tipodoc).FirstOrDefault();
                        AsientoDet.cuentacodigo = lstOperSel.Select(o => o.clieprov).FirstOrDefault();

                        if (monedaOper == SimboloMonedaSOL)
                        {
                            if (FrmPCosto.ValidaCtaExteriorRelacionado(AsientoDet.codclienteprov))
                            {
                                AsientoDet.cuentasociada = cuentacontable.CtaGastoExtRelVenta_sol;
                            }
                            else
                            {
                                AsientoDet.cuentasociada = cuentacontable.CtaGastoVenta_sol;
                            }
                        }
                        else if (monedaOper == SimboloMonedaUSD)
                        {
                            if (FrmPCosto.ValidaCtaExteriorRelacionado(AsientoDet.codclienteprov))
                            {
                                AsientoDet.cuentasociada = cuentacontable.CtaGastoExtRelVenta_usd;
                            }
                            else
                            {
                                AsientoDet.cuentasociada = cuentacontable.CtaGastoVenta_usd;
                            }
                        }

                        AsientoDet.moneda = monedaOper;
                        if (AsientoDet.tipodoc == ListValues.TD_ENTRADA)
                        {
                            AsientoDet.creditoME = Math.Round(montoUSD, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                            AsientoDet.debitoME = 0;
                            AsientoDet.creditoMN = Math.Round(montoSOL, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                            AsientoDet.debitoMN = 0;
                        }
                        else if (AsientoDet.tipodoc == ListValues.TD_SOLDEV)
                        {
                            AsientoDet.creditoME = Math.Round(montoUSD, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                            AsientoDet.debitoME = 0;
                            AsientoDet.creditoMN = Math.Round(montoSOL, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                            AsientoDet.debitoMN = 0;
                        }
                        AsientoDet.comentario = lstoperacionesel.Where(o => o.docentrydoc == oper.docentrydoc).Select(o => o.comentariodoc).FirstOrDefault();
                        AsientoDet.baselinea = "";
                        lstAsientos.Add(AsientoDet);

                        if (IncluyeIGV)
                        {
                            lineaasientodet = lineaasientodet + 1;
                            //IMPUESTO
                            AsientoDet = new AsientoContableDE();
                            AsientoDet.linea = lineaasientodet;
                            AsientoDet.codclienteprov = lstOperSel.Select(o => o.clieprov).FirstOrDefault();
                            AsientoDet.iddocumento = oper.docentrydoc;
                            AsientoDet.tipodoc = lstOperSel.Select(o => o.tipodoc).FirstOrDefault();
                            if (monedaOper == SimboloMonedaSOL)
                            {
                                AsientoDet.cuentacodigo = cuentacontable.CtaImpuesto_sol;
                                AsientoDet.cuentasociada = cuentacontable.CtaImpuesto_sol;
                            }
                            else if (monedaOper == SimboloMonedaUSD)
                            {
                                AsientoDet.cuentacodigo = cuentacontable.CtaImpuesto_usd;
                                AsientoDet.cuentasociada = cuentacontable.CtaImpuesto_usd;
                            }

                            AsientoDet.moneda = monedaOper;

                            if (AsientoDet.tipodoc == ListValues.TD_ENTRADA)
                            {
                                AsientoDet.debitoME = 0;
                                AsientoDet.creditoME = igvUSD;
                                AsientoDet.debitoMN = 0;
                                AsientoDet.creditoMN = igvSOL;
                            }
                            else if (AsientoDet.tipodoc == ListValues.TD_SOLDEV)
                            {
                                AsientoDet.debitoME = 0;
                                AsientoDet.creditoME = igvUSD;
                                AsientoDet.debitoMN = 0;
                                AsientoDet.creditoMN = igvSOL;
                            }
                            AsientoDet.comentario = lstoperacionesel.Where(o => o.docentrydoc == oper.docentrydoc).Select(o => o.comentariodoc).FirstOrDefault();
                            AsientoDet.baselinea = "";
                            lstAsientos.Add(AsientoDet);
                        }

                        foreach (OperacionDE item in lstoperacionesel.Where(o => o.docentrydoc == oper.docentrydoc).ToList())
                        {
                            if ((item.moneda == SimboloMonedaSOL && item.saldo_sol > 0) || (item.moneda == SimboloMonedaUSD && item.saldo_usd > 0))
                            {
                                lineaasientodet = lineaasientodet + 1;

                                AsientoDet = new AsientoContableDE();
                                AsientoDet.linea = lineaasientodet;
                                AsientoDet.lictradnum = lictradnum;
                                AsientoDet.cardname = cardname;
                                AsientoDet.codclienteprov = lstOperSel.Select(o => o.clieprov).FirstOrDefault();
                                AsientoDet.iddocumento = oper.docentrydoc;
                                AsientoDet.tipodoc = lstOperSel.Select(o => o.tipodoc).FirstOrDefault();
                                AsientoDet.cuentacodigo = FrmPCosto.CuentaContableArticulo(item);
                                AsientoDet.cuentasociada = FrmPCosto.CuentaContableArticulo(item);
                                AsientoDet.moneda = monedaOper;

                                if (AsientoDet.tipodoc == ListValues.TD_ENTRADA)
                                {
                                    if (monedaOper == SimboloMonedaSOL)
                                    {
                                        AsientoDet.debitoME = decimal.Round(item.saldo_usd, CantidadDecimalesGeneral);
                                        AsientoDet.debitoMN = decimal.Round(item.saldo_sol, CantidadDecimalesGeneral);
                                    }
                                    else
                                    {
                                        AsientoDet.debitoME = decimal.Round(item.saldo_usd, CantidadDecimalesGeneral);
                                        AsientoDet.debitoMN = decimal.Round(item.saldo_usd * TipoCambio, CantidadDecimalesGeneral);
                                    }
                                    AsientoDet.creditoME = 0;
                                    AsientoDet.creditoMN = 0;
                                }
                                else if (AsientoDet.tipodoc == ListValues.TD_SOLDEV)
                                {
                                    if (monedaOper == SimboloMonedaSOL)
                                    {
                                        AsientoDet.debitoME = decimal.Round(item.saldo_usd, CantidadDecimalesGeneral);
                                        AsientoDet.debitoMN = decimal.Round(item.saldo_sol, CantidadDecimalesGeneral);
                                    }
                                    else
                                    {
                                        AsientoDet.debitoME = decimal.Round(item.saldo_usd, CantidadDecimalesGeneral);
                                        AsientoDet.debitoMN = decimal.Round(item.saldo_usd * TipoCambio, CantidadDecimalesGeneral);
                                    }
                                    AsientoDet.creditoME = 0;
                                    AsientoDet.creditoMN = 0;
                                }


                                AsientoDet.centrocosto1 = item.OcrCode;
                                AsientoDet.centrocosto2 = item.OcrCode2;
                                AsientoDet.centrocosto3 = item.OcrCode3;
                                AsientoDet.centrocosto4 = item.OcrCode4;
                                AsientoDet.centrocosto5 = item.OcrCode5;
                                AsientoDet.proyecto = item.Project;
                                AsientoDet.referencia1 = item.doc_reference1;// item.razonsocial;
                                AsientoDet.referencia2 = item.doc_reference2;// item.numdoc;
                                AsientoDet.referencia3 = item.doc_reference3;// item.itemdescripcion;
                                AsientoDet.comentario = lstOperSel.Where(o => o.docentrydoc == oper.docentrydoc).Select(o => o.comentariodoc).FirstOrDefault();
                                AsientoDet.baselinea = item.linenum.ToString();
                                lstAsientos.Add(AsientoDet);
                            }

                        }
                    }

                    if (lstAsientos.Count > 0)
                    {
                        GeneralService oGeneralServiceMSSIC_ASIENTOS = null;
                        GeneralData oGeneralDataMSSIC_ASIENTOS = null;

                        oGeneralServiceMSSIC_ASIENTOS = (GeneralService)Aplicacion.SBO_Company.GetCompanyService().GetGeneralService("MSSIC_ASIENTO");
                        oGeneralDataMSSIC_ASIENTOS = (GeneralData)oGeneralServiceMSSIC_ASIENTOS.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

                        bool validacion = true;
                        foreach (AsientoContableDE item in lstAsientos)
                        {
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_NUMOP", item.iddocumento);
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_TDOCU", item.tipodoc);
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_CUCSN", item.cuentacodigo);
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_CUASO", item.cuentasociada);
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_MONED", item.moneda);
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_DEBME", item.debitoME.ToString());
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_CREME", item.creditoME.ToString());
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_DEBMN", item.debitoMN.ToString());
                            oGeneralDataMSSIC_ASIENTOS.SetProperty("U_MSSIC_CREMN", item.creditoMN.ToString());

                            if (item.cuentacodigo == "" || item.cuentasociada == "")
                            {
                                BarraEstado.mostrarError("No se pudo recuperar la Cta Mayor de la Operación: " + item.iddocumento);
                                validacion = false;
                            }
                        }

                        mRSUltimosCodigos.DoQuery(@"select MAX(TO_INT(""Code"")) + 1 from ""@MSSIC_ASIENTO""");

                        oGeneralDataMSSIC_ASIENTOS.SetProperty("Code", mRSUltimosCodigos.Fields.Item(0).Value.ToString());

                        //if (Aplicacion.SBO_Company.InTransaction)
                        //    Aplicacion.SBO_Company.EndTransaction(BoWfTransOpt.wf_RollBack);

                        oGeneralServiceMSSIC_ASIENTOS.Add(oGeneralDataMSSIC_ASIENTOS);

                        return lstAsientos;
                    }
                    else
                    {
                        BarraEstado.mostrarError("No se cargaron correctamente los Asientos, revisar los pasos anteriores");
                        return null;
                    }

                }
                return null;
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
                return null;
            }

        }

        internal static void application_RightClickEvent(ref ContextMenuInfo eventInfo, out bool BubbleEvent)
        {
            //throw new NotImplementedException();
            BubbleEvent = true;

            if (Aplicacion.addonForms.ContainsKey(eventInfo.FormUID))
                BubbleEvent = Aplicacion.addonForms[eventInfo.FormUID].HandleRightClickEvent(eventInfo);
        }



        internal static void inicializarFiltros()
        {
            SAPbouiCOM.EventFilters filtros = new SAPbouiCOM.EventFilters();
            SAPbouiCOM.EventFilter filtroMenu = filtros.Add(SAPbouiCOM.BoEventTypes.et_MENU_CLICK);


            SAPbouiCOM.EventFilter filtroItem = filtros.Add(SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED);
            filtroItem.AddEx(MenuAddOn.MENU_PRINCIPAL_ADDON);
            filtroItem.AddEx(FrmPCosto.frmPCostoID);
            filtroItem.AddEx(FrmPIngreso.frmPIngresoID);
            filtroItem.AddEx(FrmRepCosto.frmRCostoID);
            filtroItem.AddEx(FrmRepVencidos.frmRVencidoID);
            filtroItem.AddEx(FrmRepIngreso.frmRIngresoID);
            filtroItem.AddEx(FrmRepError.frmRErrorID);
            filtroItem.AddEx(FrmRevertirAsiento.frmRevAsiID);
            filtroItem.AddEx(FrmConfiguracion.frmConfigID);
            filtroItem.AddEx("143");

            SAPbouiCOM.EventFilter filtroCFL = filtros.Add(SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST);
            //filtroCFL.AddEx(FrmUsuario.frmUsuarioID);

            SAPbouiCOM.EventFilter filtroRightClick = filtros.Add(SAPbouiCOM.BoEventTypes.et_RIGHT_CLICK);
            //filtroRightClick.AddEx(FrmUsuario.frmUsuarioID);

            //SAPbouiCOM.EventFilter filtroCFL = filtros.Add(SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST);
            //filtroCFL.AddEx(FormName.ASIGNACION_PODER);

            SAPbouiCOM.EventFilter filtroMLP = filtros.Add(SAPbouiCOM.BoEventTypes.et_MATRIX_LINK_PRESSED);
            filtroMLP.AddEx(FrmPCosto.frmPCostoID);
            filtroMLP.AddEx(FrmRepCosto.frmRCostoID);
            filtroMLP.AddEx(FrmPIngreso.frmPIngresoID);
            filtroMLP.AddEx(FrmRepIngreso.frmRIngresoID);
            filtroMLP.AddEx(FrmRepError.frmRErrorID);
            filtroMLP.AddEx(FrmRepVencidos.frmRVencidoID);
            filtroMLP.AddEx(FrmRevertirAsiento.frmRevAsiID);

            //SAPbouiCOM.EventFilter filtroRightClick = filtros.Add(SAPbouiCOM.BoEventTypes.et_RIGHT_CLICK);
            //filtroRightClick.AddEx(FormName.ASIGNACION_PODER);

            SAPbouiCOM.EventFilter filtroFL = filtros.Add(SAPbouiCOM.BoEventTypes.et_FORM_LOAD);
            filtroFL.AddEx("143");

            //SAPbouiCOM.EventFilter filtroLF = filtros.Add(SAPbouiCOM.BoEventTypes.et_LOST_FOCUS);
            //filtroLF.AddEx(FormName.CLIENTE_RECURSOS);

            //SAPbouiCOM.EventFilter filtroDL = filtros.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_LOAD);
            //filtroDL.AddEx(FormName.CONTRATOS);

            //SAPbouiCOM.EventFilter filtroFGF = filtros.Add(SAPbouiCOM.BoEventTypes.et_GOT_FOCUS);
            //filtroFGF.AddEx(FormName.COMERCIAL);

            //SAPbouiCOM.EventFilter filtroFAC = filtros.Add(SAPbouiCOM.BoEventTypes.et_FORM_ACTIVATE);
            //filtroFAC.AddEx(FormName.SOCIO_NEGOCIOS);

            SAPbouiCOM.EventFilter filtroCSL = filtros.Add(SAPbouiCOM.BoEventTypes.et_COMBO_SELECT);
            filtroCSL.AddEx(FrmPCosto.frmPCostoID);
            filtroCSL.AddEx(FrmPIngreso.frmPIngresoID);
            filtroCSL.AddEx(FrmRevertirAsiento.frmRevAsiID);

            //SAPbouiCOM.EventFilter filtroDBC = filtros.Add(SAPbouiCOM.BoEventTypes.et_DOUBLE_CLICK);
            //filtroDBC.AddEx(FormName.BUSCAR_ASIGNACION);

            //SAPbouiCOM.EventFilter filtroKDW = filtros.Add(SAPbouiCOM.BoEventTypes.et_KEY_DOWN);
            //filtroKDW.AddEx(FormName.BUSCAR_ASIGNACION);

            //SAPbouiCOM.EventFilter filtroFDU = filtros.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_UPDATE);
            //filtroFDU.AddEx(FormName.MEDIDA_PRECAUTORIA);

            SAPbouiCOM.EventFilter filtroFDA = filtros.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_ADD);
            filtroFDA.AddEx("143");
            filtroFDA.AddEx("141");
            filtroFDA.AddEx("133");

            //SAPbouiCOM.EventFilter filtroFDD = filtros.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_DELETE);
            //filtroFDD.AddEx(FormName.SOCIO_NEGOCIOS);  

            Aplicacion.SBO_Application.SetFilter(filtros);
        }
    }
}
