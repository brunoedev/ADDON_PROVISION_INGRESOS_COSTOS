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
    public class FrmRepCosto : IForm
    {
        SAPbouiCOM.Form oForm;
        SAPbouiCOM.ComboBox CboEstado;
        SAPbouiCOM.ComboBox CboPeriodo;
        SAPbouiCOM.ComboBox CboMoneda;
        SAPbouiCOM.DBDataSource DSPReporte;
        SAPbouiCOM.Matrix MtxReporte;
        private int CantidadDecimalesGeneral = 0;

        public const string frmRCostoID = "RCOSTO";
        List<CentroCostoDE> lstCentroCosto = new List<CentroCostoDE>();

        public FrmRepCosto(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmRepCosto, frmRCostoID);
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
                            break;
                        case SAPbouiCOM.BoEventTypes.et_MATRIX_LINK_PRESSED:
                            if (itemEvent.ItemUID.Equals("MtxRepoA"))
                            {
                                if (itemEvent.ColUID.Equals("Col_0"))
                                {
                                    SAPbouiCOM.Matrix matrix = MtxReporte;
                                    SAPbouiCOM.Columns columns = matrix.Columns;
                                    SAPbouiCOM.Column column = columns.Item(1);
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
                                            linkedObjectType = "15";
                                            break;
                                        default:
                                            return response;
                                            //break;
                                    }

                                    linkedButton.LinkedObjectType = linkedObjectType;
                                }

                                if (itemEvent.ColUID.Equals("Col_30"))
                                {
                                    SAPbouiCOM.Matrix matrix = MtxReporte;
                                    SAPbouiCOM.Columns columns = matrix.Columns;
                                    SAPbouiCOM.Column column = columns.Item(15);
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
        #endregion

        #region metodos
        public void iniciarValoresPorDefecto()
        {
            CargarCombo();
            CantidadDecimalesGeneral = Consultas.DecimalesImportes();
        }

        public void instanciarObjetosUI()
        {
            CboEstado = oForm.Items.Item("cboEst").Specific;
            CboPeriodo = oForm.Items.Item("cboPer").Specific;
            CboMoneda = oForm.Items.Item("cboMon").Specific;
            MtxReporte = oForm.Items.Item("MtxRepoA").Specific;

            DSPReporte = oForm.DataSources.DBDataSources.Item("@MSSIC_PREPOR");
            MtxReporte.Columns.Item("Col_11").Visible = false;
            MtxReporte.Columns.Item("Col_29").Visible = false;
            MtxReporte.Columns.Item("Col_18").Visible = false;
        }

        private void CargarCombo()
        {
            //Estado
            CboEstado.ValidValues.Add(ListValues.EST_SINP, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_SINP).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_PROC, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_PROC).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_FACT, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_FACT).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_REVE, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_REVE).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_CANC, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_CANC).Select(o => o.Value).FirstOrDefault());
            //CboEstado.ValidValues.Add(ListValues.EST_FPARCIAL, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_FPARCIAL).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add("T", "Todos");

            //Periodo
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"AbsEntry\",\"Code\",\"F_RefDate\",\"T_RefDate\"  FROM \"OFPR\"  ORDER BY 1"); //WHERE \"PeriodStat\" = 'N'

            if (mRS.RecordCount > 0)
            {
                while (!mRS.EoF)
                {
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

            Comunes.LiberarObjetoGenerico(mRS);
        }

        private void BuscarRegistros()
        {
            SAPbobsCOM.Recordset mRS = null;
            SAPbouiCOM.ProgressBar oProgressBarDatos = null;
            oForm.Freeze(true);

            try
            {
                if (CboPeriodo.Value.ToString() != "" && CboEstado.Value.ToString() != "" && CboMoneda.Value.ToString() != "")
                {

                    mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                    DSPReporte.Clear();
                    decimal saldo_oper = 0;

                    BarraEstado.mostrarMensaje("Cargando registros, por favor espere...");
                    //DETALLE
                    List<ReporteOperacionDE> ListReporteOperacionDetalle = new List<ReporteOperacionDE>();
                    ListReporteOperacionDetalle = Consultas.ListaReporteOperacionDetalle("C", CboPeriodo.Value, CboMoneda.Value, CboEstado.Value, CantidadDecimalesGeneral);

                    List<ReporteOperacionDE> ListReporteOperacion = new List<ReporteOperacionDE>();
                    ListReporteOperacion = Consultas.ListaReporteOperacion("C", CboPeriodo.Value, CboMoneda.Value, CboEstado.Value, CantidadDecimalesGeneral);

                    List<FacturaNotaCreditoDE> lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
                    lstFacturaNotaCredito = Consultas.ListaFacturaNotaCreditoDetalleAsociado(ListReporteOperacion, "C");

                    int ProgressDatos = 0;
                    oProgressBarDatos = Aplicacion.SBO_Application.StatusBar.CreateProgressBar("Cargando registros...", ListReporteOperacion.Count(), true);
                    oProgressBarDatos.Text = "Cargando registros...";
                     
                    // Agrupamos las cabeceras para consolidar registros con el mismo documento (ID SAP)
                    var gruposCabecera = ListReporteOperacion
                        .GroupBy(c => new { c.code, c.docentry, c.tipodoc })
                        .ToList();

                    foreach (var grupoCab in gruposCabecera)
                    {
                        // Tomamos una cabecera representativa y calculamos totales del grupo
                        var cab = grupoCab.First();
                        decimal totalMontoSol = grupoCab.Sum(x => x.monto_sol);
                        decimal totalMontoUsd = grupoCab.Sum(x => x.monto_usd);

                        // INSERTAR CABECERA CONSOLIDADA
                        DSPReporte.InsertRecord(DSPReporte.Size);
                        DSPReporte.SetValue("Code", DSPReporte.Size - 1, cab.code);
                        DSPReporte.SetValue("U_MSSIC_NUMOP", DSPReporte.Size - 1, cab.docentry);
                        DSPReporte.SetValue("U_MSSIC_TDOCU", DSPReporte.Size - 1, cab.tipodoc);
                        DSPReporte.SetValue("U_MSSIC_CCLPR", DSPReporte.Size - 1, cab.codsocio);
                        DSPReporte.SetValue("U_MSSIC_DCLPR", DSPReporte.Size - 1, cab.nombresocio);
                        DSPReporte.SetValue("U_MSSIC_MONED", DSPReporte.Size - 1, cab.moneda);
                        DSPReporte.SetValue("U_MSSIC_FEDOC", DSPReporte.Size - 1, cab.fechadocumento.ToString("yyyyMMdd"));
                        DSPReporte.SetValue("U_MSSIC_FECONT", DSPReporte.Size - 1, cab.fechacontabilizacion.ToString("yyyyMMdd"));
                        DSPReporte.SetValue("U_MSSIC_FEDEV", DSPReporte.Size - 1, cab.fechavencimiento.ToString("yyyyMMdd"));
                         
                        if (cab.moneda == MaestraMoneda.SOL())
                        {
                            DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, totalMontoSol.ToString());

                            saldo_oper = totalMontoSol - lstFacturaNotaCredito.Where(o => o.Code == cab.code).Sum(x => x.LineTotal + x.LineVat);
                            if (saldo_oper < 0) saldo_oper = 0;
                        }
                        else
                        {
                            DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, totalMontoUsd.ToString());

                            saldo_oper = totalMontoUsd - lstFacturaNotaCredito.Where(o => o.Code == cab.code).Sum(x => x.LineTotal + x.LineVat);
                            if (saldo_oper < 0) saldo_oper = 0;
                        }

                        if (cab.estado == ListValues.EST_REVE || cab.estado == ListValues.EST_CANC)
                        {
                            DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, "0");
                        }
                        else
                        {
                            DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, saldo_oper.ToString());
                        }

                        DSPReporte.SetValue("U_MSSIC_NASIE", DSPReporte.Size - 1, cab.asiento);
                        //DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, cab.asientorev);
                        DSPReporte.SetValue("U_MSSIC_NRECOM", DSPReporte.Size - 1, cab.reconciliacion);
                        DSPReporte.SetValue("U_MSSIC_CTAMAY", DSPReporte.Size - 1, cab.cuentamayor);
                        DSPReporte.SetValue("U_MSSIC_ESTAD", DSPReporte.Size - 1, cab.estado);
                        DSPReporte.SetValue("U_MSSIC_USUARIO", DSPReporte.Size - 1, cab.usuario);
                        DSPReporte.SetValue("U_MSSIC_DOCNUM", DSPReporte.Size - 1, cab.docnum);
                        DSPReporte.SetValue("U_MSSIC_DSCRIP", DSPReporte.Size - 1, cab.descripcionarticulo);

                        DSPReporte.SetValue("U_MSSIC_OCRCD", DSPReporte.Size - 1, cab.centrocosto1);
                        DSPReporte.SetValue("U_MSSIC_OCRCD2", DSPReporte.Size - 1, cab.centrocosto2);
                        DSPReporte.SetValue("U_MSSIC_OCRCD3", DSPReporte.Size - 1, cab.centrocosto3);
                        DSPReporte.SetValue("U_MSSIC_OCRCD4", DSPReporte.Size - 1, cab.centrocosto4);
                        DSPReporte.SetValue("U_MSSIC_OCRCD5", DSPReporte.Size - 1, cab.centrocosto5);
                        DSPReporte.SetValue("U_MSSIC_PROJC", DSPReporte.Size - 1, cab.proyecto);

                        DSPReporte.SetValue("U_MSSIC_COMEN", DSPReporte.Size - 1, cab.comentario);
                        if (cab.estado != ListValues.EST_REVE)
                        {
                            DSPReporte.SetValue("U_MSSIC_ERROR", DSPReporte.Size - 1, cab.mensajeerror);
                        }

                        // === LISTAR FACTURAS ASOCIADAS A ESTA CABECERA (CONSOLIDADO) ===
                        int linea = 0;
                        List<string> lstFacturas = new List<string>();

                        var facturasCab = lstFacturaNotaCredito.Where(o => o.Code == cab.code).ToList();

                        if (facturasCab.Count == 0)
                        {
                            if (cab.estado == ListValues.E_PENDIENTE)
                            {
                                if (cab.asientocancelado)
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Asiento de Provision Cancelado");
                                }
                                else if (cab.cancelado)
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por documento Cancelado o Cerrado: " + cab.fechacancelacion.ToString());
                                }
                                else if (cab.codfactura != "")
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Factura creada: " + cab.foliofactura);
                                    DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, cab.codfactura);
                                    DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, cab.foliofactura);
                                    DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, cab.fechafactura.ToString("yyyyMMdd"));
                                    DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, cab.usuariofactura);
                                }
                            }
                        }
                        else
                        {
                            if (cab.vencido || cab.cancelado || cab.asientocancelado)
                            {
                                if (cab.vencido)
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Vencimiento");
                                }
                                if (cab.cancelado)
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por documento Cancelado o Cerrado" + cab.fechacancelacion.ToString());
                                }
                                if (cab.asientocancelado)
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Asiento de Provision Cancelado");
                                }

                                // DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, cab.asientorev);
                                DSPReporte.SetValue("U_MSSIC_NRECOM", DSPReporte.Size - 1, cab.reconciliacion);
                                linea++;
                            }
                            else
                            {
                                String joinfactura = string.Join(",", facturasCab.Where(o => o.Estado != ListValues.E_CANCELADO).Select(o => o.Folio).Distinct());
                                DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Factura creada: " + joinfactura);
                            }

                            // Si existe la factura principal igual a codfactura
                            if (facturasCab.Where(o => o.DocEntry == cab.codfactura).ToList().Count() > 0)
                            {
                                FacturaNotaCreditoDE item = facturasCab.Where(o => o.DocEntry == cab.codfactura).FirstOrDefault();

                                DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, item.DocEntry);
                                DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, item.Folio);
                                DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, item.DocDate.ToString("yyyyMMdd"));
                                DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, item.Usuario);

                                // DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, item.Asiento);
                                DSPReporte.SetValue("U_MSSIC_NRECOM", DSPReporte.Size - 1, item.Reconciliacion);
                            }

                            // listamos facturas distintas (excepto la codfactura principal)
                            lstFacturas = facturasCab.Where(o => o.DocEntry != cab.codfactura).Select(x => x.DocEntry).Distinct().ToList();

                            // === AQUÍ REPETIMOS LA LÓGICA ORIGINAL: por cada factura asociada generar fila ===
                            foreach (string fact in lstFacturas)
                            {
                                FacturaNotaCreditoDE item = facturasCab.Where(o => o.DocEntry == fact).FirstOrDefault();

                                if (item == null) continue;

                                DSPReporte.InsertRecord(DSPReporte.Size);
                                // DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, item.Asiento);
                                DSPReporte.SetValue("U_MSSIC_NRECOM", DSPReporte.Size - 1, item.Reconciliacion);
                                DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, item.DocEntry);
                                DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, item.Folio);
                                DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, item.DocDate.ToString("yyyyMMdd"));
                                DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, item.Usuario);
                                DSPReporte.SetValue("U_MSSIC_NRATC", DSPReporte.Size - 1, item.U_MSS_IC_NRATC);

                                DSPReporte.SetValue("U_MSSIC_TDOCU", DSPReporte.Size - 1, cab.tipodoc);
                                DSPReporte.SetValue("U_MSSIC_ESTAD", DSPReporte.Size - 1, "");

                                if (item.Estado == ListValues.E_CANCELADO)
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Factura (cancelado): " + item.Folio + " - " + item.Memo);
                                }
                                else
                                {
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Factura: " + item.Folio);
                                }
                            }
                        }

                        // === LISTAR DETALLE (AGRUPADO POR CODARTICULO) ===
                        var gruposDetalle = ListReporteOperacionDetalle
                            .Where(o => o.code == cab.code && o.docentry == cab.docentry && o.tipodoc == cab.tipodoc)
                            .GroupBy(o => new { o.code, o.codarticulo })
                            .ToList();

                        foreach (var grupo in gruposDetalle)
                        {
                            var code = grupo.Key.code;
                            var codart = grupo.Key.codarticulo;

                            decimal montoSol = grupo.Sum(x => x.monto_sol);
                            decimal montoUsd = grupo.Sum(x => x.monto_usd);

                            var det = grupo.First();

                            DSPReporte.InsertRecord(DSPReporte.Size);

                            DSPReporte.SetValue("U_MSSIC_MONED", DSPReporte.Size - 1, det.moneda);
                            DSPReporte.SetValue("U_MSSIC_FEDOC", DSPReporte.Size - 1, det.fechadocumento.ToString("yyyyMMdd"));
                            DSPReporte.SetValue("U_MSSIC_FECONT", DSPReporte.Size - 1, det.fechacontabilizacion.ToString("yyyyMMdd"));
                            DSPReporte.SetValue("U_MSSIC_FEDEV", DSPReporte.Size - 1, det.fechavencimiento.ToString("yyyyMMdd"));

                            if (det.moneda == MaestraMoneda.SOL())
                            {
                                DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, montoSol.ToString());

                                if (cab.estado == ListValues.EST_REVE || cab.estado == ListValues.EST_CANC)
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, "0");
                                }
                                else
                                {
                                    saldo_oper = montoSol -
                                      lstFacturaNotaCredito
                                          .Where(o => o.Code == cab.code && grupo.Any(g => g.linenum == o.BaseLine))
                                          .Sum(x => x.LineTotal + x.LineVat);

                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, saldo_oper.ToString());
                                }
                            }
                            else
                            {
                                DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, montoUsd.ToString());

                                if (cab.estado == ListValues.EST_REVE || cab.estado == ListValues.EST_CANC)
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, "0");
                                }
                                else
                                {
                                    saldo_oper = montoUsd -
                                      lstFacturaNotaCredito
                                          .Where(o => o.Code == cab.code && grupo.Any(g => g.linenum == o.BaseLine))
                                          .Sum(x => x.LineTotal + x.LineVat);

                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, saldo_oper.ToString());
                                }
                            }

                            DSPReporte.SetValue("U_MSSIC_CTAMAY", DSPReporte.Size - 1, det.cuentamayor);
                            DSPReporte.SetValue("U_MSSIC_ESTAD", DSPReporte.Size - 1, "");

                            DSPReporte.SetValue("U_MSSIC_OCRCD", DSPReporte.Size - 1, det.centrocosto1);
                            DSPReporte.SetValue("U_MSSIC_OCRCD2", DSPReporte.Size - 1, det.centrocosto2);
                            DSPReporte.SetValue("U_MSSIC_OCRCD3", DSPReporte.Size - 1, det.centrocosto3);
                            DSPReporte.SetValue("U_MSSIC_OCRCD4", DSPReporte.Size - 1, det.centrocosto4);
                            DSPReporte.SetValue("U_MSSIC_OCRCD5", DSPReporte.Size - 1, det.centrocosto5);

                            DSPReporte.SetValue("U_MSSIC_DESDIM", DSPReporte.Size - 1, Comunes.SetCentroCostoDescripcion(lstCentroCosto, det.centrocosto1));
                            DSPReporte.SetValue("U_MSSIC_DESDIM2", DSPReporte.Size - 1, Comunes.SetCentroCostoDescripcion(lstCentroCosto, det.centrocosto2));
                            DSPReporte.SetValue("U_MSSIC_DESDIM3", DSPReporte.Size - 1, Comunes.SetCentroCostoDescripcion(lstCentroCosto, det.centrocosto3));
                            DSPReporte.SetValue("U_MSSIC_DESDIM4", DSPReporte.Size - 1, Comunes.SetCentroCostoDescripcion(lstCentroCosto, det.centrocosto4));
                            DSPReporte.SetValue("U_MSSIC_DESDIM5", DSPReporte.Size - 1, Comunes.SetCentroCostoDescripcion(lstCentroCosto, det.centrocosto5));

                            DSPReporte.SetValue("U_MSSIC_PROJC", DSPReporte.Size - 1, det.proyecto);
                            DSPReporte.SetValue("U_MSSIC_REF1", DSPReporte.Size - 1, det.nombresocio);
                            DSPReporte.SetValue("U_MSSIC_REF2", DSPReporte.Size - 1, det.docnum);
                            DSPReporte.SetValue("U_MSSIC_REF3", DSPReporte.Size - 1, det.descripcionarticulo);
                        }

                        ProgressDatos += 1;
                        oProgressBarDatos.Value = ProgressDatos;
                    }

                    oProgressBarDatos.Stop();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oProgressBarDatos);
                    oProgressBarDatos = null;

                    if (ListReporteOperacion.Count == 0)
                    {
                        BarraEstado.mostrarMensaje("No se encontraron registros");
                    }
                    else
                    {
                        BarraEstado.mostrarMensajeExito("Se cargaron los registros");
                    }

                    MtxReporte.LoadFromDataSource();
                    MtxReporte.AutoResizeColumns();
                }
                else
                {
                    BarraEstado.mostrarError("Seleccionar el Periodo, Estado y Moneda");
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                oForm.Freeze(false);

                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }

                if (oProgressBarDatos != null)
                {
                    oProgressBarDatos.Stop();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(oProgressBarDatos);
                    oProgressBarDatos = null;
                }
            }
        }


        #endregion
    }
}
