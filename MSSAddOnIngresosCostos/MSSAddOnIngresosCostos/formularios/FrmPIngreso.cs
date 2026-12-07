using MSSAddOnIngresosCostos.bl;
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
    public class FrmPIngreso : IForm
    {
        SAPbouiCOM.Form oForm;
        public const string frmPIngresoID = "PINGRESO";
        SAPbouiCOM.ComboBox CboPeriodo;
        SAPbouiCOM.ComboBox CboMoneda;
        SAPbouiCOM.EditText txtUsuario;
        SAPbouiCOM.EditText txtSocio;
        SAPbouiCOM.EditText txtTipoCambio;
        SAPbouiCOM.EditText txtFechaDoc;
        SAPbouiCOM.UserDataSource UDFEjecucion;
        SAPbouiCOM.UserDataSource UDTCambio;
        SAPbouiCOM.UserDataSource UDSelec;
        SAPbouiCOM.UserDataSource UDUsuario;
        SAPbouiCOM.UserDataSource UDCodUsuario;
        SAPbouiCOM.UserDataSource UDCheckDetalle;
        SAPbouiCOM.UserDataSource UDSocio;
        SAPbouiCOM.DBDataSource DSOperaciones;
        SAPbouiCOM.DBDataSource DSComentarios;
        SAPbouiCOM.DBDataSource DSAsientos;
        SAPbouiCOM.Matrix MtxOperaciones;
        SAPbouiCOM.Matrix MtxComentarios;
        SAPbouiCOM.Matrix MtxAsientos;

        List<PeriodoDE> lstperiodo = new List<PeriodoDE>();
        List<OperacionDE> lstoperaciones = new List<OperacionDE>();
        List<OperacionDE> lstoperacionedetalle = new List<OperacionDE>();
        List<FacturaNotaOperacionDE> lstfacturaoperacion = new List<FacturaNotaOperacionDE>();
        List<OperacionDE> lstoperacionesel = new List<OperacionDE>();
        List<AsientoContableDE> lstAsientos = new List<AsientoContableDE>();
        List<CentroCostoDE> lstCentroCosto = new List<CentroCostoDE>();

        private bool Paso1 = false;
        private bool Paso2 = false;
        private bool Paso3 = false;
        private bool IncluyeIGV = false;

        private int CantidadDecimalesGeneral = 0;
        private string SimboloMonedaSOL = "";
        private string SimboloMonedaUSD = "";

        public FrmPIngreso(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmPIngreso, frmPIngresoID);
            if (oForm != null)
            {
                oForm.Visible = true;
                dictionary.Add(oForm.UniqueID, this);
                BarraEstado.mostrarMensajeExito("formulario creado con exito");
                instanciarObjetosUI();
                iniciarValoresPorDefecto();
            }
        }

        #region Funciones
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
                                BuscarOrdenes();
                            }
                            if (itemEvent.ItemUID.Equals("btnEjec"))
                            {
                                EjecutarProvision();
                            }
                            if (itemEvent.ItemUID.Equals("btnConf"))
                            {
                                ConfirmarComentarios();
                            }
                            if (itemEvent.ItemUID.Equals("btnGen"))
                            {
                                GenerarAsientos();
                            }
                            if (itemEvent.ItemUID.Equals("chkSel"))
                            {
                                SeleccionarTodos();
                            }
                            break;
                        case SAPbouiCOM.BoEventTypes.et_MATRIX_LINK_PRESSED:
                            bool mtrx = itemEvent.ItemUID.Equals("MtxOperaZ") || itemEvent.ItemUID.Equals("MtxCome") || itemEvent.ItemUID.Equals("MtrxAsi");
                            bool col = itemEvent.ColUID.Equals("Col_0") || itemEvent.ColUID.Equals("Col_7");

                            if (mtrx && col)
                            {
                                SAPbouiCOM.Matrix matrix = itemEvent.ItemUID.Equals("MtxOperaZ") ? MtxOperaciones : (itemEvent.ItemUID.Equals("MtxCome") ? MtxComentarios : MtxAsientos);
                                SAPbouiCOM.Columns columns = matrix.Columns;
                                SAPbouiCOM.Column column = columns.Item(1);
                                SAPbouiCOM.LinkedButton linkedButton = (SAPbouiCOM.LinkedButton)column.ExtendedObject;

                                if (itemEvent.Row <= 0)
                                {
                                    return response;
                                }

                                string linkedObjectType = "";
                                string tdocu = "";

                                if (itemEvent.ItemUID.Equals("MtxOperaZ"))
                                    tdocu = DSOperaciones.GetValue("U_MSSIC_TDOCU", itemEvent.Row - 1).ToString();
                                else if (itemEvent.ItemUID.Equals("MtxCome"))
                                    tdocu = DSComentarios.GetValue("U_MSSIC_TDOCU", itemEvent.Row - 1).ToString();
                                else if (itemEvent.ItemUID.Equals("MtrxAsi"))
                                    tdocu = DSAsientos.GetValue("U_MSSIC_TDOCU", itemEvent.Row - 1).ToString();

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
                                    case "OrdenVenta":
                                        linkedObjectType = "17";
                                        break;
                                    case "IEM":
                                        linkedObjectType = "17";
                                        break;
                                }

                                linkedButton.LinkedObjectType = linkedObjectType;
                            }
                            break;
                    }

                }
                else
                {
                    switch (itemEvent.EventType)
                    {
                        case SAPbouiCOM.BoEventTypes.et_CHOOSE_FROM_LIST:
                            SAPbouiCOM.IChooseFromListEvent oChooseFromListEvent = (SAPbouiCOM.IChooseFromListEvent)itemEvent;
                            SAPbouiCOM.DataTable oDataTable = oChooseFromListEvent.SelectedObjects;

                            if (oDataTable != null)
                            {
                                switch (itemEvent.ItemUID)
                                {
                                    case "txtUsu":
                                        UDUsuario.Value = oDataTable.GetValue("U_NAME", 0).ToString().Trim();
                                        UDCodUsuario.Value = oDataTable.GetValue("USERID", 0).ToString().Trim();
                                        break;
                                    case "txtSocio":
                                        UDSocio.Value = oDataTable.GetValue("CardCode", 0).Trim();
                                        break;
                                }
                            }
                            break;
                        case SAPbouiCOM.BoEventTypes.et_LOST_FOCUS:
                            if (itemEvent.ItemUID.Equals("txtFDoc"))
                            {
                                ActualizarTipoCambio();
                                response = true;
                            }
                            break;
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

        //private List<OperacionDetalleDE> CargarOperacionDetalle(string numoper)
        //{
        //    bool validacion = true;
        //    string mensaje = "";
        //    List<OperacionDetalleDE> lstDetalleOper = new List<OperacionDetalleDE>();

        //    SAPbobsCOM.Recordset mRS = null;
        //    mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

        //    mRS.DoQuery(" SELECT P.\"DocEntry\", " +
        //            " P.\"Currency\", " +
        //            " P.\"AcctCode\", " +
        //            " P.\"OpenSum\", " +
        //            " P.\"OpenSumFC\", " +
        //            " P.\"OcrCode\", " +
        //            " P.\"OcrCode2\", " +
        //            " P.\"OcrCode3\", " +
        //            " P.\"OcrCode4\", " +
        //            " P.\"OcrCode5\", " +
        //            " P.\"Project\" " +
        //    " FROM \"DLN1\" P " +
        //    " INNER JOIN \"ODLN\" O ON O.\"DocEntry\" = P.\"DocEntry\" " +
        //    " WHERE O.\"DocEntry\" IN(" + numoper + ") ");

        //    //mRS.DoQuery("CALL MSS_IC_LST_OPER_DETALLE ('" + numoper + "')");
        //    if (mRS.RecordCount > 0)
        //    {
        //        while (!mRS.EoF)
        //        {
        //            OperacionDetalleDE detalle = new OperacionDetalleDE();
        //            detalle.DocEntry = mRS.Fields.Item("DocEntry").Value.ToString();
        //            detalle.Currency = mRS.Fields.Item("Currency").Value.ToString();
        //            detalle.AcctCode = mRS.Fields.Item("AcctCode").Value.ToString();
        //            detalle.OpenSum = Comunes.SetDecimal(mRS.Fields.Item("OpenSum").Value.ToString());
        //            detalle.OpenSumFC = Comunes.SetDecimal(mRS.Fields.Item("OpenSumFC").Value.ToString());
        //            detalle.OcrCode = mRS.Fields.Item("OcrCode").Value.ToString();
        //            detalle.OcrCode2 = mRS.Fields.Item("OcrCode2").Value.ToString();
        //            detalle.OcrCode3 = mRS.Fields.Item("OcrCode3").Value.ToString();
        //            detalle.OcrCode4 = mRS.Fields.Item("OcrCode4").Value.ToString();
        //            detalle.OcrCode5 = mRS.Fields.Item("OcrCode5").Value.ToString();
        //            detalle.Project = mRS.Fields.Item("Project").Value.ToString();
        //            lstDetalleOper.Add(detalle);

        //            if (mRS.Fields.Item("Currency").Value.ToString() != SimboloMonedaSOL && mRS.Fields.Item("Currency").Value.ToString() != SimboloMonedaUSD)
        //            {
        //                validacion = false;
        //                mensaje = mensaje + "Operacion:" + mRS.Fields.Item("DocEntry").Value.ToString() + "-[Moneda] : ";
        //            }
        //            if (mRS.Fields.Item("AcctCode").Value.ToString() == "")
        //            {
        //                validacion = false;
        //                mensaje = mensaje + "Operacion:" + mRS.Fields.Item("DocEntry").Value.ToString() + "-[Cuenta Mayor] : ";
        //            }

        //            mRS.MoveNext();
        //        }
        //    }
        //    else
        //    {
        //        BarraEstado.mostrarError("Error al obtener el detalle de las operaciones");
        //    }

        //    if (validacion == false)
        //    {
        //        BarraEstado.mostrarError("No se recuperaron alguno datos: " + mensaje);
        //    }

        //    return lstDetalleOper;
        //}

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

                return ctacontable;
            }
            else
            {
                return null;
            }
        }

        private List<OperacionDE> RegComentario()
        {
            List<OperacionDE> lstcomentarios = new List<OperacionDE>();
            MtxComentarios.FlushToDataSource();

            for (int i = 0; i < DSComentarios.Size; i++)
            {
                OperacionDE coment = new OperacionDE();
                coment.docentrydoc = DSComentarios.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                coment.comentario = DSComentarios.GetValue("U_MSSIC_COMEN", i).Trim().ToString();
                lstcomentarios.Add(coment);
            }

            return lstcomentarios;
        }
        #endregion

        #region Metodos

        public void iniciarValoresPorDefecto()
        {
            CargarCombo();
            //OcultarColumnas();
            DSOperaciones.Clear();
            DSComentarios.Clear();
            DSAsientos.Clear();
            MtxOperaciones.LoadFromDataSource();
            MtxComentarios.LoadFromDataSource();
            MtxAsientos.LoadFromDataSource();

            CantidadDecimalesGeneral = Consultas.DecimalesImportes();
            SimboloMonedaSOL = MaestraMoneda.SOL();
            SimboloMonedaUSD = MaestraMoneda.USD();
            UDCheckDetalle.Value = "Y";
        }

        public void instanciarObjetosUI()
        {
            MtxOperaciones = oForm.Items.Item("MtxOperaZ").Specific;
            MtxComentarios = oForm.Items.Item("MtxCome").Specific;
            MtxAsientos = oForm.Items.Item("MtrxAsi").Specific;
            CboPeriodo = oForm.Items.Item("cboPer").Specific;
            CboMoneda = oForm.Items.Item("cboMon").Specific;
            txtUsuario = oForm.Items.Item("txtUsu").Specific;
            txtSocio = oForm.Items.Item("txtSocio").Specific;
            txtTipoCambio = oForm.Items.Item("txtTCam").Specific;
            txtFechaDoc = oForm.Items.Item("txtFDoc").Specific;
            DSComentarios = oForm.DataSources.DBDataSources.Item("@MSSIC_COMENT");
            DSOperaciones = oForm.DataSources.DBDataSources.Item("@MSSIC_PINGCOS");
            DSAsientos = oForm.DataSources.DBDataSources.Item("@MSSIC_ASIENTO");

            UDFEjecucion = oForm.DataSources.UserDataSources.Item("UD_FEJ");
            UDTCambio = oForm.DataSources.UserDataSources.Item("UD_TCA");
            UDSelec = oForm.DataSources.UserDataSources.Item("UD_CHK");
            UDUsuario = oForm.DataSources.UserDataSources.Item("UD_USU");
            UDCodUsuario = oForm.DataSources.UserDataSources.Item("UD_CUS");
            UDSocio = oForm.DataSources.UserDataSources.Item("UD_SNE");
            UDCheckDetalle = oForm.DataSources.UserDataSources.Item("UD_CMD");
        }

        private void CargarCombo()
        {
            SAPbobsCOM.Recordset mRS = null;

            //cbo Periodo
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"AbsEntry\",\"Code\",\"F_RefDate\",\"T_RefDate\"  FROM \"OFPR\" WHERE \"PeriodStat\" = 'N' ORDER BY 1");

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

            //cbo Moneda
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

            //Incluye IGV
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"U_MSSIC_IGVVEN\" FROM \"@MSSIC_CONFIG\"");

            if (mRS.RecordCount > 0)
            {
                IncluyeIGV = mRS.Fields.Item("U_MSSIC_IGVVEN").Value.ToString().Trim() == "Y" ? true : false;
            }

            //cargar centro de costo
            lstCentroCosto = new List<CentroCostoDE>();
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
        }

        private void ActualizarTipoCambio()
        {
            string fechasel = txtFechaDoc.Value.ToString();
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"Rate\" FROM \"ORTT\" WHERE \"Currency\" = '" + SimboloMonedaUSD + "' AND \"RateDate\" = '" + fechasel + "'");

            if (mRS.RecordCount > 0)
            {
                while (!mRS.EoF)
                {
                    //UDTCambio.Value = mRS.Fields.Item("Rate").Value.ToString().Trim();
                    //oForm.Items.Item("txtCod").Specific.value = "3.6;
                    txtTipoCambio.Value = mRS.Fields.Item("Rate").Value.ToString().Trim();
                    mRS.MoveNext();
                }
                BarraEstado.mostrarMensajeExito("Se actualizó el tipo de cambio");
            }
            else
            {
                BarraEstado.mostrarError("No se tiene registro del tipo de cambio para la fecha seleccionada");
                txtTipoCambio.Value = "0";
            }
        }

        private void CargarFechaTipoCambio()
        {
            string sfechacierre = lstperiodo.Where(o => o.id == CboPeriodo.Value).Select(x => x.fechafin).FirstOrDefault();
            DateTime FechaAsiento = Comunes.SetFechaHora(sfechacierre, "0000");

            if (FechaAsiento > DateTime.Now)
            {
                txtFechaDoc.Value = DateTime.Now.ToString("yyyyMMdd");
                Aplicacion.SBO_Application.MessageBox("No se tiene registro del tipo de cambio para el cierre del periodo seleccionado", 1, "OK");
            }
            else
            {
                txtFechaDoc.Value = FechaAsiento.ToString("yyyyMMdd");
            }

            ActualizarTipoCambio();
        }

        private void EjecutarProvision()
        {
            MtxOperaciones.FlushToDataSource();
            MtxComentarios.FlushToDataSource();

            List<OperacionDE> lstoperexcluidos = new List<OperacionDE>();
            for (int i = 0; i < DSComentarios.Size; i++)
            {
                OperacionDE oper = new OperacionDE();
                oper.docentrydoc = DSComentarios.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                oper.comentario = DSComentarios.GetValue("U_MSSIC_COMEN", i).Trim().ToString();
                lstoperexcluidos.Add(oper);
            }

            int numexcluidos = 0;
            DSComentarios.Clear();
            SumarTotalesTabla(false, "C");
            lstoperacionesel = new List<OperacionDE>();

            for (int i = 0; i < DSOperaciones.Size; i++)
            {
                if (DSOperaciones.GetValue("U_MSSIC_PROCE", i).Trim().ToString() == "N" && DSOperaciones.GetValue("U_MSSIC_NUMOP", i).Trim().ToString() != "")
                {
                    DSComentarios.InsertRecord(DSComentarios.Size);
                    DSComentarios.SetValue("U_MSSIC_NUMOP", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_NUMOP", i).Trim().ToString());
                    DSComentarios.SetValue("U_MSSIC_TDOCU", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_TDOCU", i).Trim().ToString());
                    DSComentarios.SetValue("U_MSSIC_CCLPR", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_CCLPR", i).Trim().ToString());
                    DSComentarios.SetValue("U_MSSIC_FEDOC", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_FEDOC", i).Trim().ToString());
                    //if (DSOperaciones.GetValue("U_MSSIC_MONED", i).Trim().ToString() == SimboloMonedaSOL)
                    //{
                    DSComentarios.SetValue("U_MSSIC_BASEI", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_BASEIN", i).Trim().ToString());
                    DSComentarios.SetValue("U_MSSIC_IGV", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_MOIGVN", i).Trim().ToString());
                    DSComentarios.SetValue("U_MSSIC_MONTO", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_MONTON", i).Trim().ToString());
                    DSComentarios.SetValue("U_MSSIC_SALDO", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_SALDON", i).Trim().ToString());
                    //}
                    //else
                    //{
                    //    DSComentarios.SetValue("U_MSSIC_BASEI", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_BASEIE", i).Trim().ToString());
                    //    DSComentarios.SetValue("U_MSSIC_IGV", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_MOIGVE", i).Trim().ToString());
                    //    DSComentarios.SetValue("U_MSSIC_MONTO", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_MONTOE", i).Trim().ToString());
                    //    DSComentarios.SetValue("U_MSSIC_SALDO", DSComentarios.Size - 1, DSOperaciones.GetValue("U_MSSIC_SALDOE", i).Trim().ToString());
                    //}

                    string nrooper = DSOperaciones.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                    if (lstoperexcluidos.Where(o => o.docentrydoc == nrooper).ToList().Count > 0)
                    {
                        DSComentarios.SetValue("U_MSSIC_COMEN", DSComentarios.Size - 1, lstoperexcluidos.Where(o => o.docentrydoc == nrooper).Select(p => p.comentario).FirstOrDefault());
                    }
                    numexcluidos = numexcluidos + 1;
                }
                else if (DSOperaciones.GetValue("U_MSSIC_PROCE", i).Trim().ToString() == "Y")
                {
                    OperacionDE oper = new OperacionDE();
                    oper.docentrydoc = DSOperaciones.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                    oper.moneda = DSOperaciones.GetValue("U_MSSIC_MONED", i).Trim().ToString();
                    lstoperacionesel.Add(oper);
                }
            }
            MtxComentarios.LoadFromDataSource();
            SumarTotalesTabla(true, "C");

            if (txtFechaDoc.Value.ToString() == "" || Comunes.SetDecimal(txtTipoCambio.Value.ToString()) == 0)
            {
                BarraEstado.mostrarError("Complete los datos de Fecha Ejecución y Tipo de Cambio");
                return;
            }

            if (lstoperacionesel.Count == 0)
            {
                BarraEstado.mostrarError("Selecciona Operaciones a ejecutar");
                return;
            }

            if (numexcluidos == 0)
            {
                CambiarEstadoPasos("1", true);
                CambiarEstadoPasos("2", true);
                BarraEstado.mostrarMensajeExito("Generando la previsualización de los asientos, este proceso puede demorar");
                ArmarAsientos();
                oForm.Items.Item("pnl3").Click(SAPbouiCOM.BoCellClickType.ct_Regular);
            }
            else
            {
                CambiarEstadoPasos("1", true);
                BarraEstado.mostrarMensajeExito("continuar con el siguiente paso");
                oForm.Items.Item("pnl2").Click(SAPbouiCOM.BoCellClickType.ct_Regular);
            }
        }

        private void ConfirmarComentarios()
        {
            bool validacion = true;

            if (Paso1 == false)
            {
                BarraEstado.mostrarError("No se ha completado correctamente el paso Anterior");
                oForm.Items.Item("pnl1").Click(SAPbouiCOM.BoCellClickType.ct_Regular);
                return;
            }

            if (lstoperacionesel.Count == 0)
            {
                BarraEstado.mostrarError("Selecciona Operaciones a ejecutar");
                return;
            }

            MtxComentarios.FlushToDataSource();
            for (int i = 0; i < DSComentarios.Size; i++)
            {
                if (DSComentarios.GetValue("U_MSSIC_NUMOP", i).Trim().ToString() != "" && DSComentarios.GetValue("U_MSSIC_COMEN", i).Trim().ToString() == "")
                {
                    string NumOC = DSComentarios.GetValue("U_MSSIC_NUMOP", i).Trim().ToString();
                    BarraEstado.mostrarError(string.Format("Sustentar el motivo por el que no se procesará el documento: {0}", NumOC));
                    validacion = false;
                }
            }

            if (validacion)
            {
                if (txtFechaDoc.Value.ToString() == "" || Comunes.SetDecimal(txtTipoCambio.Value.ToString()) == 0)
                {
                    BarraEstado.mostrarError("Complete los datos de Fecha Ejecución y Tipo de Cambio");
                }
                else
                {
                    CambiarEstadoPasos("2", true);
                    BarraEstado.mostrarMensajeExito("Generando la previsualización de los asientos, este proceso puede demorar");
                    ArmarAsientos();
                    oForm.Items.Item("pnl3").Click(SAPbouiCOM.BoCellClickType.ct_Regular);
                }
            }
        }

        private void ArmarAsientos()
        {
            List<OperacionDE> lstOperSel = new List<OperacionDE>();
            DSAsientos.Clear();
            SumarTotalesTabla(false, "A");

            if (Paso1 == false || Paso2 == false)
            {
                BarraEstado.mostrarError("No se ha completado correctamente los pasos Anteriores");
                oForm.Items.Item("pnl1").Click(SAPbouiCOM.BoCellClickType.ct_Regular);
                return;
            }

            lstAsientos = new List<AsientoContableDE>();
            ConfiguracionDE cuentacontable = CargarCuentas();

            if (lstoperacionesel.Count > 0 && cuentacontable != null)
            {
                foreach (OperacionDE oper in lstoperacionesel)
                {
                    lstOperSel = new List<OperacionDE>();
                    lstOperSel = lstoperacionedetalle.Where(o => o.docentrydoc == oper.docentrydoc).ToList();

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
                    //String operlinea = oper.docentrydoc;
                    TipoCambio = Comunes.SetDecimal(txtTipoCambio.Value.ToString());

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

                        decimal montototallineasol = lstoperacionedetalle.Where(o => o.docentrydoc == oper.docentrydoc).Sum(o => decimal.Round(o.saldo_usd * TipoCambio, CantidadDecimalesGeneral));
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
                        return;
                    }

                    //CUENTA CONTABLE
                    AsientoDet = new AsientoContableDE();
                    AsientoDet.linea = lineaasientodet;
                    AsientoDet.codclienteprov = lstOperSel.Select(o => o.clieprov).FirstOrDefault();
                    AsientoDet.iddocumento = oper.docentrydoc;
                    AsientoDet.tipodoc = lstOperSel.Select(o => o.tipodoc).FirstOrDefault();
                    AsientoDet.cuentacodigo = lstOperSel.Select(o => o.clieprov).FirstOrDefault();

                    if (monedaOper == SimboloMonedaSOL)
                    {
                        if (ValidaCtaExteriorRelacionado(AsientoDet.codclienteprov))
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
                        if (ValidaCtaExteriorRelacionado(AsientoDet.codclienteprov))
                        {
                            AsientoDet.cuentasociada = cuentacontable.CtaGastoExtRelVenta_usd;
                        }
                        else
                        {
                            AsientoDet.cuentasociada = cuentacontable.CtaGastoVenta_usd;
                        }
                    }

                    AsientoDet.moneda = monedaOper;
                    if (AsientoDet.tipodoc == ListValues.TD_ENTREGA)
                    {
                        AsientoDet.debitoME = Math.Round(montoUSD, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                        AsientoDet.creditoME = 0;
                        AsientoDet.debitoMN = Math.Round(montoSOL, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                        AsientoDet.creditoMN = 0;
                    }
                    else if (AsientoDet.tipodoc == ListValues.TD_DEVOLUCION)
                    {
                        AsientoDet.debitoME = 0;
                        AsientoDet.creditoME = Math.Round(montoUSD, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                        AsientoDet.debitoMN = 0;
                        AsientoDet.creditoMN = Math.Round(montoSOL, CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
                    }
                    AsientoDet.comentario = lstoperacionedetalle.Where(o => o.docentrydoc == oper.docentrydoc).Select(o => o.comentariodoc).FirstOrDefault();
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

                        if (AsientoDet.tipodoc == ListValues.TD_ENTREGA)
                        {
                            AsientoDet.debitoME = 0;
                            AsientoDet.creditoME = igvUSD;
                            AsientoDet.debitoMN = 0;
                            AsientoDet.creditoMN = igvSOL;
                        }
                        else if (AsientoDet.tipodoc == ListValues.TD_DEVOLUCION)
                        {
                            AsientoDet.debitoME = igvUSD;
                            AsientoDet.creditoME = 0;
                            AsientoDet.debitoMN = igvSOL;
                            AsientoDet.creditoMN = 0;
                        }
                        AsientoDet.comentario = lstoperacionedetalle.Where(o => o.docentrydoc == oper.docentrydoc).Select(o => o.comentariodoc).FirstOrDefault();
                        AsientoDet.baselinea = "";
                        lstAsientos.Add(AsientoDet);
                    }

                    foreach (OperacionDE item in lstoperacionedetalle.Where(o => o.docentrydoc == oper.docentrydoc).ToList())
                    {
                        if ((item.moneda == SimboloMonedaSOL && item.saldo_sol > 0) || (item.moneda == SimboloMonedaUSD && item.saldo_usd > 0))
                        {
                            lineaasientodet = lineaasientodet + 1;

                            AsientoDet = new AsientoContableDE();
                            AsientoDet.linea = lineaasientodet;
                            AsientoDet.codclienteprov = lstOperSel.Select(o => o.clieprov).FirstOrDefault();
                            AsientoDet.iddocumento = oper.docentrydoc;
                            AsientoDet.tipodoc = lstOperSel.Select(o => o.tipodoc).FirstOrDefault();
                            AsientoDet.cuentacodigo = item.AcctCode;
                            AsientoDet.cuentasociada = item.AcctCode;
                            AsientoDet.moneda = monedaOper;

                            if (AsientoDet.tipodoc == ListValues.TD_ENTREGA)
                            {
                                AsientoDet.debitoME = 0;
                                AsientoDet.debitoMN = 0;
                                if (monedaOper == SimboloMonedaSOL)
                                {
                                    AsientoDet.creditoME = decimal.Round(item.saldo_usd, CantidadDecimalesGeneral);
                                    AsientoDet.creditoMN = decimal.Round(item.saldo_sol, CantidadDecimalesGeneral);
                                }
                                else
                                {
                                    AsientoDet.creditoME = decimal.Round(item.saldo_usd, CantidadDecimalesGeneral);
                                    AsientoDet.creditoMN = decimal.Round(item.saldo_usd * TipoCambio, CantidadDecimalesGeneral);
                                }
                            }
                            else if (AsientoDet.tipodoc == ListValues.TD_DEVOLUCION)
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
                            AsientoDet.comentario = lstoperacionedetalle.Where(o => o.docentrydoc == oper.docentrydoc).Select(o => o.comentariodoc).FirstOrDefault();
                            AsientoDet.baselinea = item.linenum.ToString();
                            lstAsientos.Add(AsientoDet);
                        }
                    }
                }
                MtxOperaciones.LoadFromDataSource();

                if (lstAsientos.Count > 0)
                {
                    bool validacion = true;
                    foreach (AsientoContableDE item in lstAsientos)
                    {
                        DSAsientos.InsertRecord(DSAsientos.Size);
                        DSAsientos.SetValue("U_MSSIC_NUMOP", DSAsientos.Size - 1, item.iddocumento);
                        DSAsientos.SetValue("U_MSSIC_TDOCU", DSAsientos.Size - 1, item.tipodoc);
                        DSAsientos.SetValue("U_MSSIC_CUCSN", DSAsientos.Size - 1, item.cuentacodigo);
                        DSAsientos.SetValue("U_MSSIC_CUASO", DSAsientos.Size - 1, item.cuentasociada);
                        DSAsientos.SetValue("U_MSSIC_MONED", DSAsientos.Size - 1, item.moneda);
                        DSAsientos.SetValue("U_MSSIC_DEBME", DSAsientos.Size - 1, item.debitoME.ToString());
                        DSAsientos.SetValue("U_MSSIC_CREME", DSAsientos.Size - 1, item.creditoME.ToString());
                        DSAsientos.SetValue("U_MSSIC_DEBMN", DSAsientos.Size - 1, item.debitoMN.ToString());
                        DSAsientos.SetValue("U_MSSIC_CREMN", DSAsientos.Size - 1, item.creditoMN.ToString());

                        if (item.cuentacodigo == "" || item.cuentasociada == "")
                        {
                            BarraEstado.mostrarError("No se pudo recuperar la Cta Mayor de la Operación: " + item.iddocumento);
                            validacion = false;
                        }
                    }

                    MtxAsientos.LoadFromDataSource();
                    SumarTotalesTabla(true, "A");

                    if (validacion)
                    {
                        CambiarEstadoPasos("3", true);
                    }
                }
                else
                {
                    BarraEstado.mostrarError("No se cargaron correctamente los Asientos, revisar los pasos anteriores");
                    MtxAsientos.LoadFromDataSource();
                    return;
                }
            }
        }
        private void GenerarAsientos()
        {
            BarraEstado.mostrarMensaje("Se esta generando los asientos, este proceso puede demorar... por favor espere");
            bool proceso = true;

            if (Paso1 == false || Paso2 == false || Paso3 == false)
            {
                BarraEstado.mostrarError("No se ha completado correctamente los pasos Anteriores");
                oForm.Items.Item("pnl1").Click(SAPbouiCOM.BoCellClickType.ct_Regular);
                return;
            }

            if (!Aplicacion.SBO_Company.InTransaction)
                Aplicacion.SBO_Company.StartTransaction();

            if (lstAsientos.Count > 0)
            {
                IEnumerable<string> lstnumdoc = lstAsientos.Select(o => o.iddocumento).Distinct();

                foreach (string item in lstnumdoc)
                {
                    string fechadoc = txtFechaDoc.Value.ToString();
                    OperacionDE oper = lstoperaciones.Find(o => o.docentrydoc == item);

                    SAPbobsCOM.JournalEntries JournalEntries = null;
                    JournalEntries = null;
                    JournalEntries = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oJournalEntries);
                    JournalEntries.ReferenceDate = Comunes.SetFechaHora(fechadoc, "0000");
                    JournalEntries.TransactionCode = "PRVI";
                    JournalEntries.DueDate = Comunes.SetFechaHora(fechadoc, "0000");
                    JournalEntries.TaxDate = Comunes.SetFechaHora(fechadoc, "0000");
                    JournalEntries.Memo = "Asiento de Provision de Ingreso";
                    JournalEntries.Reference = oper.clieprov.ToString();
                    JournalEntries.Reference2 = oper.numdoc.ToString();
                    JournalEntries.UserFields.Fields.Item("U_MSS_IC_PROIC").Value = "Y";
                    JournalEntries.UserFields.Fields.Item("U_MSS_IC_TASIC").Value = ListValues.TA_API;
                    //JournalEntries.UserFields.Fields.Item("U_MSS_IC_INCIGV").Value = IncluyeIGV ? "Y" : "N";
                    SAPbobsCOM.Recordset mRS = null;
                    foreach (AsientoContableDE asiento in lstAsientos.Where(o => o.iddocumento == item).OrderBy(x => x.linea).ToList())
                    {
                        int numlinea = asiento.linea;
                        JournalEntries.Lines.SetCurrentLine(numlinea);
                        JournalEntries.Lines.AccountCode = asiento.cuentasociada;
                        if (asiento.linea == 0)
                        {
                            //  JournalEntries.Lines.ShortName = asiento.codclienteprov;
                        }

                        mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                        mRS.DoQuery($"SELECT \"LicTradNum\", \"CardName\" FROM \"OCRD\" WHERE \"CardCode\" = '{asiento.codclienteprov}' ");
                        string lictradnum = "";
                        string cardname = "";
                        if (mRS.RecordCount > 0)
                        {
                            lictradnum = mRS.Fields.Item("LicTradNum").Value.ToString().Trim();
                            cardname = mRS.Fields.Item("CardName").Value.ToString().Trim();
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
                        JournalEntries.Lines.UserFields.Fields.Item("U_MSS_IC_LINUM").Value = asiento.baselinea;

                        JournalEntries.Lines.UserFields.Fields.Item("U_MSS_RUCSN").Value = lictradnum;
                        JournalEntries.Lines.UserFields.Fields.Item("U_MSS_NOMSN").Value = cardname;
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
                        return;
                    }
                    else
                    {
                        string docEntry = Aplicacion.SBO_Company.GetNewObjectKey();
                        foreach (AsientoContableDE asiento in lstAsientos.Where(o => o.iddocumento == item).ToList())
                        {
                            asiento.idasiento = docEntry;
                        }
                    }
                }

                if (proceso)
                {
                    ActualizarOrdenes(lstAsientos);
                }


                if (Aplicacion.SBO_Company.InTransaction)
                    Aplicacion.SBO_Company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);

                //BarraEstado.mostrarMensajeExito("Se creó el(los) asiento(s) con éxito");
                Aplicacion.SBO_Application.MessageBox("Se creó el(los) asiento(s) con éxito", 1, "OK");
                BuscarOrdenes();
            }
        }

        private void ActualizarOrdenes(List<AsientoContableDE> lstasientoproc)
        {
            List<OperacionDE> lstComentarios = RegComentario();
            List<OperacionReprovisionarDE> lstOperReprovisionar = new List<OperacionReprovisionarDE>();
            lstOperReprovisionar = Consultas.ListaOperacionesReprovisionar("I");

            SAPbobsCOM.GeneralService Service = Aplicacion.SBO_Company.GetCompanyService().GetGeneralService("MSSIC_PINGCOS");
            SAPbobsCOM.GeneralData mOperProvision = Service.GetDataInterface(SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralData);

            foreach (OperacionDE oper in lstoperaciones)
            {
                List<OperacionDE> lstOperSel = new List<OperacionDE>();
                lstOperSel = lstoperacionesel.Where(o => o.docentrydoc == oper.docentrydoc).ToList();

                string numoper = oper.docentrydoc;
                string id = lstasientoproc.Where(o => o.iddocumento == numoper).Select(a => a.idasiento).FirstOrDefault();
                string comentario = lstComentarios.Where(o => o.docentrydoc == numoper).Select(p => p.comentario).FirstOrDefault();

                if (oper.registro == ListValues.REG_N)
                {
                    mOperProvision.SetProperty("Code", getNextCode());
                    mOperProvision.SetProperty("U_MSSIC_PERIO", CboPeriodo.Value.ToString());
                    mOperProvision.SetProperty("U_MSSIC_ESREG", "A");
                    mOperProvision.SetProperty("U_MSSIC_NUMOP", oper.docentrydoc);
                    mOperProvision.SetProperty("U_MSSIC_NUMDO", oper.numdoc);
                    mOperProvision.SetProperty("U_MSSIC_TDOCU", oper.tipodoc);
                    mOperProvision.SetProperty("U_MSSIC_CCLPR", oper.clieprov);
                    mOperProvision.SetProperty("U_MSSIC_FEDOC", oper.fechadoc);
                    mOperProvision.SetProperty("U_MSSIC_FECONT", oper.fechaconta);
                    mOperProvision.SetProperty("U_MSSIC_FEDEV", oper.fechadev);
                    mOperProvision.SetProperty("U_MSSIC_MONED", oper.moneda);
                    mOperProvision.SetProperty("U_MSSIC_MONTON", oper.monto_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_BASEIN", oper.base_imp_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SALDON", oper.saldo_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_MOIGVN", oper.igv_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SAIGVN", oper.igv_saldo_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_MONTOE", oper.monto_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_BASEIE", oper.base_imp_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SALDOE", oper.saldo_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_MOIGVE", oper.igv_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SAIGVE", oper.igv_saldo_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_PROCE", oper.procesado);
                    mOperProvision.SetProperty("U_MSSIC_USUDO", oper.usuario_doc);
                    mOperProvision.SetProperty("U_MSSIC_TPCAM", txtTipoCambio.Value.ToString()); //oper.tipo_cambio.ToString());
                    mOperProvision.SetProperty("U_MSSIC_PROIC", "I");
                    mOperProvision.SetProperty("U_MSSIC_INCIGV", IncluyeIGV ? "Y" : "N");

                    if (lstOperSel.Count > 0)
                    {
                        mOperProvision.SetProperty("U_MSSIC_COMEN", "");
                        mOperProvision.SetProperty("U_MSSIC_ESTAD", ListValues.EST_PROC);
                        mOperProvision.SetProperty("U_MSSIC_NASIE", id);
                    }
                    else
                    {
                        mOperProvision.SetProperty("U_MSSIC_COMEN", comentario);
                        mOperProvision.SetProperty("U_MSSIC_ESTAD", ListValues.EST_SINP);
                        mOperProvision.SetProperty("U_MSSIC_NASIE", "");
                    }

                    string Facturasincluidas = string.Join(",", lstfacturaoperacion.Where(x => x.DocEntryOper == oper.docentrydoc && x.IncluidoenProvision == true).Select(x => x.DocEntryFact).Distinct().ToList());
                    mOperProvision.SetProperty("U_MSSIC_FACHIS", Facturasincluidas);

                    Service.Add(mOperProvision);
                }
                else if (oper.registro == ListValues.REG_A)
                {
                    SAPbobsCOM.GeneralDataParams searchParams = Service.GetDataInterface(SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralDataParams);
                    searchParams.SetProperty("Code", oper.code);

                    mOperProvision = Service.GetByParams(searchParams);
                    mOperProvision.SetProperty("U_MSSIC_PROCE", oper.procesado);
                    mOperProvision.SetProperty("U_MSSIC_TPCAM", txtTipoCambio.Value.ToString()); // oper.tipo_cambio.ToString());
                    mOperProvision.SetProperty("U_MSSIC_INCIGV", IncluyeIGV ? "Y" : "N");
                    mOperProvision.SetProperty("U_MSSIC_MONTON", oper.monto_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_BASEIN", oper.base_imp_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SALDON", oper.saldo_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_MOIGVN", oper.igv_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SAIGVN", oper.igv_saldo_sol.ToString());
                    mOperProvision.SetProperty("U_MSSIC_MONTOE", oper.monto_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_BASEIE", oper.base_imp_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SALDOE", oper.saldo_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_MOIGVE", oper.igv_usd.ToString());
                    mOperProvision.SetProperty("U_MSSIC_SAIGVE", oper.igv_saldo_usd.ToString());

                    if (lstOperSel.Count > 0)
                    {
                        mOperProvision.SetProperty("U_MSSIC_COMEN", "");
                        mOperProvision.SetProperty("U_MSSIC_ESTAD", ListValues.EST_PROC);
                        mOperProvision.SetProperty("U_MSSIC_NASIE", id);
                    }
                    else
                    {
                        mOperProvision.SetProperty("U_MSSIC_COMEN", comentario);
                        mOperProvision.SetProperty("U_MSSIC_ESTAD", ListValues.EST_SINP);
                        mOperProvision.SetProperty("U_MSSIC_NASIE", "");
                    }

                    string Facturasincluidas = string.Join(",", lstfacturaoperacion.Where(x => x.DocEntryOper == oper.docentrydoc && x.IncluidoenProvision == true).Select(x => x.DocEntryFact).Distinct().ToList());
                    mOperProvision.SetProperty("U_MSSIC_FACHIS", Facturasincluidas);

                    Service.Update(mOperProvision);

                }

                //validar operaciones reprovision
                if (lstOperSel.Count > 0)
                {
                    ActualizarCampoProvisionOrdenes(oper, id);
                    ValidarOperacionEsReprovision(lstOperReprovisionar, oper);
                }
            }
        }

        private void ActualizarCampoProvisionOrdenes(OperacionDE oper, string docentryasiento)
        {
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            mRS.DoQuery($@"UPDATE ""ORDR"" SET ""U_MSS_IC_NRAPI"" = {docentryasiento} WHERE ""DocEntry"" = {oper.docentrydoc} ");

            if (mRS != null)
            {
                Comunes.LiberarObjetoGenerico(mRS);
            }
        }

        private void ValidarOperacionEsReprovision(List<OperacionReprovisionarDE> lstOperReprovisionar, OperacionDE oper)
        {
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            foreach (OperacionReprovisionarDE repro in lstOperReprovisionar.Where(x => x.docentryope == oper.docentrydoc))
            {
                mRS.DoQuery("UPDATE \"@MSSIC_PINGCOS\" SET \"U_MSSIC_REPROV\" = 'N' WHERE \"Code\" = '" + repro.code + "' ");
            }

            if (mRS != null)
            {
                Comunes.LiberarObjetoGenerico(mRS);
            }
        }

        public string getNextCode()
        {
            string res = "";
            SAPbobsCOM.Recordset oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRS.DoQuery("SELECT TOP 1 \"Code\" + 1 AS \"Code\" FROM \"@MSSIC_PINGCOS\" ORDER BY  \"Code\" DESC ");
            if (oRS.RecordCount > 0)
            {
                res = oRS.Fields.Item("Code").Value.ToString();
            }
            else
            {
                res = "1";
            }
            return res;
        }
        private void LimpiarTablas()
        {
            DSOperaciones.Clear();
            DSComentarios.Clear();
            DSAsientos.Clear();

            MtxOperaciones.LoadFromDataSource();
            MtxComentarios.LoadFromDataSource();
            MtxAsientos.LoadFromDataSource();

            lstoperacionesel = new List<OperacionDE>();
        }

        private void BuscarOrdenes()
        {
            SAPbobsCOM.Recordset mRS = null;
            SAPbobsCOM.Recordset mRSFact = null;
            SAPbouiCOM.ProgressBar oProgressBarDatos = null;
            SAPbouiCOM.ProgressBar oProgressBarFact = null;
            lstoperaciones = new List<OperacionDE>();
            lstoperacionesel = new List<OperacionDE>();
            lstoperacionedetalle = new List<OperacionDE>();
            lstfacturaoperacion = new List<FacturaNotaOperacionDE>();
            List<OperacionDE> lstOperacionFiltrado = new List<OperacionDE>();
            oForm.Freeze(true);

            try
            {
                CambiarEstadoPasos("0", false);
                CargarFechaTipoCambio();

                oForm.Items.Item("pnl1").Click(SAPbouiCOM.BoCellClickType.ct_Regular);

                if (CboPeriodo.Value.ToString() == "" || CboMoneda.Value.ToString() == "")
                {
                    BarraEstado.mostrarError("Debe seleccionar el Periodo y la Moneda");
                    return;
                }


                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRSFact = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                DSOperaciones.Clear();
                DSComentarios.Clear();
                DSAsientos.Clear();

                SumarTotalesTabla(false, "O");

                //LISTAR OPERACIONES
                BarraEstado.mostrarMensaje("Iniciando proceso de obtener Operaciones, por favor espere...");

                string codusuario = UDUsuario.Value == "" ? "0" : UDCodUsuario.Value;

                lstoperacionedetalle = OperacionesXSJS.ListaOperacionesXSJS(CboPeriodo.Value, CboMoneda.Value, "I", codusuario, UDSocio.Value, SimboloMonedaSOL, lstCentroCosto);

                //mRS.DoQuery("CALL MSS_IC_LST_OPERACIONES_PROV (" + CboPeriodo.Value + ",'" + CboMoneda.Value + "','I')");
                if (lstoperacionedetalle.Count() > 0)
                {
                    //while (!mRS.EoF)
                    //{
                    //    OperacionDE OperDet = new OperacionDE();
                    //    OperDet.code = mRS.Fields.Item("Code").Value.ToString();
                    //    OperDet.periodo = mRS.Fields.Item("U_MSSIC_PERIO").Value.ToString();
                    //    OperDet.registro = mRS.Fields.Item("U_MSSIC_ESREG").Value.ToString();
                    //    OperDet.docentrydoc = mRS.Fields.Item("U_MSSIC_NUMOP").Value.ToString();
                    //    OperDet.numdoc = mRS.Fields.Item("U_MSSIC_NUMDO").Value.ToString();
                    //    OperDet.tipodoc = mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString();
                    //    OperDet.clieprov = mRS.Fields.Item("U_MSSIC_CCLPR").Value.ToString();
                    //    OperDet.razonsocial = mRS.Fields.Item("CardName").Value.ToString();
                    //    OperDet.itemdescripcion = mRS.Fields.Item("ItemName").Value.ToString();
                    //    OperDet.moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();
                    //    OperDet.fechadoc = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDOC").Value.ToString("yyyyMMdd"), "0000");
                    //    OperDet.fechaconta = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECONT").Value.ToString("yyyyMMdd"), "0000");
                    //    OperDet.fechadev = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDEV").Value.ToString("yyyyMMdd"), "0000");
                    //    OperDet.monto_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTON").Value.ToString());
                    //    OperDet.base_imp_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_BASEIN").Value.ToString());
                    //    OperDet.igv_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVN").Value.ToString());
                    //    OperDet.saldo_sol = OperDet.base_imp_sol;
                    //    OperDet.igv_saldo_sol = OperDet.igv_sol;

                    //    if (OperDet.moneda == SimboloMonedaSOL)
                    //    {
                    //        OperDet.monto_usd = 0;
                    //        OperDet.base_imp_usd = 0;
                    //        OperDet.igv_usd = 0;
                    //    }
                    //    else
                    //    {
                    //        OperDet.monto_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTOE").Value.ToString());
                    //        OperDet.base_imp_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_BASEIE").Value.ToString());
                    //        OperDet.igv_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVE").Value.ToString());
                    //        OperDet.saldo_usd = OperDet.base_imp_usd;
                    //        OperDet.igv_saldo_usd = OperDet.igv_usd;
                    //    }

                    //    OperDet.AcctCode = mRS.Fields.Item("AcctCode").Value.ToString();
                    //    OperDet.OcrCode = mRS.Fields.Item("OcrCode").Value.ToString();
                    //    OperDet.OcrCode2 = mRS.Fields.Item("OcrCode2").Value.ToString();
                    //    OperDet.OcrCode3 = mRS.Fields.Item("OcrCode3").Value.ToString();
                    //    OperDet.OcrCode4 = mRS.Fields.Item("OcrCode4").Value.ToString();
                    //    OperDet.OcrCode5 = mRS.Fields.Item("OcrCode5").Value.ToString();
                    //    OperDet.OcrDescripcion = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode").Value.ToString());
                    //    OperDet.OcrDescripcion2 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode2").Value.ToString());
                    //    OperDet.OcrDescripcion3 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode3").Value.ToString());
                    //    OperDet.OcrDescripcion4 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode4").Value.ToString());
                    //    OperDet.OcrDescripcion5 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode5").Value.ToString());
                    //    OperDet.Project = mRS.Fields.Item("Project").Value.ToString();
                    //    OperDet.procesado = mRS.Fields.Item("U_MSSIC_PROCE").Value.ToString();
                    //    OperDet.estado = mRS.Fields.Item("U_MSSIC_ESTAD").Value.ToString();
                    //    OperDet.asiento = mRS.Fields.Item("U_MSSIC_NASIE").Value.ToString();
                    //    //OperDet.asientorev = mRS.Fields.Item("U_MSSIC_NASIER").Value.ToString();
                    //    OperDet.comentario = mRS.Fields.Item("U_MSSIC_COMEN").Value.ToString();
                    //    OperDet.usuario_doc = mRS.Fields.Item("U_MSSIC_USUDO").Value.ToString();
                    //    OperDet.inventariable = mRS.Fields.Item("InvntItem").Value.ToString();
                    //    OperDet.itemcode = mRS.Fields.Item("ItemCode").Value.ToString();
                    //    OperDet.tipomovimiento = mRS.Fields.Item("U_MSS_TIP").Value.ToString();
                    //    OperDet.comentariodoc = mRS.Fields.Item("Comments").Value.ToString();
                    //    OperDet.doc_reference1 = mRS.Fields.Item("U_SYP_REFERENCE1").Value.ToString();
                    //    OperDet.doc_reference2 = mRS.Fields.Item("U_SYP_REFERENCE2").Value.ToString();
                    //    OperDet.doc_reference3 = mRS.Fields.Item("U_SYP_REFERENCE3").Value.ToString();
                    //    OperDet.linenum = Convert.ToInt32(mRS.Fields.Item("LineNum").Value.ToString());
                    //    OperDet.DocStatus = mRS.Fields.Item("DocStatus").Value.ToString();
                    //    OperDet.CANCELED = mRS.Fields.Item("CANCELED").Value.ToString() == "Y" ? true : false;
                    //    OperDet.incluirenlista = true;
                    //    lstoperacionedetalle.Add(OperDet);

                    //    mRS.MoveNext();
                    //}

                    //VALIDAR OPERACIONES CANCELADAS
                    List<string> lstOperacionCancelada = lstoperacionedetalle.Where(x => x.CANCELED == true).Select(x => x.docentrydoc).Distinct().ToList();
                    foreach (string DEOper in lstOperacionCancelada)
                    {
                        string tipodoc = lstoperacionedetalle.Where(x => x.docentrydoc == DEOper).Select(x => x.tipodoc).FirstOrDefault();

                        if (!Consultas.ValidarDocumentoCanceladoMismoPeriodo(DEOper, tipodoc, CboPeriodo.Value))
                        {
                            foreach (OperacionDE oper in lstoperacionedetalle.Where(x => x.docentrydoc == DEOper).ToList())
                            {
                                oper.incluirenlista = false;
                            }
                        }
                    }

                    //APLICAR FILTROS
                    //if (UDUsuario.Value.Trim() == "" && UDSocio.Value.Trim() != "")
                    //{
                    //    lstOperacionFiltrado = lstoperacionedetalle.Where(o => o.incluirenlista == true && o.clieprov.Contains(UDSocio.Value.Trim())).ToList();
                    //}
                    //else if (UDUsuario.Value.Trim() != "" && UDSocio.Value.Trim() == "")
                    //{
                    //    lstOperacionFiltrado = lstoperacionedetalle.Where(o => o.incluirenlista == true && o.usuario_doc.Contains(UDUsuario.Value.Trim())).ToList();
                    //}
                    //else if (UDUsuario.Value.Trim() != "" && UDSocio.Value.Trim() != "")
                    //{
                    //    lstOperacionFiltrado = lstoperacionedetalle.Where(o => o.incluirenlista == true && o.usuario_doc.Contains(UDUsuario.Value.Trim()) && o.clieprov.Contains(UDSocio.Value.Trim())).ToList();
                    //}
                    //else
                    //{
                    lstOperacionFiltrado = lstoperacionedetalle.Where(o => o.incluirenlista == true).ToList();
                    //}

                    //FACTURAS
                    if (lstOperacionFiltrado.Count > 0)
                    {
                        lstfacturaoperacion = FacturasXSJS.ListaFacturasXSJS(CboPeriodo.Value, CboMoneda.Value, "I", UDCodUsuario.Value, UDSocio.Value, SimboloMonedaSOL, lstCentroCosto);

                        //mRSFact.DoQuery("CALL MSS_IC_LST_FACTURAS_OPERACIONES (" + CboPeriodo.Value + ",'" + CboMoneda.Value + "','I')");
                        //if (mRSFact.RecordCount > 0)
                        //{
                        //    while (!mRSFact.EoF)
                        //    {
                        //        FacturaNotaOperacionDE factura = new FacturaNotaOperacionDE();
                        //        factura.DocEntryFact = mRSFact.Fields.Item("DocEntryFac").Value.ToString();
                        //        factura.DocEntryOper = mRSFact.Fields.Item("DocEntryDoc").Value.ToString();
                        //        factura.DocDate = Comunes.SetFechaHora(mRSFact.Fields.Item("DocDate").Value.ToString("yyyyMMdd"), "0000");
                        //        factura.ItemCode = mRSFact.Fields.Item("ItemCode").Value.ToString();
                        //        factura.BaseSOL = Comunes.SetDecimal(mRSFact.Fields.Item("BaseSOL").Value.ToString());
                        //        factura.IgvSOL = Comunes.SetDecimal(mRSFact.Fields.Item("IgvSOL").Value.ToString());
                        //        factura.TotalSOL = Comunes.SetDecimal(mRSFact.Fields.Item("TotalSOL").Value.ToString());
                        //        factura.BaseUSD = Comunes.SetDecimal(mRSFact.Fields.Item("BaseUSD").Value.ToString());
                        //        factura.IgvUSD = Comunes.SetDecimal(mRSFact.Fields.Item("IgvUSD").Value.ToString());
                        //        factura.TotalUSD = Comunes.SetDecimal(mRSFact.Fields.Item("TotalUSD").Value.ToString());
                        //        factura.BaseLineFact = Convert.ToInt32(mRSFact.Fields.Item("BaseLine").Value.ToString());
                        //        factura.LineNumOper = Convert.ToInt32(mRSFact.Fields.Item("LineNum").Value.ToString());

                        //        lstfacturaoperacion.Add(factura);
                        //        mRSFact.MoveNext();
                        //    }
                        //}
                    }

                    //VALIDAR SALDO OPERACIONES
                    List<string> lstOperacionAProvisionar = lstOperacionFiltrado.Select(x => x.docentrydoc).Distinct().ToList();

                    int ProgressFact = 0;
                    oProgressBarFact = Aplicacion.SBO_Application.StatusBar.CreateProgressBar("Validando registros...", lstOperacionAProvisionar.Count(), true);
                    oProgressBarFact.Text = "Validando registros...";

                    foreach (string DEoper in lstOperacionAProvisionar)
                    {
                        //validar factura
                        foreach (FacturaNotaOperacionDE fact in lstfacturaoperacion.Where(x => x.DocEntryOper == DEoper))
                        {
                            foreach (OperacionDE Oper in lstOperacionFiltrado.Where(x => x.docentrydoc == DEoper && x.itemcode == fact.ItemCode && x.linenum == fact.LineNumOper))
                            {
                                fact.IncluidoenProvision = true;
                                Oper.saldo_sol = Oper.saldo_sol - fact.BaseSOL;
                                Oper.igv_saldo_sol = Oper.igv_saldo_sol - fact.IgvSOL;

                                if (Oper.moneda == SimboloMonedaUSD)
                                {
                                    Oper.saldo_usd = Oper.saldo_usd - fact.BaseUSD;
                                    Oper.igv_saldo_usd = Oper.igv_saldo_usd - fact.IgvUSD;
                                }
                            }
                        }

                        ProgressFact += 1;
                        oProgressBarFact.Value = ProgressFact;
                    }
                    oProgressBarFact.Stop();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oProgressBarFact);
                    oProgressBarFact = null;

                    if (lstOperacionFiltrado.Count > 0)
                    {
                        lstoperaciones = lstOperacionFiltrado
                            .Where(x => (x.moneda == SimboloMonedaSOL && x.saldo_sol > 0) || (x.moneda == SimboloMonedaUSD && x.saldo_usd > 0))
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
                            fechaVuelo = cl.First().fechaVuelo,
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
                            int Progress = 0;
                            oProgressBarDatos = Aplicacion.SBO_Application.StatusBar.CreateProgressBar("Cargando registros...", lstoperaciones.Count(), true);
                            oProgressBarDatos.Text = "Cargando registros...";

                            foreach (OperacionDE item in lstoperaciones)
                            {
                                item.monto_sol = lstOperacionFiltrado.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.monto_sol);
                                item.base_imp_sol = lstOperacionFiltrado.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.base_imp_sol);
                                item.igv_sol = lstOperacionFiltrado.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.igv_sol);
                                item.monto_usd = lstOperacionFiltrado.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.monto_usd);
                                item.base_imp_usd = lstOperacionFiltrado.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.base_imp_usd);
                                item.igv_usd = lstOperacionFiltrado.Where(o => o.docentrydoc == item.docentrydoc).Sum(x => x.igv_usd);

                                DSOperaciones.InsertRecord(DSOperaciones.Size);
                                DSOperaciones.SetValue("Code", DSOperaciones.Size - 1, item.code);
                                //DSOperaciones.SetValue("U_MSSIC_PERIO", DSOperaciones.Size - 1, item.periodo);
                                //DSOperaciones.SetValue("U_MSSIC_ESREG", DSOperaciones.Size - 1, item.registro);
                                DSOperaciones.SetValue("U_MSSIC_NUMOP", DSOperaciones.Size - 1, item.docentrydoc);
                                DSOperaciones.SetValue("U_MSSIC_NUMDO", DSOperaciones.Size - 1, item.numdoc);

                                if (item.tipodoc == "IEM")
                                {
                                    DSOperaciones.SetValue("U_MSSIC_TDOCU", DSOperaciones.Size - 1, "OrdenVenta");
                                }
                                else
                                {
                                    DSOperaciones.SetValue("U_MSSIC_TDOCU", DSOperaciones.Size - 1, item.tipodoc);
                                }

                                //DSOperaciones.SetValue("U_MSSIC_TDOCU", DSOperaciones.Size - 1, item.tipodoc);
                                DSOperaciones.SetValue("U_MSSIC_CCLPR", DSOperaciones.Size - 1, item.clieprov);
                                DSOperaciones.SetValue("U_MSSIC_NCLPR", DSOperaciones.Size - 1, item.razonsocial);
                                //DSOperaciones.SetValue("U_MSSIC_MONED", DSOperaciones.Size - 1, item.moneda);
                                DSOperaciones.SetValue("U_MSSIC_FEDOC", DSOperaciones.Size - 1, item.fechadoc.ToString("yyyyMMdd"));
                                DSOperaciones.SetValue("U_MSSIC_FEVUE", DSOperaciones.Size - 1, item.fechaVuelo.HasValue ? item.fechaVuelo.Value.ToString("yyyyMMdd") : "");
                                DSOperaciones.SetValue("U_MSSIC_FECONT", DSOperaciones.Size - 1, item.fechaconta.ToString("yyyyMMdd"));
                                DSOperaciones.SetValue("U_MSSIC_FEDEV", DSOperaciones.Size - 1, item.fechadev.ToString("yyyyMMdd"));

                                if (item.moneda == SimboloMonedaSOL)
                                {
                                    DSOperaciones.SetValue("U_MSSIC_MONTON", DSOperaciones.Size - 1, item.monto_sol.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_BASEIN", DSOperaciones.Size - 1, item.base_imp_sol.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, item.saldo_sol.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_MOIGVN", DSOperaciones.Size - 1, item.igv_sol.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, item.igv_saldo_sol.ToString());
                                }
                                else
                                {
                                    DSOperaciones.SetValue("U_MSSIC_MONTON", DSOperaciones.Size - 1, item.monto_usd.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_BASEIN", DSOperaciones.Size - 1, item.base_imp_usd.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, item.saldo_usd.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_MOIGVN", DSOperaciones.Size - 1, item.igv_usd.ToString());
                                    DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, item.igv_saldo_usd.ToString());
                                }

                                DSOperaciones.SetValue("U_MSSIC_PROCE", DSOperaciones.Size - 1, item.procesado);
                                DSOperaciones.SetValue("U_MSSIC_ESTAD", DSOperaciones.Size - 1, item.estado);
                                //DSOperaciones.SetValue("U_MSSIC_NASIE", DSOperaciones.Size - 1, item.asiento);
                                //DSOperaciones.SetValue("U_MSSIC_NASIER", DSOperaciones.Size - 1, item.asientorev);
                                DSOperaciones.SetValue("U_MSSIC_COMEN", DSOperaciones.Size - 1, item.comentario);
                                DSOperaciones.SetValue("U_MSSIC_USUDO", DSOperaciones.Size - 1, item.usuario_doc);
                                DSOperaciones.SetValue("U_MSSIC_COMDOC", DSOperaciones.Size - 1, item.comentariodoc);

                                //DETALLE
                                if (UDCheckDetalle.Value == "Y")
                                {
                                    foreach (OperacionDE detalle in lstoperacionedetalle.Where(o => o.docentrydoc == item.docentrydoc))
                                    {
                                        DSOperaciones.InsertRecord(DSOperaciones.Size);
                                        DSOperaciones.SetValue("U_MSSIC_CODART", DSOperaciones.Size - 1, detalle.itemcode);
                                        DSOperaciones.SetValue("U_MSSIC_DESART", DSOperaciones.Size - 1, detalle.itemdescripcion);
                                        DSOperaciones.SetValue("U_MSSIC_TIPMOV", DSOperaciones.Size - 1, detalle.tipomovimiento);
                                        DSOperaciones.SetValue("U_MSSIC_CTACON", DSOperaciones.Size - 1, detalle.AcctCode);
                                        DSOperaciones.SetValue("U_MSSIC_DIMEN1", DSOperaciones.Size - 1, detalle.OcrCode);
                                        DSOperaciones.SetValue("U_MSSIC_DIMEN2", DSOperaciones.Size - 1, detalle.OcrCode2);
                                        DSOperaciones.SetValue("U_MSSIC_DIMEN3", DSOperaciones.Size - 1, detalle.OcrCode3);
                                        DSOperaciones.SetValue("U_MSSIC_DIMEN4", DSOperaciones.Size - 1, detalle.OcrCode4);
                                        DSOperaciones.SetValue("U_MSSIC_DIMEN5", DSOperaciones.Size - 1, detalle.OcrCode5);
                                        DSOperaciones.SetValue("U_MSSIC_DESDIM", DSOperaciones.Size - 1, detalle.OcrDescripcion);
                                        DSOperaciones.SetValue("U_MSSIC_DESDIM2", DSOperaciones.Size - 1, detalle.OcrDescripcion2);
                                        DSOperaciones.SetValue("U_MSSIC_DESDIM3", DSOperaciones.Size - 1, detalle.OcrDescripcion3);
                                        DSOperaciones.SetValue("U_MSSIC_DESDIM4", DSOperaciones.Size - 1, detalle.OcrDescripcion4);
                                        DSOperaciones.SetValue("U_MSSIC_DESDIM5", DSOperaciones.Size - 1, detalle.OcrDescripcion5);

                                        if (item.moneda == SimboloMonedaSOL)
                                        {
                                            DSOperaciones.SetValue("U_MSSIC_MONTON", DSOperaciones.Size - 1, detalle.monto_sol.ToString());
                                            DSOperaciones.SetValue("U_MSSIC_BASEIN", DSOperaciones.Size - 1, detalle.base_imp_sol.ToString());
                                            DSOperaciones.SetValue("U_MSSIC_MOIGVN", DSOperaciones.Size - 1, detalle.igv_sol.ToString());

                                            DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, detalle.saldo_sol.ToString());
                                            DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, detalle.igv_saldo_sol.ToString());
                                        }
                                        else
                                        {
                                            DSOperaciones.SetValue("U_MSSIC_MONTON", DSOperaciones.Size - 1, detalle.monto_usd.ToString());
                                            DSOperaciones.SetValue("U_MSSIC_BASEIN", DSOperaciones.Size - 1, detalle.base_imp_usd.ToString());
                                            DSOperaciones.SetValue("U_MSSIC_MOIGVN", DSOperaciones.Size - 1, detalle.igv_usd.ToString());

                                            DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, detalle.saldo_usd.ToString());
                                            DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, detalle.igv_saldo_usd.ToString());
                                        }
                                    }
                                }

                                //comentarios
                                if (item.comentario != "" && item.estado == ListValues.EST_SINP)
                                {
                                    DSComentarios.InsertRecord(DSComentarios.Size);
                                    DSComentarios.SetValue("U_MSSIC_NUMOP", DSComentarios.Size - 1, item.docentrydoc);

                                    if (item.tipodoc == "IEM")
                                    {
                                        DSOperaciones.SetValue("U_MSSIC_TDOCU", DSOperaciones.Size - 1, "OrdenVenta");
                                    }
                                    else
                                    {
                                        DSOperaciones.SetValue("U_MSSIC_TDOCU", DSOperaciones.Size - 1, item.tipodoc);
                                    }

                                    //DSComentarios.SetValue("U_MSSIC_TDOCU", DSComentarios.Size - 1, item.tipodoc);
                                    DSComentarios.SetValue("U_MSSIC_CCLPR", DSComentarios.Size - 1, item.clieprov);
                                    DSComentarios.SetValue("U_MSSIC_FEDOC", DSComentarios.Size - 1, item.fechadoc.ToString("yyyyMMdd"));

                                    if (DSOperaciones.GetValue("U_MSSIC_MONED", DSOperaciones.Size - 1).Trim().ToString() == SimboloMonedaSOL)
                                    {
                                        DSComentarios.SetValue("U_MSSIC_MONTO", DSComentarios.Size - 1, item.monto_sol.ToString());
                                        DSComentarios.SetValue("U_MSSIC_BASEI", DSComentarios.Size - 1, item.base_imp_sol.ToString());
                                        DSComentarios.SetValue("U_MSSIC_IGV", DSComentarios.Size - 1, item.igv_sol.ToString());
                                        DSComentarios.SetValue("U_MSSIC_SALDO", DSComentarios.Size - 1, item.saldo_sol.ToString());
                                    }
                                    else
                                    {
                                        DSComentarios.SetValue("U_MSSIC_MONTO", DSComentarios.Size - 1, item.monto_usd.ToString());
                                        DSComentarios.SetValue("U_MSSIC_BASEI", DSComentarios.Size - 1, item.base_imp_usd.ToString());
                                        DSComentarios.SetValue("U_MSSIC_IGV", DSComentarios.Size - 1, item.igv_usd.ToString());
                                        DSComentarios.SetValue("U_MSSIC_SALDO", DSComentarios.Size - 1, item.saldo_usd.ToString());
                                    }

                                    DSComentarios.SetValue("U_MSSIC_COMEN", DSComentarios.Size - 1, item.comentario);
                                }

                                Progress += 1;
                                oProgressBarDatos.Value = Progress;
                            }

                            oProgressBarDatos.Stop();
                            System.Runtime.InteropServices.Marshal.ReleaseComObject(oProgressBarDatos);
                            oProgressBarDatos = null;
                        }
                    }

                    BarraEstado.mostrarMensajeExito(string.Format("Se cargaron {0} Operaciones", lstoperaciones.Count().ToString()));
                }
                else
                {
                    BarraEstado.mostrarMensaje("No se encontraron Operaciones");
                }
                MtxOperaciones.LoadFromDataSource();
                MtxComentarios.LoadFromDataSource();
                MtxAsientos.LoadFromDataSource();
                MtxOperaciones.AutoResizeColumns();
                MtxComentarios.AutoResizeColumns();
                UDSelec.Value = "N";
                //ocultarcolumnaxMoneda();

                //lstoperaciones = new List<OperacionDE>();
                lstAsientos = new List<AsientoContableDE>();

                SumarTotalesTabla(true, "O");
                HabilitarCeldas();
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
            finally
            {
                oForm.Freeze(false);
                if (oProgressBarDatos != null)
                {
                    oProgressBarDatos.Stop();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oProgressBarDatos);
                    oProgressBarDatos = null;
                }

                if (oProgressBarFact != null)
                {
                    oProgressBarFact.Stop();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oProgressBarFact);
                    oProgressBarFact = null;
                }

            }
        }
        //private void BuscarOrdenes0()
        //{
        //    CambiarEstadoPasos("0", false);
        //    CargarFechaTipoCambio();

        //    oForm.Items.Item("pnl1").Click(SAPbouiCOM.BoCellClickType.ct_Regular);

        //    if (CboPeriodo.Value.ToString() == "" || CboMoneda.Value.ToString() == "")
        //    {
        //        BarraEstado.mostrarError("Debe seleccionar el Periodo y la Moneda");
        //        return;
        //    }

        //    SAPbobsCOM.Recordset mRS = null;
        //    mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

        //    DSOperaciones.Clear();
        //    DSComentarios.Clear();
        //    DSAsientos.Clear();

        //    lstoperaciones = new List<OperacionDE>();
        //    lstoperacionesel = new List<OperacionDE>();
        //    lstoperacionedetalle = new List<OperacionDE>();
        //    List<OperacionDE> lstOperacionFiltrado = new List<OperacionDE>();

        //    SumarTotalesTabla(false, "O");
        //    //Operaciones
        //    mRS.DoQuery("CALL MSS_IC_LST_OPERACIONES (" + CboPeriodo.Value + ",'" + CboMoneda.Value + "','I')");
        //    if (mRS.RecordCount > 0)
        //    {
        //        BarraEstado.mostrarMensaje("Iniciando proceso de obtener Operaciones, por favor espere...");
        //        while (!mRS.EoF)
        //        {                    
        //            OperacionDE OperDet = new OperacionDE();
        //            OperDet.code = mRS.Fields.Item("Code").Value.ToString();
        //            OperDet.periodo = mRS.Fields.Item("U_MSSIC_PERIO").Value.ToString();
        //            OperDet.registro = mRS.Fields.Item("U_MSSIC_ESREG").Value.ToString();
        //            OperDet.docentrydoc = mRS.Fields.Item("U_MSSIC_NUMOP").Value.ToString();
        //            OperDet.numdoc = mRS.Fields.Item("U_MSSIC_NUMDO").Value.ToString();
        //            OperDet.tipodoc = mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString();
        //            OperDet.clieprov = mRS.Fields.Item("U_MSSIC_CCLPR").Value.ToString();
        //            OperDet.razonsocial = mRS.Fields.Item("CardName").Value.ToString();
        //            OperDet.itemdescripcion = mRS.Fields.Item("ItemName").Value.ToString();
        //            OperDet.moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();
        //            OperDet.fechadoc = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDOC").Value.ToString("yyyyMMdd"), "0000");
        //            OperDet.fechaconta = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECONT").Value.ToString("yyyyMMdd"), "0000");
        //            OperDet.fechadev = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDEV").Value.ToString("yyyyMMdd"), "0000");
        //            OperDet.monto_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTON").Value.ToString());
        //            OperDet.base_imp_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_BASEIN").Value.ToString());
        //            OperDet.saldo_sol = Math.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDON").Value.ToString()), CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
        //            OperDet.igv_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVN").Value.ToString());
        //            OperDet.igv_saldo_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SAIGVN").Value.ToString());

        //            if (OperDet.moneda == SimboloMonedaSOL)
        //            {
        //                OperDet.monto_usd = 0;
        //                OperDet.base_imp_usd = 0;
        //                OperDet.saldo_usd = 0;
        //                OperDet.igv_usd = 0;
        //                OperDet.igv_saldo_usd = 0;
        //            }
        //            else
        //            {
        //                OperDet.monto_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTOE").Value.ToString());
        //                OperDet.base_imp_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_BASEIE").Value.ToString());
        //                OperDet.saldo_usd = Math.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDOE").Value.ToString()), CantidadDecimalesGeneral, MidpointRounding.AwayFromZero);
        //                OperDet.igv_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVE").Value.ToString());
        //                OperDet.igv_saldo_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SAIGVE").Value.ToString());
        //            }

        //            OperDet.AcctCode = mRS.Fields.Item("AcctCode").Value.ToString();
        //            OperDet.OcrCode = mRS.Fields.Item("OcrCode").Value.ToString();
        //            OperDet.OcrCode2 = mRS.Fields.Item("OcrCode2").Value.ToString();
        //            OperDet.OcrCode3 = mRS.Fields.Item("OcrCode3").Value.ToString();
        //            OperDet.OcrCode4 = mRS.Fields.Item("OcrCode4").Value.ToString();
        //            OperDet.OcrCode5 = mRS.Fields.Item("OcrCode5").Value.ToString();
        //            OperDet.OcrDescripcion = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode").Value.ToString());
        //            OperDet.OcrDescripcion2 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode2").Value.ToString());
        //            OperDet.OcrDescripcion3 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode3").Value.ToString());
        //            OperDet.OcrDescripcion4 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode4").Value.ToString());
        //            OperDet.OcrDescripcion5 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, mRS.Fields.Item("OcrCode5").Value.ToString());
        //            OperDet.Project = mRS.Fields.Item("Project").Value.ToString();
        //            OperDet.procesado = mRS.Fields.Item("U_MSSIC_PROCE").Value.ToString();
        //            OperDet.estado = mRS.Fields.Item("U_MSSIC_ESTAD").Value.ToString();
        //            OperDet.asiento = mRS.Fields.Item("U_MSSIC_NASIE").Value.ToString();
        //            //OperDet.asientorev = mRS.Fields.Item("U_MSSIC_NASIER").Value.ToString();
        //            OperDet.comentario = mRS.Fields.Item("U_MSSIC_COMEN").Value.ToString();
        //            OperDet.usuario_doc = mRS.Fields.Item("U_MSSIC_USUDO").Value.ToString();
        //            OperDet.inventariable = mRS.Fields.Item("InvntItem").Value.ToString();
        //            OperDet.itemcode = mRS.Fields.Item("ItemCode").Value.ToString();
        //            OperDet.tipomovimiento = mRS.Fields.Item("U_MSS_TIP").Value.ToString();
        //            OperDet.comentariodoc = mRS.Fields.Item("Comments").Value.ToString();
        //            OperDet.doc_reference1 = mRS.Fields.Item("U_SYP_REFERENCE1").Value.ToString();
        //            OperDet.doc_reference2 = mRS.Fields.Item("U_SYP_REFERENCE2").Value.ToString();
        //            OperDet.doc_reference3 = mRS.Fields.Item("U_SYP_REFERENCE3").Value.ToString();
        //            OperDet.linenum = mRS.Fields.Item("LineNum").Value.ToString();
        //            lstoperacionedetalle.Add(OperDet);

        //            mRS.MoveNext();
        //        }

        //        if (UDUsuario.Value.Trim() == "" && UDSocio.Value.Trim() != "")
        //        {
        //            lstOperacionFiltrado = lstoperacionedetalle.Where(o => o.clieprov.Contains(UDSocio.Value.Trim())).ToList();
        //        }
        //        else if (UDUsuario.Value.Trim() != "" && UDSocio.Value.Trim() == "")
        //        {
        //            lstOperacionFiltrado = lstoperacionedetalle.Where(o => o.usuario_doc.Contains(UDUsuario.Value.Trim())).ToList();
        //        }
        //        else if (UDUsuario.Value.Trim() != "" && UDSocio.Value.Trim() != "")
        //        {
        //            lstOperacionFiltrado = lstoperacionedetalle.Where(o => o.usuario_doc.Contains(UDUsuario.Value.Trim()) && o.clieprov.Contains(UDSocio.Value.Trim())).ToList();
        //        }
        //        else
        //        {
        //            lstOperacionFiltrado = lstoperacionedetalle;
        //        }

        //        if (lstOperacionFiltrado.Count > 0)
        //        {
        //            lstoperaciones = lstOperacionFiltrado
        //            .GroupBy(l => l.docentrydoc)
        //            .Select(cl => new OperacionDE
        //            {
        //                code = cl.First().code,
        //                periodo = cl.First().periodo,
        //                registro = cl.First().registro,
        //                iddoc = cl.First().docentrydoc,
        //                numdoc = cl.First().numdoc,
        //                tipodoc = cl.First().tipodoc,
        //                clieprov = cl.First().clieprov,
        //                razonsocial = cl.First().razonsocial,
        //                moneda = cl.First().moneda,
        //                fechadoc = cl.First().fechadoc,
        //                monto_sol = cl.First().monto_sol,
        //                base_imp_sol = cl.First().base_imp_sol,
        //                saldo_sol = cl.Sum(c => c.saldo_sol),
        //                igv_sol = cl.First().igv_sol,
        //                igv_saldo_sol = cl.Sum(c => c.igv_saldo_sol),
        //                monto_usd = cl.First().monto_usd,
        //                base_imp_usd = cl.First().base_imp_usd,
        //                saldo_usd = cl.Sum(c => c.saldo_usd),
        //                igv_usd = cl.First().igv_usd,
        //                igv_saldo_usd = cl.Sum(c => c.igv_saldo_usd),
        //                procesado = cl.First().procesado,
        //                estado = cl.First().estado,
        //                asiento = cl.First().asiento,
        //                //asientorev = cl.First().asientorev,
        //                comentario = cl.First().comentario,
        //                usuario_doc = cl.First().usuario_doc,
        //                comentariodoc = cl.First().comentariodoc
        //            }).ToList();

        //            if (lstoperaciones.Count > 0)
        //            {
        //                foreach (OperacionDE item in lstoperaciones)
        //                {
        //                    DSOperaciones.InsertRecord(DSOperaciones.Size);
        //                    DSOperaciones.SetValue("Code", DSOperaciones.Size - 1, item.code);
        //                    //DSOperaciones.SetValue("U_MSSIC_PERIO", DSOperaciones.Size - 1, item.periodo);
        //                    //DSOperaciones.SetValue("U_MSSIC_ESREG", DSOperaciones.Size - 1, item.registro);
        //                    DSOperaciones.SetValue("U_MSSIC_NUMOP", DSOperaciones.Size - 1, item.docentrydoc);
        //                    DSOperaciones.SetValue("U_MSSIC_NUMDO", DSOperaciones.Size - 1, item.numdoc);
        //                    DSOperaciones.SetValue("U_MSSIC_TDOCU", DSOperaciones.Size - 1, item.tipodoc);
        //                    DSOperaciones.SetValue("U_MSSIC_CCLPR", DSOperaciones.Size - 1, item.clieprov);
        //                    DSOperaciones.SetValue("U_MSSIC_NCLPR", DSOperaciones.Size - 1, item.razonsocial);
        //                    //DSOperaciones.SetValue("U_MSSIC_MONED", DSOperaciones.Size - 1, item.moneda);
        //                    DSOperaciones.SetValue("U_MSSIC_FEDOC", DSOperaciones.Size - 1, item.fechadoc.ToString("yyyyMMdd"));
        //                    DSOperaciones.SetValue("U_MSSIC_FECONT", DSOperaciones.Size - 1, item.fechaconta.ToString("yyyyMMdd"));
        //                    DSOperaciones.SetValue("U_MSSIC_FEDEV", DSOperaciones.Size - 1, item.fechadev.ToString("yyyyMMdd"));

        //                    if (item.moneda == SimboloMonedaSOL)
        //                    {
        //                        DSOperaciones.SetValue("U_MSSIC_MONTON", DSOperaciones.Size - 1, item.monto_sol.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_BASEIN", DSOperaciones.Size - 1, item.base_imp_sol.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, item.saldo_sol.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_MOIGVN", DSOperaciones.Size - 1, item.igv_sol.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, item.igv_saldo_sol.ToString());
        //                    }
        //                    else
        //                    {
        //                        DSOperaciones.SetValue("U_MSSIC_MONTON", DSOperaciones.Size - 1, item.monto_usd.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_BASEIN", DSOperaciones.Size - 1, item.base_imp_usd.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, item.saldo_usd.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_MOIGVN", DSOperaciones.Size - 1, item.igv_usd.ToString());
        //                        DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, item.igv_saldo_usd.ToString());
        //                    }

        //                    DSOperaciones.SetValue("U_MSSIC_PROCE", DSOperaciones.Size - 1, item.procesado);
        //                    DSOperaciones.SetValue("U_MSSIC_ESTAD", DSOperaciones.Size - 1, item.estado);
        //                    //DSOperaciones.SetValue("U_MSSIC_NASIE", DSOperaciones.Size - 1, item.asiento);
        //                    //DSOperaciones.SetValue("U_MSSIC_NASIER", DSOperaciones.Size - 1, item.asientorev);
        //                    DSOperaciones.SetValue("U_MSSIC_COMEN", DSOperaciones.Size - 1, item.comentario);
        //                    DSOperaciones.SetValue("U_MSSIC_USUDO", DSOperaciones.Size - 1, item.usuario_doc);
        //                    DSOperaciones.SetValue("U_MSSIC_COMDOC", DSOperaciones.Size - 1, item.comentariodoc);

        //                    //DETALLE
        //                    foreach (OperacionDE detalle in lstoperacionedetalle.Where(o => o.docentrydoc == item.docentrydoc))
        //                    {
        //                        DSOperaciones.InsertRecord(DSOperaciones.Size);
        //                        DSOperaciones.SetValue("U_MSSIC_CODART", DSOperaciones.Size - 1, detalle.itemcode);
        //                        DSOperaciones.SetValue("U_MSSIC_DESART", DSOperaciones.Size - 1, detalle.itemdescripcion);
        //                        DSOperaciones.SetValue("U_MSSIC_TIPMOV", DSOperaciones.Size - 1, detalle.tipomovimiento);
        //                        DSOperaciones.SetValue("U_MSSIC_CTACON", DSOperaciones.Size - 1, detalle.AcctCode);
        //                        DSOperaciones.SetValue("U_MSSIC_DIMEN1", DSOperaciones.Size - 1, detalle.OcrCode);
        //                        DSOperaciones.SetValue("U_MSSIC_DIMEN2", DSOperaciones.Size - 1, detalle.OcrCode2);
        //                        DSOperaciones.SetValue("U_MSSIC_DIMEN3", DSOperaciones.Size - 1, detalle.OcrCode3);
        //                        DSOperaciones.SetValue("U_MSSIC_DIMEN4", DSOperaciones.Size - 1, detalle.OcrCode4);
        //                        DSOperaciones.SetValue("U_MSSIC_DIMEN5", DSOperaciones.Size - 1, detalle.OcrCode5);
        //                        DSOperaciones.SetValue("U_MSSIC_DESDIM", DSOperaciones.Size - 1, detalle.OcrDescripcion);
        //                        DSOperaciones.SetValue("U_MSSIC_DESDIM2", DSOperaciones.Size - 1, detalle.OcrDescripcion2);
        //                        DSOperaciones.SetValue("U_MSSIC_DESDIM3", DSOperaciones.Size - 1, detalle.OcrDescripcion3);
        //                        DSOperaciones.SetValue("U_MSSIC_DESDIM4", DSOperaciones.Size - 1, detalle.OcrDescripcion4);
        //                        DSOperaciones.SetValue("U_MSSIC_DESDIM5", DSOperaciones.Size - 1, detalle.OcrDescripcion5);

        //                        if (item.moneda == SimboloMonedaSOL)
        //                        {
        //                            DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, detalle.saldo_sol.ToString());
        //                            DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, detalle.igv_saldo_sol.ToString());
        //                        }
        //                        else
        //                        {
        //                            DSOperaciones.SetValue("U_MSSIC_SALDON", DSOperaciones.Size - 1, detalle.saldo_usd.ToString());
        //                            DSOperaciones.SetValue("U_MSSIC_SAIGVN", DSOperaciones.Size - 1, detalle.igv_saldo_usd.ToString());
        //                        }
        //                    }

        //                    //comentarios
        //                    if (item.comentario != "" && item.estado == ListValues.EST_SINP)
        //                    {
        //                        DSComentarios.InsertRecord(DSComentarios.Size);
        //                        DSComentarios.SetValue("U_MSSIC_NUMOP", DSComentarios.Size - 1, item.docentrydoc);
        //                        DSComentarios.SetValue("U_MSSIC_TDOCU", DSComentarios.Size - 1, item.tipodoc);
        //                        DSComentarios.SetValue("U_MSSIC_CCLPR", DSComentarios.Size - 1, item.clieprov);
        //                        DSComentarios.SetValue("U_MSSIC_FEDOC", DSComentarios.Size - 1, item.fechadoc.ToString("yyyyMMdd"));
        //                        if (DSOperaciones.GetValue("U_MSSIC_MONED", DSOperaciones.Size - 1).Trim().ToString() == SimboloMonedaSOL)
        //                        {
        //                            DSComentarios.SetValue("U_MSSIC_MONTO", DSComentarios.Size - 1, item.monto_sol.ToString());
        //                            DSComentarios.SetValue("U_MSSIC_BASEI", DSComentarios.Size - 1, item.base_imp_sol.ToString());
        //                            DSComentarios.SetValue("U_MSSIC_IGV", DSComentarios.Size - 1, item.igv_sol.ToString());
        //                            DSComentarios.SetValue("U_MSSIC_SALDO", DSComentarios.Size - 1, item.saldo_sol.ToString());
        //                        }
        //                        else
        //                        {
        //                            DSComentarios.SetValue("U_MSSIC_MONTO", DSComentarios.Size - 1, item.monto_usd.ToString());
        //                            DSComentarios.SetValue("U_MSSIC_BASEI", DSComentarios.Size - 1, item.base_imp_usd.ToString());
        //                            DSComentarios.SetValue("U_MSSIC_IGV", DSComentarios.Size - 1, item.igv_usd.ToString());
        //                            DSComentarios.SetValue("U_MSSIC_SALDO", DSComentarios.Size - 1, item.saldo_usd.ToString());
        //                        }
        //                        DSComentarios.SetValue("U_MSSIC_COMEN", DSComentarios.Size - 1, item.comentario);
        //                    }
        //                }
        //            }
        //        }
        //        BarraEstado.mostrarMensajeExito("Se cargaron las Operaciones");
        //    }
        //    else
        //    {
        //        BarraEstado.mostrarMensaje("No se encontraron Operaciones");
        //    }
        //    MtxOperaciones.LoadFromDataSource();
        //    MtxComentarios.LoadFromDataSource();
        //    MtxAsientos.LoadFromDataSource();
        //    MtxOperaciones.AutoResizeColumns();
        //    MtxComentarios.AutoResizeColumns();
        //    UDSelec.Value = "N";
        //    //ocultarcolumnaxMoneda();

        //    //lstoperaciones = new List<OperacionDE>();
        //    lstAsientos = new List<AsientoContableDE>();

        //    SumarTotalesTabla(true, "O");
        //    HabilitarCeldas();
        //}

        private void SeleccionarTodos()
        {
            string sel = UDSelec.Value.ToString();

            if (DSOperaciones.Size > 0)
            {
                for (int i = 0; i < DSOperaciones.Size; i++)
                {
                    if (DSOperaciones.GetValue("U_MSSIC_NUMOP", i).ToString() != "")
                    {
                        DSOperaciones.SetValue("U_MSSIC_PROCE", i, sel);
                    }
                }
                //MtxOperaciones.LoadFromDataSource();
                SumarTotalesTabla(true, "O");
            }
            else
            {
                BarraEstado.mostrarMensaje("No hay operaciones por seleccionar");
            }
        }

        private bool ValidaCtaExteriorRelacionado(string socionegocio)
        {
            bool res = false;
            string GroupCode = "";
            SAPbobsCOM.Recordset oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            oRS.DoQuery("SELECT \"GroupCode\" FROM \"OCRD\" O WHERE O.\"CardCode\" = '" + socionegocio + "' ");
            if (oRS.RecordCount > 0)
            {
                GroupCode = oRS.Fields.Item("GroupCode").Value.ToString().Trim();
            }

            if (GroupCode == ListValues.P_EXTERREL || GroupCode == ListValues.C_EXTERREL)
            {
                res = true;
            }

            return res;
        }

        private void OcultarColumnas()
        {
            try
            {
                //SAPbouiCOM.Column oColIGV1 = MtxOperaciones.Columns.Item("Col_6"); //IGV
                //oColIGV1.Visible = false;
                SAPbouiCOM.Column oColMoneda = MtxOperaciones.Columns.Item("Col_11"); //moneda
                oColMoneda.Visible = false;
                SAPbouiCOM.Column oColAsiento = MtxOperaciones.Columns.Item("Col_12"); //asiento
                oColAsiento.Visible = false;
                SAPbouiCOM.Column oColIGV = MtxOperaciones.Columns.Item("Col_6"); //igv sol
                oColIGV.Visible = true;
                SAPbouiCOM.Column oColIGV2 = MtxOperaciones.Columns.Item("Col_10"); //igv dolar
                oColIGV2.Visible = false;
                SAPbouiCOM.Column oColIGV3 = MtxOperaciones.Columns.Item("Col_17"); //igv saldo sol
                oColIGV3.Visible = false;
                SAPbouiCOM.Column oColIGV4 = MtxOperaciones.Columns.Item("Col_19"); //igv saldo dolar
                oColIGV4.Visible = false;
                SAPbouiCOM.Column oColRegistro = MtxOperaciones.Columns.Item("Col_13"); //Registro
                oColRegistro.Visible = false;
                SAPbouiCOM.Column oColPeriodo = MtxOperaciones.Columns.Item("Col_14"); //Periodo
                oColPeriodo.Visible = false;
                SAPbouiCOM.Column oColAR = MtxOperaciones.Columns.Item("Col_18"); //asiento reversion
                oColAR.Visible = false;
                SAPbouiCOM.Column oColNumDoc = MtxOperaciones.Columns.Item("Col_15"); // num documento
                oColNumDoc.Visible = false;

                //
                SAPbouiCOM.Column oColMS = MtxOperaciones.Columns.Item("Col_3"); //monto sol
                oColMS.Visible = true;
                SAPbouiCOM.Column oColMD = MtxOperaciones.Columns.Item("Col_8"); //monto dolar
                oColMD.Visible = false;
                SAPbouiCOM.Column oColSS = MtxOperaciones.Columns.Item("Col_4"); //saldo sol
                oColSS.Visible = true;
                SAPbouiCOM.Column oColSD = MtxOperaciones.Columns.Item("Col_9"); //saldo dolar
                oColSD.Visible = false;
                SAPbouiCOM.Column oColBIS = MtxOperaciones.Columns.Item("Col_20"); //base sol
                oColBIS.Visible = true;
                SAPbouiCOM.Column oColBIE = MtxOperaciones.Columns.Item("Col_21"); //base dolar
                oColBIE.Visible = false;

                SAPbouiCOM.Column oColTC = MtxOperaciones.Columns.Item("Col_23"); //base dolar
                oColTC.Visible = false;
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
        }

        private void ocultarcolumnaxMoneda()
        {
            if (CboMoneda.Value.ToString() == SimboloMonedaSOL)
            {
                SAPbouiCOM.Column oColMS = MtxOperaciones.Columns.Item("Col_3"); //monto sol
                oColMS.Visible = true;
                SAPbouiCOM.Column oColMD = MtxOperaciones.Columns.Item("Col_8"); //monto dolar
                oColMD.Visible = false;
                SAPbouiCOM.Column oColSS = MtxOperaciones.Columns.Item("Col_4"); //saldo sol
                oColSS.Visible = true;
                SAPbouiCOM.Column oColSD = MtxOperaciones.Columns.Item("Col_9"); //saldo dolar
                oColSD.Visible = false;
                SAPbouiCOM.Column oColBIS = MtxOperaciones.Columns.Item("Col_20"); //base imponible sol
                oColBIS.Visible = true;
                SAPbouiCOM.Column oColBID = MtxOperaciones.Columns.Item("Col_21"); //base imponible dolar
                oColBID.Visible = false;
            }
            else
            {
                SAPbouiCOM.Column oColMS = MtxOperaciones.Columns.Item("Col_3"); //monto sol
                oColMS.Visible = false;
                SAPbouiCOM.Column oColMD = MtxOperaciones.Columns.Item("Col_8"); //monto dolar
                oColMD.Visible = true;
                SAPbouiCOM.Column oColSS = MtxOperaciones.Columns.Item("Col_4"); //saldo sol
                oColSS.Visible = false;
                SAPbouiCOM.Column oColSD = MtxOperaciones.Columns.Item("Col_9"); //saldo dolar
                oColSD.Visible = true;
                SAPbouiCOM.Column oColBIS = MtxOperaciones.Columns.Item("Col_20"); //base imponible sol
                oColBIS.Visible = false;
                SAPbouiCOM.Column oColBID = MtxOperaciones.Columns.Item("Col_21"); //base imponible dolar
                oColBID.Visible = true;
            }
        }

        private void CambiarEstadoPasos(string paso, bool estado)
        {
            if (paso == "1")
            {
                Paso1 = estado;
            }
            else if (paso == "2")
            {
                Paso2 = estado;
            }
            else if (paso == "3")
            {
                Paso3 = estado;
            }
            else if (paso == "0")
            {
                Paso1 = estado;
                Paso2 = estado;
                Paso3 = estado;
            }
        }

        private void SumarTotalesTabla(bool flagsumar, string codtabla)
        {
            try
            {
                if (flagsumar)
                {
                    if (codtabla == "O") //Operaciones
                    {
                        //MtxOperaciones.Columns.Item("Col_4").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Manual;
                        //MtxOperaciones.Columns.Item("Col_4").ColumnSetting.SumValue = "100";
                        MtxOperaciones.Columns.Item("Col_20").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Manual; //base sol
                        //MtxOperaciones.Columns.Item("Col_21").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //base usd
                        MtxOperaciones.Columns.Item("Col_6").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Manual; //igv sol
                        //MtxOperaciones.Columns.Item("Col_10").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //igv usd
                        MtxOperaciones.Columns.Item("Col_3").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Manual; //total sol
                        //MtxOperaciones.Columns.Item("Col_8").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //total usd
                        MtxOperaciones.Columns.Item("Col_4").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Manual; //saldo sol
                        //MtxOperaciones.Columns.Item("Col_9").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //saldo usd
                        MtxOperaciones.Columns.Item("Col_17").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Manual; //saldo igv sol

                        if (CboMoneda.Value.ToString() == SimboloMonedaSOL)
                        {
                            MtxOperaciones.Columns.Item("Col_4").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.saldo_sol).ToString(); //saldo sol
                            MtxOperaciones.Columns.Item("Col_20").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.base_imp_sol).ToString();//base sol
                            MtxOperaciones.Columns.Item("Col_6").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.igv_sol).ToString(); //igv sol
                            MtxOperaciones.Columns.Item("Col_3").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.monto_sol).ToString(); //total sol
                            MtxOperaciones.Columns.Item("Col_17").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.igv_saldo_sol).ToString(); //saldo igv sol
                        }
                        else
                        {
                            MtxOperaciones.Columns.Item("Col_4").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.saldo_usd).ToString(); //saldo usd
                            MtxOperaciones.Columns.Item("Col_20").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.base_imp_usd).ToString();//base usd
                            MtxOperaciones.Columns.Item("Col_6").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.igv_usd).ToString(); //igv usd
                            MtxOperaciones.Columns.Item("Col_3").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.monto_usd).ToString(); //total usd
                            MtxOperaciones.Columns.Item("Col_17").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.igv_saldo_usd).ToString(); //saldo igv usd
                        }


                        //if (CboMoneda.Value.ToString() == SimboloMonedaSOL)
                        //{
                        //    MtxOperaciones.Columns.Item("Col_17").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.igv_saldo_sol).ToString(); //saldo igv sol
                        //}
                        //else
                        //{
                        //    MtxOperaciones.Columns.Item("Col_17").ColumnSetting.SumValue = lstoperaciones.Sum(o => o.igv_saldo_usd).ToString(); //saldo igv sol
                        //}

                        MtxOperaciones.LoadFromDataSourceEx();
                    }
                    else if (codtabla == "C") //COmentario
                    {
                        MtxComentarios.Columns.Item("Col_4").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //base
                        MtxComentarios.Columns.Item("Col_5").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //igv
                        MtxComentarios.Columns.Item("Col_6").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //total
                        MtxComentarios.Columns.Item("Col_7").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto; //saldo
                        MtxComentarios.LoadFromDataSourceEx();
                    }
                    else if (codtabla == "A")//Asientos
                    {
                        MtxAsientos.Columns.Item("Col_3").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto;
                        MtxAsientos.Columns.Item("Col_4").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto;
                        MtxAsientos.Columns.Item("Col_5").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto;
                        MtxAsientos.Columns.Item("Col_6").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_Auto;
                        MtxAsientos.LoadFromDataSourceEx();
                    }
                }
                else
                {
                    if (codtabla == "O") //Operaciones
                    {
                        MtxOperaciones.Columns.Item("Col_20").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //base sol
                        //MtxOperaciones.Columns.Item("Col_21").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //base usd
                        MtxOperaciones.Columns.Item("Col_6").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //igv sol
                        //MtxOperaciones.Columns.Item("Col_10").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //igv usd
                        MtxOperaciones.Columns.Item("Col_3").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //total sol
                        //MtxOperaciones.Columns.Item("Col_8").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //total usd
                        MtxOperaciones.Columns.Item("Col_4").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //saldo sol
                        //MtxOperaciones.Columns.Item("Col_9").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //saldo usd
                        MtxOperaciones.Columns.Item("Col_17").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //saldo igv sol
                        MtxOperaciones.LoadFromDataSourceEx();
                    }
                    else if (codtabla == "C") //COmentario
                    {
                        MtxComentarios.Columns.Item("Col_4").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //base
                        MtxComentarios.Columns.Item("Col_5").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //igv
                        MtxComentarios.Columns.Item("Col_6").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //total
                        MtxComentarios.Columns.Item("Col_7").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None; //saldo
                        MtxComentarios.LoadFromDataSourceEx();
                    }
                    else if (codtabla == "A")//Asientos
                    {
                        MtxAsientos.Columns.Item("Col_3").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None;
                        MtxAsientos.Columns.Item("Col_4").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None;
                        MtxAsientos.Columns.Item("Col_5").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None;
                        MtxAsientos.Columns.Item("Col_6").ColumnSetting.SumType = SAPbouiCOM.BoColumnSumType.bst_None;
                        MtxAsientos.LoadFromDataSourceEx();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
        }

        private void HabilitarCeldas()
        {
            try
            {
                MtxOperaciones.FlushToDataSource();

                for (int i = 0; i < MtxOperaciones.RowCount; i++)
                {
                    if (DSOperaciones.GetValue("U_MSSIC_NUMOP", i).ToString() == "")
                    {
                        MtxOperaciones.CommonSetting.SetCellEditable(i + 1, 28, false);
                    }
                    else
                    {
                        MtxOperaciones.CommonSetting.SetCellEditable(i + 1, 28, true);
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
        }

        private string CuentaContableArticulo(OperacionDE item)
        {
            string cuenta = "";
            try
            {
                if (item.inventariable == "Y")
                {
                    SAPbobsCOM.Recordset oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    oRS.DoQuery("SELECT T1.\"AlocCstAct\" FROM OITM T0 INNER JOIN OGAR T1 ON T0.\"ItmsGrpCod\"=T1.\"ItmsGrpCod\" WHERE T0.\"InvntItem\"='Y' AND T0.\"ItemCode\"='" + item.itemcode + "' LIMIT 1");
                    if (oRS.RecordCount > 0)
                    {
                        cuenta = oRS.Fields.Item("AlocCstAct").Value.ToString().Trim();
                    }
                }
                else
                {
                    cuenta = item.AcctCode;
                }

            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
            return cuenta;
        }
        #endregion
    }
}
