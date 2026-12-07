using MSSAddOnIngresosCostos.entity;
using MSSAddOnIngresosCostos.funciones;
using MSSAddOnIngresosCostos.modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.formularios
{
    public class FrmRevertirAsiento : IForm
    {
        SAPbouiCOM.Form oForm;
        SAPbouiCOM.ComboBox CboPeriodo;
        SAPbouiCOM.ComboBox CboMoneda;
        SAPbouiCOM.DBDataSource DSPReporte;
        SAPbouiCOM.Matrix MtxReporte;
        SAPbouiCOM.UserDataSource UDSelec;
        SAPbouiCOM.UserDataSource UDFechaReversion;

        public const string frmRevAsiID = "REPAS";

        private bool NuevoProceso = false;
        List<OperacionDE> lstOperaciones = new List<OperacionDE>();
        List<PeriodoDE> lstperiodo = new List<PeriodoDE>();
        //List<AsientoContableDE> lstAsientos = new List<AsientoContableDE>();
        private int CantidadDecimalesGeneral = 0;
        private string SimboloMonedaSOL = "";
        private string SimboloMonedaUSD = "";

        public FrmRevertirAsiento(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmRevertirAsiento, frmRevAsiID);
            if (oForm != null)
            {
                oForm.Visible = true;
                dictionary.Add(oForm.UniqueID, this);
                BarraEstado.mostrarMensajeExito("formulario creado con exito");
                instanciarObjetosUI();
                iniciarValoresPorDefecto();
            }
        }

        #region funciones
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
                    switch (itemEvent.EventType)
                    {
                        case SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED:
                            if (itemEvent.ItemUID.Equals("btnBuscar"))
                            {
                                BuscarRegistros();
                            }
                            if (itemEvent.ItemUID.Equals("btnRev"))
                            {
                                RevertirAsiento();
                            }
                            if (itemEvent.ItemUID.Equals("chkSel"))
                            {
                                SeleccionarTodos();
                            }
                            break;
                        case SAPbouiCOM.BoEventTypes.et_MATRIX_LINK_PRESSED:
                            if (itemEvent.ItemUID.Equals("MtxRepo"))
                            {
                                if (itemEvent.ColUID.Equals("Col_0"))
                                {
                                    SAPbouiCOM.Matrix matrix = MtxReporte;
                                    SAPbouiCOM.Columns columns = matrix.Columns;
                                    SAPbouiCOM.Column column = columns.Item(2);
                                    SAPbouiCOM.LinkedButton linkedButton = (SAPbouiCOM.LinkedButton)column.ExtendedObject;

                                    if (itemEvent.Row <= 0)
                                    {
                                        return response;
                                    }

                                    string linkedObjectType = "";
                                    string tdocu = DSPReporte.GetValue("U_MSSIC_TDOCU", itemEvent.Row - 1).ToString();

                                    switch (tdocu)
                                    {
                                        case "CEM":
                                            linkedObjectType = "20";
                                            break;
                                        case "CSD":
                                            linkedObjectType = "234000032";
                                            break;
                                        case "ISD":
                                            linkedObjectType = "234000031";
                                            break;
                                        case "IEM":
                                            linkedObjectType = "17";
                                            break;
                                        default:
                                            return response;
                                            //break;
                                    }

                                    linkedButton.LinkedObjectType = linkedObjectType;
                                }

                                if (itemEvent.ColUID.Equals("Col_10"))
                                {
                                    SAPbouiCOM.Matrix matrix = MtxReporte;
                                    SAPbouiCOM.Columns columns = matrix.Columns;
                                    SAPbouiCOM.Column column = columns.Item(9);
                                    SAPbouiCOM.LinkedButton linkedButton = (SAPbouiCOM.LinkedButton)column.ExtendedObject;

                                    if (itemEvent.Row <= 0)
                                    {
                                        return response;
                                    }

                                    string linkedObjectType = "";
                                    string tdocu = DSPReporte.GetValue("U_MSSIC_TDOCU", itemEvent.Row - 1).ToString();

                                    switch (tdocu)
                                    {
                                        case "CEM":
                                            linkedObjectType = "18";
                                            break;
                                        case "CSD":
                                            linkedObjectType = "19";
                                            break;
                                        case "ISD":
                                            linkedObjectType = "14";
                                            break;
                                        case "IEM":
                                            linkedObjectType = "13";
                                            break;
                                        default:
                                            return response;
                                            //break;
                                    }

                                    linkedButton.LinkedObjectType = linkedObjectType;
                                }
                            }
                            break;
                    }
                    

                                        
                }
                else
                {
                    switch (itemEvent.EventType)
                    {
                        case SAPbouiCOM.BoEventTypes.et_COMBO_SELECT:
                            if (itemEvent.ItemUID.Equals("cboPer") || itemEvent.ItemUID.Equals("cboMon"))
                            {
                                LimpiarTablas();
                                response = true;
                            }
                            break;
                    }
                    
                }
            }
            catch (Exception ex)
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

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

        #endregion

        #region metodos
        public void iniciarValoresPorDefecto()
        {
            CargarCombo();
            CantidadDecimalesGeneral = Consultas.DecimalesImportes();
            SimboloMonedaSOL = MaestraMoneda.SOL();
            SimboloMonedaUSD = MaestraMoneda.USD();
        }

        public void instanciarObjetosUI()
        {
            CboPeriodo = oForm.Items.Item("cboPer").Specific;
            CboMoneda = oForm.Items.Item("cboMon").Specific;
            MtxReporte = oForm.Items.Item("MtxRepo").Specific;
            DSPReporte = oForm.DataSources.DBDataSources.Item("@MSSIC_PREPOR");
            UDSelec = oForm.DataSources.UserDataSources.Item("UD_CHK");
            UDFechaReversion = oForm.DataSources.UserDataSources.Item("UD_FRE");
        }

        private void CargarCombo()
        {
            SAPbobsCOM.Recordset mRS = null;

            //cbo Periodo
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"AbsEntry\",\"Code\",\"F_RefDate\",\"T_RefDate\"  FROM \"OFPR\" WHERE \"PeriodStat\" IN ('N','Y') ORDER BY 1");

            if (mRS.RecordCount > 0)
            {
                while (!mRS.EoF)
                {
                    PeriodoDE item = new PeriodoDE();
                    item.id = mRS.Fields.Item("AbsEntry").Value.ToString().Trim();
                    item.periodo = mRS.Fields.Item("Code").Value.ToString().Trim();
                    item.fechainicio = mRS.Fields.Item("F_RefDate").Value.ToString("yyyyMMdd").Trim();
                    item.fechafin = mRS.Fields.Item("T_RefDate").Value.ToString("yyyyMMdd").Trim();
                    lstperiodo.Add(item);

                    CboPeriodo.ValidValues.Add(mRS.Fields.Item("AbsEntry").Value.ToString().Trim(), mRS.Fields.Item("Code").Value.ToString().Trim());

                    mRS.MoveNext();
                }
            }

            //Moneda
            //CboMoneda.ValidValues.Add(ListValues.SOL, ListValues.LstMonedas.Where(p => p.Key == ListValues.SOL).Select(o => o.Value).FirstOrDefault());
            //CboMoneda.ValidValues.Add(ListValues.USD, ListValues.LstMonedas.Where(p => p.Key == ListValues.USD).Select(o => o.Value).FirstOrDefault());
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"CurrCode\",\"CurrName\" FROM OCRN");

            if (mRS.RecordCount > 0)
            {
                while (!mRS.EoF)
                {
                    CboMoneda.ValidValues.Add(mRS.Fields.Item("CurrCode").Value.ToString().Trim(), mRS.Fields.Item("CurrName").Value.ToString().Trim());

                    mRS.MoveNext();
                }
            }

            Comunes.LiberarObjetoGenerico(mRS);
        }

        private void LimpiarTablas()
        {
            DSPReporte.Clear();            

            MtxReporte.LoadFromDataSource();            
        }

        private void BuscarRegistros()
        {
            DSPReporte.Clear();
            SAPbobsCOM.Recordset mRS = null;
            try
            {
                if (CboPeriodo.Value.ToString() != "" && CboMoneda.Value.ToString() != "")
                {
                    lstOperaciones = new List<OperacionDE>();
                    List<FacturaNotaCreditoDE> lstFacturaNotaCredito = null;                    


                    mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    BarraEstado.mostrarMensaje("Cargando registros, por favor espere...");

                    mRS.DoQuery("CALL MSS_IC_LST_OPER_FACTURADO ('" + CboPeriodo.Value.ToString() + "','" + CboMoneda.Value + "','I')");
                    if (mRS.RecordCount > 0)
                    {
                        while (!mRS.EoF)
                        {
                            lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
                            string facthis = mRS.Fields.Item("U_MSSIC_FACHIS").Value.ToString();
                            List<string> lstfacthis = new List<string>();                            

                            if (!string.IsNullOrEmpty(facthis))
                            {
                                string[] arreglo = facthis.Split(',');
                                lstfacthis = new List<string>(arreglo);
                            }

                            if (mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString() == "IEM")
                            {
                                lstFacturaNotaCredito.AddRange(Consultas.ListaFacturaNotaCreditoAsociadoxCode(mRS.Fields.Item("Code").Value.ToString(), "IEM", true));
                            }

                            if (mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString() == "ISD")
                            {
                                lstFacturaNotaCredito.AddRange(Consultas.ListaFacturaNotaCreditoAsociadoxCode(mRS.Fields.Item("Code").Value.ToString(), "ISD", true));
                            }

                            foreach (FacturaNotaCreditoDE fact in lstFacturaNotaCredito.Where(o => o.Code == mRS.Fields.Item("Code").Value.ToString() && o.Revertido == false).ToList())
                            {
                                if(lstfacthis.Where(item => lstfacthis.Contains(fact.DocEntry)).ToList().Count > 0)                                
                                {
                                    continue;
                                }

                                OperacionDE Operacion = new OperacionDE();
                                Operacion.code = mRS.Fields.Item("Code").Value.ToString();
                                Operacion.docentrydoc = mRS.Fields.Item("U_MSSIC_NUMOP").Value.ToString();
                                Operacion.numdoc = mRS.Fields.Item("U_MSSIC_NUMDO").Value.ToString();
                                Operacion.tipodoc = mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString();
                                Operacion.clieprov = mRS.Fields.Item("U_MSSIC_CCLPR").Value.ToString();
                                Operacion.fechadoc = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDOC").Value.ToString("yyyyMMdd"), "0000");
                                Operacion.moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();
                                //Operacion.monto_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTON").Value.ToString());
                                //Operacion.saldo_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDON").Value.ToString());
                                //Operacion.igv_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVN").Value.ToString());
                                //Operacion.monto_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTOE").Value.ToString());
                                //Operacion.saldo_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDOE").Value.ToString());
                                //Operacion.igv_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVE").Value.ToString());
                                Operacion.monto_sol = fact.DocTotal;
                                Operacion.saldo_sol = fact.DocTotal;
                                Operacion.igv_sol = fact.VatSum;
                                Operacion.monto_usd = fact.DocTotal;
                                Operacion.saldo_usd = fact.DocTotal;
                                Operacion.igv_usd = fact.VatSum;

                                Operacion.procesado = mRS.Fields.Item("U_MSSIC_PROCE").Value.ToString();
                                Operacion.estado = mRS.Fields.Item("U_MSSIC_ESTAD").Value.ToString();
                                Operacion.asiento = mRS.Fields.Item("U_MSSIC_NASIE").Value.ToString();
                                Operacion.asientorev = mRS.Fields.Item("U_MSSIC_NASIER").Value.ToString();
                                Operacion.sociomoneda = mRS.Fields.Item("CLPR_MONEDA").Value.ToString();
                                Operacion.tipo_cambio = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_TPCAM").Value.ToString());
                                if (Operacion.tipo_cambio == 0)
                                {
                                    Operacion.tipo_cambio = Consultas.TipoCambioAsientoProvision(Operacion.code, SimboloMonedaUSD);
                                }
                                Operacion.DocEntryFactura = fact.DocEntry;
                                Operacion.FolioFactura = fact.Folio;
                                Operacion.FechaFactura = fact.DocDate;
                                Operacion.UsuarioFactura = fact.Usuario;
                                Operacion.incluyeigv = mRS.Fields.Item("U_MSSIC_INCIGV").Value.ToString() == "Y" ? true : false;

                                lstOperaciones.Add(Operacion);
                            }


                            mRS.MoveNext();
                        }
                    }
                    else
                    {
                        BarraEstado.mostrarMensaje("No se encontraron registros");
                    }

                    if (lstOperaciones.Count > 0)
                    {
                        foreach (OperacionDE item in lstOperaciones)
                        {

                            DSPReporte.InsertRecord(DSPReporte.Size);
                            DSPReporte.SetValue("Code", DSPReporte.Size - 1, item.code);
                            DSPReporte.SetValue("U_MSSIC_NUMOP", DSPReporte.Size - 1, item.docentrydoc);
                            DSPReporte.SetValue("U_MSSIC_TDOCU", DSPReporte.Size - 1, item.tipodoc);
                            DSPReporte.SetValue("U_MSSIC_CCLPR", DSPReporte.Size - 1, item.clieprov);
                            DSPReporte.SetValue("U_MSSIC_MONED", DSPReporte.Size - 1, item.moneda);
                            DSPReporte.SetValue("U_MSSIC_FEDOC", DSPReporte.Size - 1, item.fechadoc.ToString("yyyyMMdd"));

                            if (item.moneda == SimboloMonedaSOL)
                            {
                                DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, item.monto_sol.ToString());
                                DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, item.saldo_sol.ToString());
                            }
                            else
                            {
                                DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, item.monto_usd.ToString());
                                DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, item.saldo_usd.ToString());
                            }
                            DSPReporte.SetValue("U_MSSIC_NASIE", DSPReporte.Size - 1, item.asiento);
                            DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, item.asientorev);
                            DSPReporte.SetValue("U_MSSIC_PROCE", DSPReporte.Size - 1, "N");

                            DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, item.DocEntryFactura);
                            DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, item.FolioFactura);
                            DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, item.FechaFactura.ToString("yyyyMMdd"));
                            DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, item.UsuarioFactura);
                        }
                        NuevoProceso = true;

                        BarraEstado.mostrarMensajeExito("Se actualizó la lista de ordenes");
                    }

                }
                else
                {
                    BarraEstado.mostrarError("Seleccionar el Periodo y la Moneda");
                }
                MtxReporte.LoadFromDataSource();
                MtxReporte.AutoResizeColumns();
                UDSelec.Value = "N";
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }

        }

        private void SeleccionarTodos()
        {
            string sel = UDSelec.Value.ToString();

            if (DSPReporte.Size > 0)
            {
                for (int i = 0; i < DSPReporte.Size; i++)
                {
                    DSPReporte.SetValue("U_MSSIC_PROCE", i, sel);
                }
                MtxReporte.LoadFromDataSource();
            }
            else
            {
                BarraEstado.mostrarMensaje("No hay operaciones por seleccionar");
            }
        }

        private void RevertirAsiento()
        {
            //List<String> OperSel = new List<String>();
            List<OperacionDE> lstOperacionSel = new List<OperacionDE>();
            MtxReporte.FlushToDataSource();

            if(!NuevoProceso)
            {
                BarraEstado.mostrarMensaje("Vuelva a buscar Operaciones para actualizar la lista");
                return;
            }

            if (UDFechaReversion.Value.ToString() == "")
            {
                BarraEstado.mostrarError("Debe seleccionar la fecha de Reversión");
                return;
            }

            BarraEstado.mostrarMensaje("Se esta generando los asientos de extorno, este proceso puede demorar... por favor espere");

            for (int i = 0; i < DSPReporte.Size; i++)
            {
                if (DSPReporte.GetValue("U_MSSIC_PROCE", i).Trim().ToString() == "Y" && DSPReporte.GetValue("U_MSSIC_NASIER", i).Trim().ToString() == "")
                {
                    //string iddoc = DSPReporte.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();

                    OperacionDE oper = new OperacionDE();
                    oper = lstOperaciones.Where(o => o.code == DSPReporte.GetValue("Code", i).Trim().ToString() && o.DocEntryFactura == DSPReporte.GetValue("U_MSSIC_CODFA", i).Trim().ToString()).FirstOrDefault();
                    oper.rownum = i;
                    //oper.iddoc = DSPReporte.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                    //oper.numdoc = DSPReporte.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                    //oper.moneda = DSPReporte.GetValue("U_MSSIC_MONED", i).Trim().ToString();
                    //oper.asiento = DSPReporte.GetValue("U_MSSIC_NASIE", i).Trim().ToString();
                    //oper.code = DSPReporte.GetValue("Code", i).Trim().ToString();
                    //oper.docentry = DSPReporte.GetValue("U_MSSIC_CODFA", i).Trim().ToString();
                    //oper.tipodoc = DSPReporte.GetValue("U_MSSIC_TDOCU", i).Trim().ToString();
                    lstOperacionSel.Add(oper);
                    
                }
            }

            if (lstOperacionSel.Count > 0)
            {
                RevertirAsiento_V2(lstOperacionSel);
            }
            else
            {
                BarraEstado.mostrarError("Seleccione las ordenes a Revertir");
            }
        }

        private void RevertirAsiento_V1(List<OperacionDE> lstOperacionSel)
        {
            try
            {
                //cancelarAsiento(lstOperacionSel);
                string asientos = string.Join(",", lstOperacionSel.Select(o => o.asiento).Distinct());
                List<AsientoContableDE>  lstAsientos = new List<AsientoContableDE>();

                SAPbobsCOM.Recordset mRS = null;
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery("SELECT \"TransId\",\"Line_ID\",\"Account\",\"ShortName\",\"FCCurrency\",\"Debit\",\"Credit\",\"SYSCred\",\"SYSDeb\",\"FCDebit\",\"FCCredit\", \"ProfitCode\", \"OcrCode2\", \"OcrCode3\", \"OcrCode4\", \"OcrCode5\", \"Project\",\"Ref1\",\"Ref2\", \"Ref3Line\"  FROM \"JDT1\" WHERE \"TransId\" IN(" + asientos + ") ORDER BY \"TransId\",\"Line_ID\" ");
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        string numasiento = mRS.Fields.Item("TransId").Value.ToString().Trim();
                        OperacionDE Oper = lstOperaciones.Find(o => o.asiento == numasiento);
                        if (Oper != null)
                        {
                            AsientoContableDE AsientoDet = new AsientoContableDE();
                            AsientoDet.linea = Convert.ToInt32(mRS.Fields.Item("Line_ID").Value.ToString().Trim());
                            AsientoDet.codclienteprov = Oper.clieprov;
                            AsientoDet.iddocumento = Oper.docentrydoc;
                            AsientoDet.cuentacodigo = mRS.Fields.Item("ShortName").Value.ToString().Trim();
                            AsientoDet.cuentasociada = mRS.Fields.Item("Account").Value.ToString().Trim();
                            if (mRS.Fields.Item("FCCurrency").Value.ToString().Trim() == "")
                            {
                                AsientoDet.moneda = SimboloMonedaSOL;
                                AsientoDet.debitoME = Comunes.SetDecimal(mRS.Fields.Item("SYSCred").Value.ToString().Trim());
                                AsientoDet.creditoME = Comunes.SetDecimal(mRS.Fields.Item("SYSDeb").Value.ToString().Trim());
                            }
                            else
                            {
                                AsientoDet.moneda = mRS.Fields.Item("FCCurrency").Value.ToString().Trim();
                                AsientoDet.debitoME = Comunes.SetDecimal(mRS.Fields.Item("FCCredit").Value.ToString().Trim());
                                AsientoDet.creditoME = Comunes.SetDecimal(mRS.Fields.Item("FCDebit").Value.ToString().Trim());
                            }

                            AsientoDet.debitoMN = Comunes.SetDecimal(mRS.Fields.Item("Credit").Value.ToString().Trim());
                            AsientoDet.creditoMN = Comunes.SetDecimal(mRS.Fields.Item("Debit").Value.ToString().Trim());
                            AsientoDet.centrocosto1 = mRS.Fields.Item("ProfitCode").Value.ToString().Trim();
                            AsientoDet.centrocosto2 = mRS.Fields.Item("OcrCode2").Value.ToString().Trim();
                            AsientoDet.centrocosto3 = mRS.Fields.Item("OcrCode3").Value.ToString().Trim();
                            AsientoDet.centrocosto4 = mRS.Fields.Item("OcrCode4").Value.ToString().Trim();
                            AsientoDet.centrocosto5 = mRS.Fields.Item("OcrCode5").Value.ToString().Trim();
                            AsientoDet.proyecto = mRS.Fields.Item("Project").Value.ToString().Trim();
                            AsientoDet.referencia1 = mRS.Fields.Item("Ref1").Value.ToString().Trim();
                            AsientoDet.referencia2 = mRS.Fields.Item("Ref2").Value.ToString().Trim();
                            AsientoDet.referencia3 = mRS.Fields.Item("Ref3Line").Value.ToString().Trim();
                            lstAsientos.Add(AsientoDet);
                        }

                        mRS.MoveNext();
                    }
                }

                GenerarAsientos_v1(lstOperacionSel);
            }
            catch (Exception ex)
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError("GenerarAsientos() > " + ex.Message);
            }
        }

        private void RevertirAsiento_V2(List<OperacionDE> lstOperacionSel)
        {
            bool procesar = true;
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                //cancelarAsiento(lstOperacionSel);
                //string asientos = string.Join(",", lstOperacionSel.Select(o => o.asiento).Distinct());
                if(!NuevoProceso)
                {                    
                    BarraEstado.mostrarError("Vuelva a buscar Operaciones para actualizar la lista");
                    return;
                }
                
                if (!Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.StartTransaction();

                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                ConfiguracionDE cuentacontable = CargarCuentas();

                foreach (OperacionDE Operacion in lstOperacionSel)
                {
                    procesar = true;
                    int lineaasientodet = 0;
                    Operacion.AsientoReversion = new List<AsientoContableDE>();

                    //obtener provision
                    Operacion.AsientoProvision = new List<AsientoContableDE>();
                    Operacion.AsientoProvision.AddRange(ObtenerAsientoProvision(Operacion));

                    //obtener datos factura
                    mRS.DoQuery(Consultas.QueryFacturaNotaCreditoxDocEntry(Operacion.docentrydoc, Operacion.DocEntryFactura, Operacion.tipodoc));
                    if (mRS.RecordCount > 0)
                    {
                        Decimal igvSOL = 0;
                        Decimal igvUSD = 0;

                        while (!mRS.EoF)
                        {
                            lineaasientodet = lineaasientodet + 1;
                            string numasiento = Operacion.asiento;
                           
                            AsientoContableDE AsientoDet = new AsientoContableDE();
                            AsientoDet.idfactura = Operacion.DocEntryFactura;
                            AsientoDet.iddocumento = Operacion.docentrydoc;

                            AsientoDet.linea = lineaasientodet; // Convert.ToInt32(mRS.Fields.Item("LineNum").Value.ToString().Trim());
                            AsientoDet.codclienteprov = mRS.Fields.Item("CardCode").Value.ToString().Trim();                            
                            AsientoDet.cuentacodigo = mRS.Fields.Item("CardCode").Value.ToString().Trim(); //FALTA                            
                            AsientoDet.cuentasociada = mRS.Fields.Item("AcctCode").Value.ToString().Trim(); //CuentaContableArticulo(mRS.Fields.Item("ItemCode").Value.ToString().Trim(), mRS.Fields.Item("AcctCode").Value.ToString().Trim()) ;
                            if (CboMoneda.Value.ToString() == SimboloMonedaSOL) //  mRS.Fields.Item("Currency").Value.ToString().Trim()
                            {
                                AsientoDet.moneda = SimboloMonedaSOL;
                                AsientoDet.debitoME = Comunes.SetDecimal(mRS.Fields.Item("TotalSumSy").Value.ToString().Trim());
                                AsientoDet.creditoME = Comunes.SetDecimal(mRS.Fields.Item("TotalSumSy").Value.ToString().Trim());
                                AsientoDet.debitoMN = Comunes.SetDecimal(mRS.Fields.Item("LineTotal").Value.ToString().Trim());
                                AsientoDet.creditoMN = Comunes.SetDecimal(mRS.Fields.Item("LineTotal").Value.ToString().Trim());

                                //IGV
                                igvSOL = igvSOL + Comunes.SetDecimal(mRS.Fields.Item("VatSum").Value.ToString().Trim());
                                igvUSD = igvUSD + Comunes.SetDecimal(mRS.Fields.Item("VatSumFrgn").Value.ToString().Trim());
                            }
                            else
                            {
                                AsientoDet.moneda = mRS.Fields.Item("Currency").Value.ToString().Trim();
                                AsientoDet.debitoME = Comunes.SetDecimal(mRS.Fields.Item("TotalFrgn").Value.ToString().Trim());
                                AsientoDet.creditoME = Comunes.SetDecimal(mRS.Fields.Item("TotalFrgn").Value.ToString().Trim());
                                AsientoDet.debitoMN = Math.Round(AsientoDet.debitoME * Operacion.tipo_cambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero); //Comunes.SetDecimal(mRS.Fields.Item("LineTotal").Value.ToString().Trim());
                                AsientoDet.creditoMN = Math.Round(AsientoDet.creditoME * Operacion.tipo_cambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero); //Comunes.SetDecimal(mRS.Fields.Item("LineTotal").Value.ToString().Trim());

                                //IGV
                                igvSOL = igvSOL + Math.Round(Comunes.SetDecimal(mRS.Fields.Item("VatSumFrgn").Value.ToString().Trim()) * Operacion.tipo_cambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                                igvUSD = igvUSD + Comunes.SetDecimal(mRS.Fields.Item("VatSumFrgn").Value.ToString().Trim());
                            }

                            

                            AsientoDet.centrocosto1 = mRS.Fields.Item("OcrCode").Value.ToString().Trim();
                            AsientoDet.centrocosto2 = mRS.Fields.Item("OcrCode2").Value.ToString().Trim();
                            AsientoDet.centrocosto3 = mRS.Fields.Item("OcrCode3").Value.ToString().Trim();
                            AsientoDet.centrocosto4 = mRS.Fields.Item("OcrCode4").Value.ToString().Trim();
                            AsientoDet.centrocosto5 = mRS.Fields.Item("OcrCode5").Value.ToString().Trim();
                            AsientoDet.proyecto = mRS.Fields.Item("Project").Value.ToString().Trim();
                            AsientoDet.referencia1 = mRS.Fields.Item("U_SYP_REFERENCE1").Value.ToString().Trim();
                            AsientoDet.referencia2 = mRS.Fields.Item("U_SYP_REFERENCE2").Value.ToString().Trim();
                            AsientoDet.referencia3 = mRS.Fields.Item("U_SYP_REFERENCE3").Value.ToString().Trim();
                            AsientoDet.comentario = mRS.Fields.Item("Comments").Value.ToString().Trim();
                            AsientoDet.baselinea = mRS.Fields.Item("BaseLine").Value.ToString().Trim();
                            Operacion.AsientoReversion.Add(AsientoDet);
                            
                            mRS.MoveNext();
                        }

                        if (Operacion.incluyeigv)
                        {
                            //IMPUESTO
                            string monedaoper = Operacion.AsientoReversion.Select(o => o.moneda).FirstOrDefault();
                            AsientoContableDE AsientoDet = new AsientoContableDE();
                            AsientoDet.idfactura = Operacion.DocEntryFactura;
                            AsientoDet.linea = 0;
                            AsientoDet.codclienteprov = Operacion.AsientoReversion.Select(o => o.codclienteprov).FirstOrDefault();
                            AsientoDet.iddocumento = Operacion.docentrydoc;
                            //AsientoDet.tipodoc = lstOperSel.Select(o => o.tipodoc).FirstOrDefault();

                            if (monedaoper == SimboloMonedaSOL)
                            {
                                AsientoDet.cuentacodigo = cuentacontable.CtaImpuesto_sol;
                                AsientoDet.cuentasociada = cuentacontable.CtaImpuesto_sol;
                            }
                            else if (monedaoper == SimboloMonedaUSD)
                            {
                                AsientoDet.cuentacodigo = cuentacontable.CtaImpuesto_usd;
                                AsientoDet.cuentasociada = cuentacontable.CtaImpuesto_usd;
                            }

                            AsientoDet.moneda = monedaoper;
                            AsientoDet.debitoME = igvUSD;
                            AsientoDet.creditoME = igvUSD;
                            AsientoDet.debitoMN = igvSOL;
                            AsientoDet.creditoMN = igvSOL;

                            Operacion.AsientoReversion.Add(AsientoDet);
                        }

                        ValidarSaldoOperacion(Operacion);

                        procesar = GenerarAsientos_v2(Operacion);
                        
                        if (!procesar)                        
                        {
                            if (Aplicacion.SBO_Company.InTransaction)
                                Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                            BarraEstado.mostrarError("No se pudo procesar la reversion > Factura:" + Operacion.DocEntryFactura);
                            return;
                        }
                    }
                    else
                    {
                        if (Aplicacion.SBO_Company.InTransaction)
                            Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);

                        BarraEstado.mostrarError("No se pudo encontrar la factura > Factura:" + Operacion.DocEntryFactura);
                        return;
                    }                    
                }

                //commit
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                ActualizarOrdenes();

            }
            catch (Exception ex)
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError("GenerarAsientos() > " + ex.Message);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
        }

        private void cancelarAsiento(List<OperacionDE> lstOperacionSel)
        {
            bool proceso = true;
            try
            {
                if (!Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.StartTransaction();

                foreach (OperacionDE item in lstOperacionSel)
                {                    
                    SAPbobsCOM.JournalEntries JournalEntries = null;
                    JournalEntries = null;
                    JournalEntries = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                    JournalEntries.GetByKey(Convert.ToInt32(item.asiento));


                    if (JournalEntries.Cancel() != 0)
                    {
                        string error = Aplicacion.SBO_Company.GetLastErrorDescription();
                        BarraEstado.mostrarError(error);
                        if (Aplicacion.SBO_Company.InTransaction)
                            Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                        proceso = false;
                        return;
                    }
                    else
                    {
                        string docEntry = Aplicacion.SBO_Company.GetNewObjectKey();
                        foreach (OperacionDE ope in lstOperaciones.Where(o => o.docentrydoc == item.docentrydoc).ToList())
                        {
                            ope.asientorev = docEntry;
                        }
                    }
                }

                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                if (proceso)
                {
                    ActualizarOrdenes();
                    //BarraEstado.mostrarMensajeExito("Se revirtieron los asientos con éxito");
                    Aplicacion.SBO_Application.MessageBox("Se revirtieron los asientos con éxito", 1, "OK");
                    BuscarRegistros();
                }

            }
            catch (Exception ex)
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError("GenerarAsientos() > " + ex.Message);
            }
        }

        private void GenerarAsientos_v1(List<OperacionDE> lstOperacionSel)
        {
            bool proceso = true;
            try
            {
                if (NuevoProceso)
                {
                    
                    if (!Aplicacion.SBO_Company.InTransaction)
                        Aplicacion.SBO_Company.StartTransaction();

                    foreach (OperacionDE item in lstOperacionSel)
                    {
                        double montoAsiento = 0;
                        string fechadoc = lstperiodo.Where(x => x.id == CboPeriodo.Value.ToString()).Select(o => o.fechafin).FirstOrDefault();
                        DateTime FechaAsiento = Comunes.SetFechaHora(fechadoc, "0000");
                        DateTime FechaAsientoRev = DateTime.ParseExact(UDFechaReversion.Value.ToString(), "dd/MM/yyyy", null); ;// new DateTime((FechaAsiento.AddMonths(1)).Year, (FechaAsiento.AddMonths(1)).Month, 1);

                        SAPbobsCOM.JournalEntries JournalEntries = null;
                        //JournalEntries = null;
                        JournalEntries = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                        
                        JournalEntries.ReferenceDate = FechaAsientoRev;// DateTime.Now;
                        JournalEntries.DueDate = FechaAsientoRev;
                        JournalEntries.TaxDate = FechaAsientoRev;
                        JournalEntries.Memo = "Extorno de Provision de Ingreso";
                        JournalEntries.Reference = item.clieprov;
                        JournalEntries.Reference2 = item.numdoc;
                        JournalEntries.Reference3 = item.asiento;
                        JournalEntries.UserFields.Fields.Item("U_MSS_IC_PROIC").Value = "Y";
                        JournalEntries.UserFields.Fields.Item("U_MSS_IC_TASIC").Value = ListValues.TA_ARI;                           

                        foreach (AsientoContableDE asiento in item.AsientoReversion.OrderBy(x => x.linea).ToList())
                        {
                            int numlinea = asiento.linea;
                            JournalEntries.Lines.SetCurrentLine(numlinea);
                            JournalEntries.Lines.AccountCode = asiento.cuentasociada;
                            if (asiento.linea == 0)
                            {
                                JournalEntries.Lines.ShortName = asiento.codclienteprov;
                                montoAsiento = item.sociomoneda == SimboloMonedaUSD ? Convert.ToDouble(asiento.creditoME): Convert.ToDouble(asiento.creditoMN);
                            }

                            if (asiento.moneda == SimboloMonedaSOL)
                            {
                                //JournalEntries.Lines.FCCurrency = asiento.moneda;
                                JournalEntries.Lines.Debit = Convert.ToDouble(asiento.debitoMN);
                                JournalEntries.Lines.Credit = Convert.ToDouble(asiento.creditoMN);
                                //JournalEntries.Lines.DebitSys = Convert.ToDouble(asiento.debitoME);
                                //JournalEntries.Lines.CreditSys = Convert.ToDouble(asiento.creditoME);
                            }
                            else if (asiento.moneda == SimboloMonedaUSD)
                            {
                                JournalEntries.Lines.FCCurrency = SimboloMonedaUSD;
                                JournalEntries.Lines.Debit = Convert.ToDouble(asiento.debitoMN);
                                JournalEntries.Lines.Credit = Convert.ToDouble(asiento.creditoMN);
                                JournalEntries.Lines.FCDebit = Convert.ToDouble(asiento.debitoME);
                                JournalEntries.Lines.FCCredit = Convert.ToDouble(asiento.creditoME);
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
                            JournalEntries.Lines.Add();
                        }

                        if (JournalEntries.Add() != 0)
                        {
                            string error = Aplicacion.SBO_Company.GetLastErrorDescription();
                            BarraEstado.mostrarError(error);
                            if (Aplicacion.SBO_Company.InTransaction)
                                Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                            proceso = false;
                            return;
                        }
                        else
                        {
                            item.asientorev = Aplicacion.SBO_Company.GetNewObjectKey();
                            proceso = ConciliarAsientos(item, montoAsiento, FechaAsientoRev);

                            if(!proceso)
                            {
                                if (Aplicacion.SBO_Company.InTransaction)
                                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                                return;
                            }
                        }
                    }

                    if (Aplicacion.SBO_Company.InTransaction)
                        Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                    if (proceso)
                    {
                        ActualizarOrdenes();
                    }
                }
                else
                {
                    BarraEstado.mostrarError("Vuelva a buscar Operaciones para actualizar la lista");
                }
            }
            catch(Exception ex)
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError("GenerarAsientos() > " + ex.Message);
            }
        }

        private bool GenerarAsientos_v2(OperacionDE OperacionSel)
        {
            bool proceso = true;
            try
            {
                                                        
                double montoAsiento = 0;
                string fechadoc = lstperiodo.Where(x => x.id == CboPeriodo.Value.ToString()).Select(o => o.fechafin).FirstOrDefault();
                DateTime FechaAsiento = Comunes.SetFechaHora(fechadoc, "0000");
                DateTime FechaAsientoRev = DateTime.ParseExact(UDFechaReversion.Value.ToString(), "dd/MM/yyyy", null);
                SAPbobsCOM.JournalEntries JournalEntries = null;

                AsientoContableDE AsientoProv = OperacionSel.AsientoProvision.Find(o => o.linea == 0);

                //ajuste por reversion
                if (OperacionSel.revertirasiento)
                {
                    montoAsiento = Math.Round((double)OperacionSel.AsientoReversion.Where(o => o.idfactura == OperacionSel.DocEntryFactura).Sum(x => x.debitoMN) + (double)OperacionSel.ajustetipocambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                }
                else
                {
                    montoAsiento = (double)OperacionSel.AsientoReversion.Where(o => o.idfactura == OperacionSel.DocEntryFactura).Sum(x => x.debitoMN);
                }                

                //ASIENTO REVERSION
                //JournalEntries = null;
                JournalEntries = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);

                JournalEntries.ReferenceDate = FechaAsientoRev;// DateTime.Now;
                JournalEntries.DueDate = FechaAsientoRev;
                JournalEntries.TaxDate = FechaAsientoRev;
                JournalEntries.Memo = "Extorno de Provision de Ingreso";
                JournalEntries.Reference = OperacionSel.clieprov;
                JournalEntries.Reference2 = OperacionSel.numdoc;
                JournalEntries.Reference3 = OperacionSel.asiento;
                JournalEntries.UserFields.Fields.Item("U_MSS_IC_PROIC").Value = "Y";
                JournalEntries.UserFields.Fields.Item("U_MSS_IC_TASIC").Value = ListValues.TA_ARI;

                //LINEA 0
                int numlinea = 0;

                JournalEntries.Lines.SetCurrentLine(numlinea);
                JournalEntries.Lines.AccountCode = AsientoProv.cuentasociada;
                JournalEntries.Lines.ShortName = AsientoProv.cuentacodigo;// lstAsientos.Select(o => o.codclienteprov).FirstOrDefault();                

                if (OperacionSel.tipodoc == "ISD")
                {
                    if (OperacionSel.moneda == SimboloMonedaSOL) //SOL
                    {                                
                        JournalEntries.Lines.Debit = (double)OperacionSel.AsientoReversion.Sum(x => x.debitoMN);
                        JournalEntries.Lines.DebitSys = (double)OperacionSel.AsientoReversion.Sum(x => x.debitoME);
                    }
                    else // USD
                    {                                
                        JournalEntries.Lines.FCCurrency = OperacionSel.moneda;
                        if(OperacionSel.revertirasiento)
                        {
                            JournalEntries.Lines.Debit = Math.Round((double)OperacionSel.AsientoReversion.Sum(x => x.debitoMN) + (double)OperacionSel.ajustetipocambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            JournalEntries.Lines.Debit = (double)OperacionSel.AsientoReversion.Sum(x => x.debitoMN);
                        }
                        JournalEntries.Lines.DebitSys = (double)OperacionSel.AsientoReversion.Sum(x => x.debitoME);
                        JournalEntries.Lines.FCDebit = (double)OperacionSel.AsientoReversion.Sum(x => x.debitoME);
                    }
                }
                else if (OperacionSel.tipodoc == "IEM")
                {
                    if (OperacionSel.moneda == SimboloMonedaSOL) //SOL
                    {                                
                        JournalEntries.Lines.Credit = (double)OperacionSel.AsientoReversion.Sum(x => x.creditoMN);
                        JournalEntries.Lines.CreditSys = (double)OperacionSel.AsientoReversion.Sum(x => x.creditoME);
                    }
                    else // USD
                    {                                
                        JournalEntries.Lines.FCCurrency = OperacionSel.moneda;
                        if (OperacionSel.revertirasiento)
                        {
                            JournalEntries.Lines.Credit = Math.Round((double)OperacionSel.AsientoReversion.Sum(x => x.creditoMN) + (double)OperacionSel.ajustetipocambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            JournalEntries.Lines.Credit = (double)OperacionSel.AsientoReversion.Sum(x => x.creditoMN);
                        }                            
                        JournalEntries.Lines.CreditSys = (double)OperacionSel.AsientoReversion.Sum(x => x.creditoME);
                        JournalEntries.Lines.FCCredit = (double)OperacionSel.AsientoReversion.Sum(x => x.creditoME);
                    }
                }

                JournalEntries.Lines.CostingCode = AsientoProv.centrocosto1;
                JournalEntries.Lines.CostingCode2 = AsientoProv.centrocosto2;
                JournalEntries.Lines.CostingCode3 = AsientoProv.centrocosto3;
                JournalEntries.Lines.CostingCode4 = AsientoProv.centrocosto4;
                JournalEntries.Lines.CostingCode5 = AsientoProv.centrocosto5;
                JournalEntries.Lines.ProjectCode = AsientoProv.proyecto;
                JournalEntries.Lines.Reference1 = AsientoProv.referencia1;
                JournalEntries.Lines.Reference2 = AsientoProv.referencia2;
                JournalEntries.Lines.AdditionalReference = AsientoProv.referencia3;
                JournalEntries.Lines.Add();                

                //DETALLE
                bool ajustependiente = true;

                foreach (AsientoContableDE asiento in OperacionSel.AsientoReversion.OrderBy(o => o.linea))
                {
                    numlinea ++;

                    JournalEntries.Lines.SetCurrentLine(numlinea);
                    JournalEntries.Lines.AccountCode = OperacionSel.AsientoProvision.Where(x => x.baselinea == asiento.baselinea).Select(x => x.cuentasociada).FirstOrDefault(); //asiento.cuentasociada;
                            
                    if (OperacionSel.tipodoc == "ISD")
                    {
                        if (OperacionSel.moneda == SimboloMonedaSOL) //SOL
                        {
                            JournalEntries.Lines.Credit = (double)asiento.creditoMN;
                            JournalEntries.Lines.CreditSys = (double)asiento.creditoME;
                        }
                        else // USD
                        {
                            JournalEntries.Lines.FCCurrency = OperacionSel.moneda;
                            if(ajustependiente && OperacionSel.revertirasiento)
                            {
                                double Monto = Math.Round((double)asiento.creditoMN + (double)OperacionSel.ajustetipocambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);

                                if (Monto > 0)
                                {                                    
                                    JournalEntries.Lines.Credit = Math.Round((double)asiento.creditoMN + (double)OperacionSel.ajustetipocambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero); 
                                    ajustependiente = false;
                                }
                                else
                                {
                                    JournalEntries.Lines.Credit = (double)asiento.creditoMN;
                                }
                            }
                            else
                            {
                                JournalEntries.Lines.Credit = (double)asiento.creditoMN;
                            }
                            
                            JournalEntries.Lines.CreditSys = (double)asiento.creditoME;
                            JournalEntries.Lines.FCCredit = (double)asiento.creditoME;
                        }
                    }
                    else if (OperacionSel.tipodoc == "IEM")
                    {
                        if (OperacionSel.moneda == SimboloMonedaSOL) //SOL
                        {
                            JournalEntries.Lines.Debit = (double)asiento.debitoMN;
                            JournalEntries.Lines.DebitSys = (double)asiento.debitoME;
                        }
                        else // USD
                        {
                            JournalEntries.Lines.FCCurrency = OperacionSel.moneda;
                            if (ajustependiente && OperacionSel.revertirasiento)
                            {
                                double Monto = Math.Round((double)asiento.debitoMN + (double)OperacionSel.ajustetipocambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                                if(Monto > 0)
                                {
                                    JournalEntries.Lines.Debit = Math.Round((double)asiento.debitoMN + (double)OperacionSel.ajustetipocambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                                    ajustependiente = false;
                                }
                                else
                                {
                                    JournalEntries.Lines.Debit = (double)asiento.debitoMN;
                                }
                            }
                            else
                            {
                                JournalEntries.Lines.Debit = (double)asiento.debitoMN;
                            }                                
                            JournalEntries.Lines.DebitSys = (double)asiento.debitoME;
                            JournalEntries.Lines.FCDebit = (double)asiento.debitoME;
                        }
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
                    JournalEntries.Lines.UserFields.Fields.Item("U_MSS_IC_LINUM").Value = string.IsNullOrEmpty(asiento.baselinea)? "": asiento.baselinea;
                    JournalEntries.Lines.Add();
                }
                string xml = JournalEntries.GetAsXML();
                if (JournalEntries.Add() != 0)
                {
                    string error = Aplicacion.SBO_Company.GetLastErrorDescription();
                    BarraEstado.mostrarError(error);
                    MostrarErrorOperacion(OperacionSel.rownum, error);
                    if (Aplicacion.SBO_Company.InTransaction)
                        Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                    return false;
                }
                else
                {                    
                    OperacionSel.asientorev = Aplicacion.SBO_Company.GetNewObjectKey();

                    proceso = ConciliarAsientos(OperacionSel, montoAsiento, FechaAsientoRev);

                    if (!proceso)
                    {
                        if (Aplicacion.SBO_Company.InTransaction)
                            Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                        return false;
                    }
                }                                                                       
            }
            catch (Exception ex)
            {
                proceso = false;
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError("GenerarAsientos() > " + ex.Message);
            }

            return proceso;
        }

        private bool ConciliarAsientos(OperacionDE OperSel, double montoasiento, DateTime fechasientorev)
        {
            bool proceso = true;
            try
            {
                string numreconciliacion = "";
                SAPbobsCOM.InternalReconciliationsService oService = null;
                SAPbobsCOM.InternalReconciliationOpenTrans oOpenTrans = null;
                SAPbobsCOM.InternalReconciliationOpenTransParams oTransParams = null;
                SAPbobsCOM.InternalReconciliationParams oReconParams = null;
                oService = Aplicacion.SBO_Company.GetCompanyService().GetBusinessService(SAPbobsCOM.ServiceTypes.InternalReconciliationsService);
                oOpenTrans = oService.GetDataInterface(SAPbobsCOM.InternalReconciliationsServiceDataInterfaces.irsInternalReconciliationOpenTrans);
                oTransParams = oService.GetDataInterface(SAPbobsCOM.InternalReconciliationsServiceDataInterfaces.irsInternalReconciliationOpenTransParams);
                oReconParams = oService.GetDataInterface(SAPbobsCOM.InternalReconciliationsServiceDataInterfaces.irsInternalReconciliationParams);

                oTransParams.ReconDate = fechasientorev;
                oTransParams.CardOrAccount = SAPbobsCOM.CardOrAccountEnum.coaCard;
                //oTransParams. = CuentaResponsabilidad.;
                oTransParams.InternalReconciliationBPs.Add();
                oTransParams.InternalReconciliationBPs.Item(0).BPCode = OperSel.clieprov;
                oOpenTrans = oService.GetOpenTransactions(oTransParams);

                oOpenTrans.InternalReconciliationOpenTransRows.Add();
                oOpenTrans.InternalReconciliationOpenTransRows.Item(0).Selected = SAPbobsCOM.BoYesNoEnum.tYES;
                oOpenTrans.InternalReconciliationOpenTransRows.Item(0).TransId = Convert.ToInt32(OperSel.asiento);
                oOpenTrans.InternalReconciliationOpenTransRows.Item(0).TransRowId = 0;
                oOpenTrans.InternalReconciliationOpenTransRows.Item(0).ReconcileAmount = montoasiento;

                oOpenTrans.InternalReconciliationOpenTransRows.Add();
                oOpenTrans.InternalReconciliationOpenTransRows.Item(1).Selected = SAPbobsCOM.BoYesNoEnum.tYES;
                oOpenTrans.InternalReconciliationOpenTransRows.Item(1).TransId = Convert.ToInt32(OperSel.asientorev);
                oOpenTrans.InternalReconciliationOpenTransRows.Item(1).TransRowId = 0;
                oOpenTrans.InternalReconciliationOpenTransRows.Item(1).ReconcileAmount = montoasiento;

                //string xml = oOpenTrans.GetAsXML();
                oReconParams = oService.Add(oOpenTrans);
                numreconciliacion = oReconParams.ReconNum.ToString();

                //actualizar datos                
                OperSel.numconc = numreconciliacion;

                proceso = ActualizaOrdenxOperacion(OperSel);
                
            }
            catch(Exception ex)
            {
                MostrarErrorOperacion(OperSel.rownum, ex.Message);

                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError("ConciliarAsientos() > " + ex.Message);
                
                proceso = false;
            }

            return proceso;
        }

        //private Decimal AsientoTipoCambio(OperacionDE OperSel)
        //{
        //    Decimal AjusteTipoCambio = 0M;
        //    try
        //    {
        //        Decimal doctotal_sol_doc = 0;
        //        Decimal doctotal_sol_fac = 0;
        //        Decimal doctotal_usd_doc = 0;
        //        Decimal doctotal_usd_fac = 0;
        //        Decimal ajustedifcambio = 0;
        //        List<FacturaNotaCreditoDetalleDE> lstFacturaNotaHistorico = new List<FacturaNotaCreditoDetalleDE>();

        //        SAPbobsCOM.Recordset mRS = null;
        //        mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

        //        mRS.DoQuery(Consultas.QuerySaldoDocumentoOrigen(OperSel.code, OperSel.tipodoc));
        //        if (mRS.RecordCount > 0)
        //        {
        //            while (!mRS.EoF)
        //            {
        //                doctotal_sol_doc = Comunes.SetDecimal(mRS.Fields.Item("DocTotal_OPE").Value.ToString());
        //                doctotal_sol_fac = doctotal_sol_fac + Comunes.SetDecimal(mRS.Fields.Item("DocTotal_FAC").Value.ToString());
        //                doctotal_usd_doc = Comunes.SetDecimal(mRS.Fields.Item("DocTotalFC_OPE").Value.ToString());
        //                doctotal_usd_fac = doctotal_usd_fac + Comunes.SetDecimal(mRS.Fields.Item("DocTotalFC_FAC").Value.ToString());
        //                mRS.MoveNext();
        //            }

        //            if (OperSel.moneda == SimboloMonedaSOL && doctotal_sol_doc == doctotal_sol_fac)
        //            {
        //                OperSel.estado = ListValues.EST_REVE;
        //            }

        //            if (OperSel.moneda == SimboloMonedaUSD && doctotal_usd_doc == doctotal_usd_fac)
        //            {
        //                OperSel.estado = ListValues.EST_REVE;
        //            }
        //        }

        //        if(OperSel.estado == ListValues.EST_REVE)
        //        {
        //            if(OperSel.moneda == SimboloMonedaUSD && doctotal_sol_doc != doctotal_sol_fac)
        //            {
        //                OperSel.ajustepositivo = doctotal_sol_doc > doctotal_sol_fac ? false : true;
        //                ajustedifcambio = Math.Abs(doctotal_sol_doc - doctotal_sol_fac);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (Aplicacion.SBO_Company.InTransaction)
        //            Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //        BarraEstado.mostrarError("ConciliarAsientos() > " + ex.Message);
        //        AjusteTipoCambio = 0M;
        //    }

        //    return AjusteTipoCambio;
        //}

        //private string AsientoDiarioAjusteTipoCambio(AsientoCM itemAsientoAjuste, bool cuentade)
        //{
        //    try
        //    {
        //        string IDAsientoAbonoExceso = "";
        //        int iRet = 0;
        //        DateTime fechacontabilizacion = SetFechaHora(oDSCabecera.GetValue("U_MSSS_FECCON", 0).ToString(), "0000");
        //        SAPbobsCOM.JournalEntries oJournal = null;

        //        oJournal = (SAPbobsCOM.JournalEntries)Main.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
        //        oJournal.ReferenceDate = fechacontabilizacion;
        //        oJournal.DueDate = fechacontabilizacion;
        //        oJournal.Reference = "";
        //        oJournal.Reference2 = oDSCabecera.GetValue("U_MSSS_NROOPE", 0).ToString();
        //        oJournal.Reference3 = oDSCabecera.GetValue("U_MSSS_COBSOC", 0).ToString();
        //        oJournal.Memo = cuentade ? string.Format("AJUSTE CANC FTS POR CTA. DE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString()) : string.Format("AJUSTE CANC FTS CLIENTE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString());

        //        if (itemAsientoAjuste.redondeopositivo)
        //        {
        //            //CUENTA 12
        //            oJournal.Lines.TaxDate = fechacontabilizacion;
        //            oJournal.Lines.DueDate = fechacontabilizacion;
        //            oJournal.Lines.Reference1 = "";
        //            oJournal.Lines.Reference2 = oDSCabecera.GetValue("U_MSSS_NROOPE", 0).ToString();
        //            oJournal.Lines.AdditionalReference = oDSCabecera.GetValue("U_MSSS_COBSOC", 0).ToString();
        //            oJournal.Lines.LineMemo = cuentade ? string.Format("AJUSTE CANC FTS POR CTA. DE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString()) : string.Format("AJUSTE CANC FTS CLIENTE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString());
        //            oJournal.Lines.AccountCode = Consultas.CuentaPuenteClientes();
        //            oJournal.Lines.ShortName = oDSCabecera.GetValue("U_MSSS_COBSOC", 0).ToString();
        //            oJournal.Lines.FCCredit = 0;
        //            oJournal.Lines.Credit = 0;
        //            oJournal.Lines.FCDebit = 0;
        //            oJournal.Lines.Debit = 0;
        //            oJournal.Lines.Debit = itemAsientoAjuste.Importe;
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COBTIP").Value = "CR";
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COCOCO").Value = oDSCabecera.GetValue("Code", 0).ToString();
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSL_CSN").Value = oDSCabecera.GetValue("U_MSSS_COBSOC", 0);

        //            //7
        //            oJournal.Lines.Add();
        //            oJournal.Lines.TaxDate = fechacontabilizacion;
        //            oJournal.Lines.DueDate = fechacontabilizacion;
        //            oJournal.Lines.Reference1 = "";
        //            oJournal.Lines.Reference2 = "";
        //            oJournal.Lines.AdditionalReference = oDSCabecera.GetValue("U_MSSS_COBSOC", 0).ToString();
        //            oJournal.Lines.LineMemo = cuentade ? string.Format("AJUSTE CANC FTS POR CTA. DE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString()) : string.Format("AJUSTE CANC FTS CLIENTE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString());
        //            oJournal.Lines.AccountCode = Consultas.CuentaPuenteAjustePorTipoCambioGanancia();
        //            oJournal.Lines.FCCredit = 0;
        //            oJournal.Lines.FCDebit = 0;
        //            oJournal.Lines.Credit = itemAsientoAjuste.Importe;
        //            oJournal.Lines.Debit = 0;
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COBTIP").Value = "CR";
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COCOCO").Value = oDSCabecera.GetValue("Code", 0).ToString();
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSL_CSN").Value = oDSCabecera.GetValue("U_MSSS_COBSOC", 0);
        //        }
        //        else
        //        {
        //            //CUENTA 12
        //            oJournal.Lines.TaxDate = fechacontabilizacion;
        //            oJournal.Lines.DueDate = fechacontabilizacion;
        //            oJournal.Lines.Reference1 = "";
        //            oJournal.Lines.Reference2 = oDSCabecera.GetValue("U_MSSS_NROOPE", 0).ToString();
        //            oJournal.Lines.AdditionalReference = oDSCabecera.GetValue("U_MSSS_COBSOC", 0).ToString();
        //            oJournal.Lines.LineMemo = cuentade ? string.Format("AJUSTE CANC FTS POR CTA. DE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString()) : string.Format("AJUSTE CANC FTS CLIENTE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString());
        //            oJournal.Lines.AccountCode = Consultas.CuentaPuenteClientes();
        //            oJournal.Lines.ShortName = oDSCabecera.GetValue("U_MSSS_COBSOC", 0).ToString();
        //            oJournal.Lines.FCCredit = 0;
        //            oJournal.Lines.Credit = itemAsientoAjuste.Importe;
        //            oJournal.Lines.FCDebit = 0;
        //            oJournal.Lines.Debit = 0;
        //            oJournal.Lines.Debit = 0;
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COBTIP").Value = "CR";
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COCOCO").Value = oDSCabecera.GetValue("Code", 0).ToString();
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSL_CSN").Value = oDSCabecera.GetValue("U_MSSS_COBSOC", 0);

        //            //9
        //            oJournal.Lines.Add();
        //            oJournal.Lines.TaxDate = fechacontabilizacion;
        //            oJournal.Lines.DueDate = fechacontabilizacion;
        //            oJournal.Lines.Reference1 = "";
        //            oJournal.Lines.Reference2 = "";
        //            oJournal.Lines.AdditionalReference = oDSCabecera.GetValue("U_MSSS_COBSOC", 0).ToString();
        //            oJournal.Lines.LineMemo = cuentade ? string.Format("AJUSTE CANC FTS POR CTA. DE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString()) : string.Format("AJUSTE CANC FTS CLIENTE {0} - ID N° {1}", oDSCabecera.GetValue("U_MSSS_COBRAZ", 0).ToString(), oDSCabecera.GetValue("Code", 0).ToString());
        //            oJournal.Lines.AccountCode = Consultas.CuentaPuenteAjustePorTipoCambioPerdida();
        //            oJournal.Lines.FCCredit = 0;
        //            oJournal.Lines.FCDebit = 0;
        //            oJournal.Lines.Credit = 0;
        //            oJournal.Lines.Debit = itemAsientoAjuste.Importe;
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COBTIP").Value = "CR";
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSS_COCOCO").Value = oDSCabecera.GetValue("Code", 0).ToString();
        //            oJournal.Lines.UserFields.Fields.Item("U_MSSL_CSN").Value = oDSCabecera.GetValue("U_MSSS_COBSOC", 0);
        //        }

        //        string xml = oJournal.GetAsXML();
        //        iRet = oJournal.Add();

        //        if (iRet != 0)
        //        {
        //            string error = Main.SBO_Company.GetLastErrorDescription();
        //            StatusBar.error(error);
        //            if (Main.SBO_Company.InTransaction)
        //                Main.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //            return "";
        //        }
        //        else
        //        {
        //            IDAsientoAbonoExceso = Main.SBO_Company.GetNewObjectKey();

        //            oDSTransaccion.InsertRecord(oDSTransaccion.Size);
        //            oDSTransaccion.SetValue("U_MSSS_TIPDOC", oDSTransaccion.Size - 1, "30");
        //            oDSTransaccion.SetValue("U_MSSS_DESDOC", oDSTransaccion.Size - 1, "ASC");
        //            oDSTransaccion.SetValue("U_MSSS_CODDOC", oDSTransaccion.Size - 1, IDAsientoAbonoExceso);
        //            oDSTransaccion.SetValue("U_MSSS_MONDOC", oDSTransaccion.Size - 1, SimboloMonedaLocal);
        //            oDSTransaccion.SetValue("U_MSSS_USERID", oDSTransaccion.Size - 1, Main.SBO_Company.UserName);
        //        }

        //        return IDAsientoAbonoExceso;
        //    }
        //    catch (Exception ex)
        //    {
        //        StatusBar.error(ex.Message.ToString());
        //        if (Main.SBO_Company.InTransaction)
        //            Main.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
        //        return "";
        //    }
        //}

        private bool ValidarSaldoOperacion(OperacionDE OperSel)
        {
            bool procesar = true;
            Decimal diferenciadecimal = 0.05M;
            Decimal doctotal_sol_fac = 0;
            Decimal doctotal_usd_fac = 0;
            Decimal doctotal_historico_sol = 0;
            Decimal doctotal_historico_usd = 0;

            Decimal doctotal_asientoprov_sol = OperSel.AsientoProvision.Sum(o => o.debitoMN);            
            Decimal doctotal_asientoprov_usd = OperSel.AsientoProvision.Sum(o => o.debitoME); 
            
            Decimal doctotal_asientorev_sol = OperSel.AsientoReversion.Sum(o => o. debitoMN);
            Decimal doctotal_asientorev_usd = OperSel.AsientoReversion.Sum(o => o.debitoME);

            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            //VALIDAR SALDO
            mRS.DoQuery(Consultas.QuerySaldoDocumentoOrigen(OperSel.code, OperSel.tipodoc));
            if (mRS.RecordCount > 0)
            {
                while (!mRS.EoF)
                {
                    //saldo historico                    
                    if(OperSel.moneda == SimboloMonedaUSD)
                    {
                        doctotal_historico_sol = doctotal_historico_sol + Math.Round(Comunes.SetDecimal(mRS.Fields.Item("DocTotalFC_FAC").Value.ToString()) * OperSel.tipo_cambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                        doctotal_historico_usd = doctotal_historico_usd + Comunes.SetDecimal(mRS.Fields.Item("DocTotalFC_FAC").Value.ToString());
                        if(OperSel.incluyeigv)
                        {
                            doctotal_historico_sol = doctotal_historico_sol + Math.Round(Comunes.SetDecimal(mRS.Fields.Item("VatSumFC_FAC").Value.ToString()) * OperSel.tipo_cambio, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                            doctotal_historico_usd = doctotal_historico_usd + Comunes.SetDecimal(mRS.Fields.Item("VatSumFC_FAC").Value.ToString());
                        }
                    }
                    else
                    {
                        doctotal_historico_sol = doctotal_historico_sol + Comunes.SetDecimal(mRS.Fields.Item("DocTotal_FAC").Value.ToString());
                        doctotal_historico_usd = doctotal_historico_usd + Comunes.SetDecimal(mRS.Fields.Item("DocTotalFC_FAC").Value.ToString());
                        if (OperSel.incluyeigv)
                        {
                            doctotal_historico_sol = doctotal_historico_sol + Comunes.SetDecimal(mRS.Fields.Item("VatSum_FAC").Value.ToString());
                            doctotal_historico_usd = doctotal_historico_usd + Comunes.SetDecimal(mRS.Fields.Item("VatSumFC_FAC").Value.ToString());
                        }
                    }
                    mRS.MoveNext();
                }                
            }

            doctotal_sol_fac = doctotal_historico_sol + doctotal_asientorev_sol;
            doctotal_usd_fac = doctotal_historico_usd + doctotal_asientorev_usd;

            //ajuste por diferencia de decimales
            if (OperSel.moneda == SimboloMonedaUSD)
            {
                if (Math.Abs(doctotal_asientoprov_usd - doctotal_usd_fac) > 0 && Math.Abs(doctotal_asientoprov_usd - doctotal_usd_fac) <= diferenciadecimal)
                {
                    OperSel.diferenciadecimal_usd = true;
                    OperSel.ajustediferenciadecimal = doctotal_asientoprov_usd - doctotal_usd_fac;

                    doctotal_usd_fac = doctotal_usd_fac + OperSel.ajustediferenciadecimal;
                    AplicarAjusteDecimalOperacion(OperSel);
                }
            }
            else
            {
                if (Math.Abs(doctotal_asientoprov_sol - doctotal_sol_fac) > 0 && Math.Abs(doctotal_asientoprov_sol - doctotal_sol_fac) <= diferenciadecimal)
                {
                    OperSel.diferenciadecimal_sol = true;
                    OperSel.ajustediferenciadecimal = doctotal_asientoprov_sol - doctotal_sol_fac;

                    doctotal_sol_fac = doctotal_sol_fac + OperSel.ajustediferenciadecimal;
                    AplicarAjusteDecimalOperacion(OperSel);
                }
            }
                
            //validar estado Revertido
            if (OperSel.moneda == SimboloMonedaSOL && doctotal_asientoprov_sol == doctotal_sol_fac)
            {
                OperSel.revertirasiento = true;
            }

            if (OperSel.moneda == SimboloMonedaUSD && doctotal_asientoprov_usd == doctotal_usd_fac)
            {
                //OperSel.ajustepositivo = doctotal_sol_doc > doctotal_sol_fac ? false : true;
                OperSel.ajustetipocambio = doctotal_asientoprov_sol - doctotal_sol_fac;
                OperSel.revertirasiento = true;
            }

            if (mRS != null)
            {
                Comunes.LiberarObjetoGenerico(mRS);
            }

            return procesar;
        }

        private bool AplicarAjusteDecimalOperacion(OperacionDE OperSel)
        {
            bool proceso = true;
            bool aplicarajuste = true;
            foreach(AsientoContableDE asiento in OperSel.AsientoReversion)
            {
                if(aplicarajuste)
                {                    
                    if (OperSel.diferenciadecimal_sol == true)
                    {
                        decimal monto = asiento.debitoMN + OperSel.ajustediferenciadecimal;
                        if (monto > 0)
                        {
                            asiento.debitoMN = asiento.debitoMN + OperSel.ajustediferenciadecimal;
                            asiento.creditoMN = asiento.creditoMN + OperSel.ajustediferenciadecimal;
                            aplicarajuste = false;
                        }
                    }
                    else if (OperSel.diferenciadecimal_usd == true)
                    {
                        decimal monto = asiento.debitoME + OperSel.ajustediferenciadecimal;
                        if (monto > 0)
                        {
                            asiento.debitoME = asiento.debitoME + OperSel.ajustediferenciadecimal;
                            asiento.creditoME = asiento.creditoME + OperSel.ajustediferenciadecimal;
                            aplicarajuste = false;
                        }
                    }                                        
                }
            }

            return proceso;
        }

        private bool ActualizaOrdenxOperacion(OperacionDE OperSel)
        {
            bool proceso = true;                        

            SAPbobsCOM.JournalEntries oDocAsiento = null;
            SAPbobsCOM.Documents oDocPago = null;
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            //ACTUALIZAR ASIENTO REVERSION
            oDocAsiento = (SAPbobsCOM.JournalEntries)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);

            if (oDocAsiento != null)
            {
                oDocAsiento.GetByKey(Convert.ToInt32(OperSel.asientorev));

                oDocAsiento.UserFields.Fields.Item("U_MSS_IC_CODIC").Value = OperSel.code;
                oDocAsiento.UserFields.Fields.Item("U_MSS_IC_NRECOM").Value = OperSel.numconc;
                oDocAsiento.UserFields.Fields.Item("U_MSS_IC_NFACT").Value = OperSel.DocEntryFactura;

                if (oDocAsiento.Update() != 0)
                {
                    proceso = false;
                    if (Aplicacion.SBO_Company.InTransaction)
                        Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                    BarraEstado.mostrarError(Aplicacion.SBO_Company.GetLastErrorCode().ToString() + " " + Aplicacion.SBO_Company.GetLastErrorDescription());
                    return proceso;
                }
            }

            //ACTUALIZAR DOCUMENTO PAGO                
            if (OperSel.tipodoc == "ISD")
            {

                oDocPago = (SAPbobsCOM.Documents)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oCreditNotes);
            }
            else if (OperSel.tipodoc == "IEM")
            {
                oDocPago = (SAPbobsCOM.Documents)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInvoices);
            }

            if (oDocPago != null)
            {
                oDocPago.GetByKey(Convert.ToInt32(OperSel.DocEntryFactura));

                //oDocPago.UserFields.Fields.Item("U_MSS_IC_CODIC").Value = OperSel.code;
                //oDocPago.UserFields.Fields.Item("U_MSS_IC_NASIER").Value = OperSel.asientorev;
                //oDocPago.UserFields.Fields.Item("U_MSS_IC_NRECOM").Value = OperSel.numconc;
                oDocPago.UserFields.Fields.Item("U_MSS_IC_ESTADO").Value = "P";

                if (oDocPago.Update() != 0)
                {
                    proceso = false;
                    if (Aplicacion.SBO_Company.InTransaction)
                        Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                    BarraEstado.mostrarError(Aplicacion.SBO_Company.GetLastErrorCode().ToString() + " " + Aplicacion.SBO_Company.GetLastErrorDescription());
                    return proceso;
                }
            }

            if (OperSel.revertirasiento)
            {
                SAPbobsCOM.GeneralService Service = Aplicacion.SBO_Company.GetCompanyService().GetGeneralService("MSSIC_PINGCOS");
                SAPbobsCOM.GeneralData mOperProvision = Service.GetDataInterface(SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralData);

                SAPbobsCOM.GeneralDataParams searchParams = Service.GetDataInterface(SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralDataParams);
                searchParams.SetProperty("Code", OperSel.code);

                mOperProvision = Service.GetByParams(searchParams);                
                mOperProvision.SetProperty("U_MSSIC_ESTAD", "R");
                mOperProvision.SetProperty("U_MSSIC_SALDON", 0);
                mOperProvision.SetProperty("U_MSSIC_SALDOE", 0);
                mOperProvision.SetProperty("U_MSSIC_ERROR", "");

                //mOperProvision.SetProperty("U_MSSIC_NASIER", nroasientorev);
                //mOperProvision.SetProperty("U_MSSIC_NRECOM", nrorecon);

                Service.Update(mOperProvision);
            }

            if (mRS != null)
            {
                Comunes.LiberarObjetoGenerico(mRS);
            }

            return proceso;
        }

        private void ActualizarOrdenes()
        {
            SAPbobsCOM.Recordset mRS = null;

            for (int i = 0; i < DSPReporte.Size; i++)
            {
                string numoper = DSPReporte.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                string docentry = DSPReporte.GetValue("U_MSSIC_CODFA", i).Trim().ToString();
                bool asientocerrado = false;

                foreach (OperacionDE oper in lstOperaciones.Where(o => o.docentrydoc == numoper && o.DocEntryFactura == docentry).ToList())
                {
                    DSPReporte.SetValue("U_MSSIC_NASIER", i, oper.asientorev);
                    DSPReporte.SetValue("U_MSSIC_ERROR", i, "");
                    
                    asientocerrado = Consultas.SaldoPendienteAsientoProvision(oper.asiento, oper.moneda, oper.code);
                    if(asientocerrado)
                    {                        
                        mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        mRS.DoQuery("UPDATE \"@MSSIC_PINGCOS\" SET \"U_MSSIC_ESTAD\" = 'R' WHERE \"Code\" = '" + oper.code + "' ");
                    }
                }

                //if (lstOperaciones.Where(o => o.iddoc == numoper && o.asientorev != "").ToList().Count > 0)
                //{
                //    string id = lstOperaciones.Where(o => o.iddoc == numoper).Select(a => a.asientorev).FirstOrDefault();

                //    DSPReporte.SetValue("U_MSSIC_NASIER", i, id);
                //    //MtxReporte.CommonSetting.SetRowEditable(i + 1, false);

                //    //ACTUALIZAR TABLAS
                //    SAPbobsCOM.Recordset mRS = null;
                //    mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);                       
                //    mRS.DoQuery("UPDATE \"@MSSIC_PINGCOS\" SET \"U_MSSIC_NASIER\" = '" + id + "', \"U_MSSIC_ESTAD\" = 'R', \"U_MSSIC_NASIER\" = '" + id + "' WHERE \"U_MSSIC_NUMOP\" = '" + numoper + "'");
                //}

            }

            //BarraEstado.mostrarMensajeExito("Se creó el(los) asiento(s) con éxito");
            Aplicacion.SBO_Application.MessageBox("Se creó el(los) asiento(s) de reversión con éxito", 1, "OK");
            MtxReporte.LoadFromDataSource();
            NuevoProceso = false;

            if (mRS != null)
            {
                Comunes.LiberarObjetoGenerico(mRS);
            }
        }

        private string CuentaContableArticulo(string item, string AcctCode)
        {
            string cuenta = "";
            try
            {                
                SAPbobsCOM.Recordset oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery("SELECT T1.\"AlocCstAct\" FROM OITM T0 INNER JOIN OGAR T1 ON T0.\"ItmsGrpCod\"=T1.\"ItmsGrpCod\" WHERE T0.\"InvntItem\"='Y' AND T0.\"ItemCode\"='" + item + "' LIMIT 1");
                if (oRS.RecordCount > 0)
                {
                    cuenta = oRS.Fields.Item("AlocCstAct").Value.ToString().Trim();
                }
                
                else
                {
                    cuenta = AcctCode;
                }

                if (oRS != null)
                {
                    Comunes.LiberarObjetoGenerico(oRS);
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
            return cuenta;
        }

        private List<AsientoContableDE> ObtenerAsientoProvision(OperacionDE Operacion)
        {
            List<AsientoContableDE> lstAsientoProv = new List<AsientoContableDE>();
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                               
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery("SELECT \"TransId\",\"Line_ID\",\"Account\",\"ShortName\",\"FCCurrency\",\"Debit\",\"Credit\",\"SYSCred\",\"SYSDeb\",\"FCDebit\",\"FCCredit\", \"ProfitCode\", \"OcrCode2\", \"OcrCode3\", \"OcrCode4\", \"OcrCode5\", \"Project\",\"Ref1\",\"Ref2\", \"Ref3Line\", \"LineMemo\", \"U_MSS_IC_LINUM\"  FROM \"JDT1\" WHERE \"TransId\" IN(" + Operacion.asiento + ") ORDER BY \"TransId\",\"Line_ID\" ");
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        string numasiento = mRS.Fields.Item("TransId").Value.ToString().Trim();
                        OperacionDE Oper = lstOperaciones.Find(o => o.asiento == numasiento);
                        if (Oper != null)
                        {
                            AsientoContableDE AsientoDet = new AsientoContableDE();
                            AsientoDet.linea = Convert.ToInt32(mRS.Fields.Item("Line_ID").Value.ToString().Trim());
                            AsientoDet.idasiento = mRS.Fields.Item("TransId").Value.ToString().Trim();
                            AsientoDet.cuentacodigo = mRS.Fields.Item("ShortName").Value.ToString().Trim();
                            AsientoDet.cuentasociada = mRS.Fields.Item("Account").Value.ToString().Trim();
                            if (mRS.Fields.Item("FCCurrency").Value.ToString().Trim() == "" && Operacion.moneda == SimboloMonedaSOL)
                            {
                                AsientoDet.moneda = SimboloMonedaSOL;
                                AsientoDet.debitoME = Comunes.SetDecimal(mRS.Fields.Item("SYSCred").Value.ToString().Trim());
                                AsientoDet.creditoME = Comunes.SetDecimal(mRS.Fields.Item("SYSDeb").Value.ToString().Trim());
                            }
                            else
                            {
                                AsientoDet.moneda = mRS.Fields.Item("FCCurrency").Value.ToString().Trim();
                                AsientoDet.debitoME = Comunes.SetDecimal(mRS.Fields.Item("FCCredit").Value.ToString().Trim());
                                AsientoDet.creditoME = Comunes.SetDecimal(mRS.Fields.Item("FCDebit").Value.ToString().Trim());
                            }

                            AsientoDet.debitoMN = Comunes.SetDecimal(mRS.Fields.Item("Credit").Value.ToString().Trim());
                            AsientoDet.creditoMN = Comunes.SetDecimal(mRS.Fields.Item("Debit").Value.ToString().Trim());
                            AsientoDet.centrocosto1 = mRS.Fields.Item("ProfitCode").Value.ToString().Trim();
                            AsientoDet.centrocosto2 = mRS.Fields.Item("OcrCode2").Value.ToString().Trim();
                            AsientoDet.centrocosto3 = mRS.Fields.Item("OcrCode3").Value.ToString().Trim();
                            AsientoDet.centrocosto4 = mRS.Fields.Item("OcrCode4").Value.ToString().Trim();
                            AsientoDet.centrocosto5 = mRS.Fields.Item("OcrCode5").Value.ToString().Trim();
                            AsientoDet.proyecto = mRS.Fields.Item("Project").Value.ToString().Trim();
                            AsientoDet.referencia1 = mRS.Fields.Item("Ref1").Value.ToString().Trim();
                            AsientoDet.referencia2 = mRS.Fields.Item("Ref2").Value.ToString().Trim();
                            AsientoDet.referencia3 = mRS.Fields.Item("Ref3Line").Value.ToString().Trim();
                            AsientoDet.comentario = mRS.Fields.Item("LineMemo").Value.ToString().Trim();
                            AsientoDet.baselinea = mRS.Fields.Item("U_MSS_IC_LINUM").Value.ToString().Trim();
                            lstAsientoProv.Add(AsientoDet);
                        }

                        mRS.MoveNext();
                    }
                }
                
            }
            catch (Exception ex)
            {
                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                BarraEstado.mostrarError("GenerarAsientos() > " + ex.Message);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }

            return lstAsientoProv;
        }

        private ConfiguracionDE CargarCuentas()
        {
            ConfiguracionDE ctacontable = new ConfiguracionDE();

            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            mRS.DoQuery("SELECT \"U_MSSIC_PISGAE\", \"U_MSSIC_PIUGAE\", \"U_MSSIC_PISGAS\",\"U_MSSIC_PISIMP\",\"U_MSSIC_PIUGAS\",\"U_MSSIC_PIUIMP\" FROM \"@MSSIC_CONFIG\"");
            if (mRS.RecordCount > 0)
            {
                ctacontable.CtaGastoExtRelVenta_sol = mRS.Fields.Item("U_MSSIC_PISGAE").Value.ToString();
                ctacontable.CtaGastoExtRelVenta_usd = mRS.Fields.Item("U_MSSIC_PIUGAE").Value.ToString();
                ctacontable.CtaGastoVenta_sol = mRS.Fields.Item("U_MSSIC_PISGAS").Value.ToString();
                ctacontable.CtaGastoVenta_usd = mRS.Fields.Item("U_MSSIC_PIUGAS").Value.ToString();
                ctacontable.CtaImpuesto_sol = mRS.Fields.Item("U_MSSIC_PISIMP").Value.ToString();
                ctacontable.CtaImpuesto_usd = mRS.Fields.Item("U_MSSIC_PIUIMP").Value.ToString();

                //return ctacontable;
            }
            else
            {
                ctacontable = null;
            }

            if (mRS != null)
            {
                Comunes.LiberarObjetoGenerico(mRS);
            }

            return ctacontable;
        }

        private void MostrarErrorOperacion(int rownum, string mensaje)
        {
            DSPReporte.SetValue("U_MSSIC_ERROR", rownum, mensaje);
            MtxReporte.LoadFromDataSourceEx();
        }
        #endregion
    }
}
