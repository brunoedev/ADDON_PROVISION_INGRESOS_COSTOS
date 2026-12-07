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
    public class FrmRepError : IForm
    {
        SAPbouiCOM.Form oForm;
        SAPbouiCOM.ComboBox CboEstado;
        SAPbouiCOM.ComboBox CboPeriodo;
        SAPbouiCOM.ComboBox CboMoneda;
        SAPbouiCOM.ComboBox CboProvision;
        SAPbouiCOM.DBDataSource DSPReporte;
        SAPbouiCOM.Matrix MtxReporte;
        SAPbouiCOM.UserDataSource UDPeriodo;
        SAPbouiCOM.UserDataSource UDEstado;
        SAPbouiCOM.UserDataSource UDMoneda;
        SAPbouiCOM.UserDataSource UDProvision;
        private int CantidadDecimalesGeneral = 0;

        public const string frmRErrorID = "RERROR";
        List<CentroCostoDE> lstCentroCosto = new List<CentroCostoDE>();
        List<PeriodoDE> lstPeriodo = new List<PeriodoDE>();

        public FrmRepError(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmRepError, frmRErrorID);
            if (oForm != null)
            {
                oForm.Visible = true;
                dictionary.Add(oForm.UniqueID, this);
                BarraEstado.mostrarMensajeExito("formulario creado con exito");
                instanciarObjetosUI();
                iniciarValoresPorDefecto();
                //BuscarRegistros();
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
                            if (itemEvent.ItemUID.Equals("MtxRepoB"))
                            {
                                if (itemEvent.ColUID.Equals("Col_0"))
                                {
                                    SAPbouiCOM.Matrix matrix = MtxReporte;
                                    SAPbouiCOM.Columns columns = matrix.Columns;
                                    SAPbouiCOM.Column column = columns.Item(3);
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
                                    SAPbouiCOM.Column column = columns.Item(17);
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
            CboProvision = oForm.Items.Item("cboPro").Specific;
            MtxReporte = oForm.Items.Item("MtxRepoB").Specific;
           
            DSPReporte = oForm.DataSources.DBDataSources.Item("@MSSIC_PREPOR");

            UDPeriodo = oForm.DataSources.UserDataSources.Item("UD_PER");
            UDEstado = oForm.DataSources.UserDataSources.Item("UD_EST");
            UDMoneda = oForm.DataSources.UserDataSources.Item("UD_MON");
            UDProvision = oForm.DataSources.UserDataSources.Item("UD_PRO");

        }

        private void CargarCombo()
        {
            //Estado
            CboEstado.ValidValues.Add(ListValues.EST_TODO, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_TODO).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_SINP, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_SINP).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_PROC, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_PROC).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_FACT, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_FACT).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_REVE, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_REVE).Select(o => o.Value).FirstOrDefault());
            CboEstado.ValidValues.Add(ListValues.EST_CANC, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_CANC).Select(o => o.Value).FirstOrDefault());
            //CboEstado.ValidValues.Add(ListValues.EST_FPARCIAL, ListValues.LstEstadosOC.Where(x => x.Key == ListValues.EST_FPARCIAL).Select(o => o.Value).FirstOrDefault());            

            //Periodo
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"AbsEntry\",\"Code\",\"F_RefDate\",\"T_RefDate\"  FROM \"OFPR\"  ORDER BY 1"); //WHERE \"PeriodStat\" = 'N'

            CboPeriodo.ValidValues.Add("T", "Todos");
            if (mRS.RecordCount > 0)
            {
                while (!mRS.EoF)
                {
                    PeriodoDE per = new PeriodoDE();
                    CboPeriodo.ValidValues.Add(mRS.Fields.Item("AbsEntry").Value.ToString().Trim(), mRS.Fields.Item("Code").Value.ToString().Trim());
                    per.id = mRS.Fields.Item("AbsEntry").Value.ToString().Trim();
                    per.periodo = mRS.Fields.Item("Code").Value.ToString().Trim();
                    lstPeriodo.Add(per);
                    mRS.MoveNext();
                }
            }

            //cbo Moneda
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"CurrCode\",\"CurrName\" FROM OCRN");

            CboMoneda.ValidValues.Add("T", "Todos");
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

            CboProvision.ValidValues.Add(ListValues.EST_TODO, "Todos");
            CboProvision.ValidValues.Add(ListValues.PI, ListValues.LstProvision.Where(x => x.Key == ListValues.PI).Select(o => o.Value).FirstOrDefault());
            CboProvision.ValidValues.Add(ListValues.PC, ListValues.LstProvision.Where(x => x.Key == ListValues.PC).Select(o => o.Value).FirstOrDefault());

            //Valores por defecto
            UDPeriodo.Value = ListValues.EST_TODO;
            UDEstado.Value = ListValues.EST_TODO;
            UDMoneda.Value = ListValues.EST_TODO;           
            UDProvision.Value = ListValues.EST_TODO;
            Comunes.LiberarObjetoGenerico(mRS);
        }

        private void BuscarRegistros()
        {
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                if (CboPeriodo.Value.ToString() != "" && CboEstado.Value.ToString() != "" && CboMoneda.Value.ToString() != "")
                {
                    
                    mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                    DSPReporte.Clear();
                    decimal saldo_oper = 0;

                    BarraEstado.mostrarMensaje("Cargando registros, por favor espere...");
                    //DETALLE
                    //List<ReporteOperacionDE> ListReporteOperacionDetalle = new List<ReporteOperacionDE>();
                    //ListReporteOperacionDetalle = Consultas.ListaReporteOperacionDetalle("C", CboPeriodo.Value, CboMoneda.Value, CboEstado.Value, CantidadDecimalesGeneral);

                    //List<ReporteOperacionDE> ListReporteOperacion = new List<ReporteOperacionDE>();
                    //ListReporteOperacion = Consultas.ListaReporteOperacion("C", CboPeriodo.Value, CboMoneda.Value, CboEstado.Value, CantidadDecimalesGeneral);

                    ReporteOperacionPICDE reporte = new ReporteOperacionPICDE();
                    reporte = Consultas.ListaReporteOperacionConsilidado("E", "T", CboProvision.Value, CboPeriodo.Value, CboMoneda.Value, CboEstado.Value, CantidadDecimalesGeneral);


                    List<FacturaNotaCreditoDE> lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
                    lstFacturaNotaCredito = Consultas.ListaFacturaNotaCreditoDetalleAsociado(reporte.lstRepOperacionCab, "C");

                    foreach (ReporteOperacionDE cab in reporte.lstRepOperacionCab)
                    {
                        DSPReporte.InsertRecord(DSPReporte.Size);
                        DSPReporte.SetValue("Code", DSPReporte.Size - 1, cab.code);
                        DSPReporte.SetValue("U_MSSIC_PROIC", DSPReporte.Size - 1, cab.provision);
                        DSPReporte.SetValue("U_MSSIC_PERIO", DSPReporte.Size - 1, lstPeriodo.Where(x => x.id == cab.periodo).Select(x => x.periodo).FirstOrDefault());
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
                            DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, cab.monto_sol.ToString());
                            //DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, cab.saldo_sol.ToString());
                            saldo_oper = cab.monto_sol - lstFacturaNotaCredito.Where(o => o.Code == cab.code).Sum(x => x.LineTotal + x.LineVat);
                        }
                        else
                        {
                            DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, cab.monto_usd.ToString());
                            //DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, cab.saldo_usd.ToString());
                            saldo_oper = cab.monto_usd - lstFacturaNotaCredito.Where(o => o.Code == cab.code).Sum(x => x.LineTotal + x.LineVat);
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
                        DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, cab.asientorev);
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
                        //DSPReporte.SetValue("U_MSSIC_REF1", DSPReporte.Size - 1, cab.nombresocio);                        

                        //if (cab.codfactura != "")
                        //{
                        //    DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, cab.codfactura);
                        //    DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, cab.foliofactura);
                        //    DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, cab.fechafactura.ToString("yyyyMMdd"));
                        //    DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, cab.usuariofactura);
                        //}

                        DSPReporte.SetValue("U_MSSIC_COMEN", DSPReporte.Size - 1, cab.comentario);
                        //if (cab.estado != ListValues.EST_REVE)
                        //{
                            DSPReporte.SetValue("U_MSSIC_ERROR", DSPReporte.Size - 1, cab.mensajeerror);
                        //}

                        //LISTAR FACTURAS
                        int linea = 0;
                        List<string> lstFacturas = new List<string>();
                        if (cab.estado == ListValues.EST_REVE || cab.estado == ListValues.EST_FACT || cab.estado == ListValues.EST_CANC)
                        {
                            if (lstFacturaNotaCredito.Where(o => o.Code == cab.code).ToList().Count == 0)
                            {
                                if (cab.estado == ListValues.EST_REVE)
                                {
                                    if (cab.vencido)
                                    {
                                        DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Vencimiento");
                                    }
                                    else
                                    {
                                        if (cab.asientocancelado)
                                        {
                                            DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Asiento de Provision Cancelado");
                                        }
                                        else if (cab.cancelado)
                                        {
                                            DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Cancelación: " + cab.fechacancelacion.ToString());
                                        }
                                        else if (cab.codfactura != "")
                                        {
                                            DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Documento:" + cab.foliofactura);
                                            DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, cab.codfactura);
                                            DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, cab.foliofactura);
                                            DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, cab.fechafactura.ToString("yyyyMMdd"));
                                            DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, cab.usuariofactura);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if(cab.vencido || cab.cancelado || cab.asientocancelado)
                                {
                                    if(cab.vencido)
                                    {
                                        DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Vencimiento");
                                    }
                                    if(cab.cancelado)
                                    {
                                        DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Cancelación" + cab.fechacancelacion.ToString());
                                    }
                                    if (cab.cancelado)
                                    {
                                        DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Asiento de Provision Cancelado");
                                    }

                                    DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, cab.asientorev);
                                    DSPReporte.SetValue("U_MSSIC_NRECOM", DSPReporte.Size - 1, cab.reconciliacion);
                                    linea++;
                                }
                                else
                                {
                                    String joinfactura = string.Join(",", lstFacturaNotaCredito.Where(o => o.Code == cab.code && o.Estado != ListValues.E_CANCELADO).Select(o => o.Folio).Distinct());
                                    DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Revertido por Documento(s):" + joinfactura);
                                }

                                if (lstFacturaNotaCredito.Where(o => o.Code == cab.code && o.DocEntry == cab.codfactura).ToList().Count() > 0)
                                {
                                    FacturaNotaCreditoDE item = lstFacturaNotaCredito.Where(o => o.Code == cab.code && o.DocEntry == cab.codfactura).FirstOrDefault();

                                    DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, item.DocEntry);
                                    DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, item.Folio);
                                    DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, item.DocDate.ToString("yyyyMMdd"));
                                    DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, item.Usuario);

                                    DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, item.Asiento);
                                    DSPReporte.SetValue("U_MSSIC_NRECOM", DSPReporte.Size - 1, item.Reconciliacion);
                                }

                                lstFacturas = lstFacturaNotaCredito.Where(o => o.Code == cab.code && o.DocEntry != cab.codfactura).Select(x => x.DocEntry).Distinct().ToList();
                                foreach (string fact in lstFacturas)
                                {
                                    FacturaNotaCreditoDE item = lstFacturaNotaCredito.Where(o => o.Code == cab.code && o.DocEntry == fact).FirstOrDefault();

                                    DSPReporte.InsertRecord(DSPReporte.Size);
                                    DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, item.Asiento);
                                    DSPReporte.SetValue("U_MSSIC_NRECOM", DSPReporte.Size - 1, item.Reconciliacion);
                                    DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, item.DocEntry);
                                    DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, item.Folio);
                                    DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, item.DocDate.ToString("yyyyMMdd"));
                                    DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, item.Usuario);

                                    DSPReporte.SetValue("U_MSSIC_TDOCU", DSPReporte.Size - 1, cab.tipodoc);
                                    DSPReporte.SetValue("U_MSSIC_ESTAD", DSPReporte.Size - 1, "");

                                    if(item.Estado == ListValues.E_CANCELADO)
                                    {
                                        DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Factura parcial (cancelado): " + item.Folio + " - " + item.Memo);
                                    }
                                    else
                                    {
                                        DSPReporte.SetValue("U_MSSIC_COMEN2", DSPReporte.Size - 1, "Factura parcial: " + item.Folio);
                                    }
                                    
                                }
                            }                                                                                    
                        }

                        //LISTAR DETALLE
                        foreach (ReporteOperacionDE det in reporte.lstRepOperacionDet.Where(o => o.code == cab.code && o.docentry == cab.docentry && o.tipodoc == cab.tipodoc))
                        {                            
                            DSPReporte.InsertRecord(DSPReporte.Size);
                            //DSPReporte.SetValue("Code", DSPReporte.Size - 1, det.code);
                            //DSPReporte.SetValue("U_MSSIC_NUMOP", DSPReporte.Size - 1, det.docentry);
                            //DSPReporte.SetValue("U_MSSIC_TDOCU", DSPReporte.Size - 1, det.tipodoc);
                            //DSPReporte.SetValue("U_MSSIC_CCLPR", DSPReporte.Size - 1, det.codsocio);
                            //DSPReporte.SetValue("U_MSSIC_DCLPR", DSPReporte.Size - 1, det.nombresocio);
                            DSPReporte.SetValue("U_MSSIC_MONED", DSPReporte.Size - 1, det.moneda);
                            DSPReporte.SetValue("U_MSSIC_FEDOC", DSPReporte.Size - 1, det.fechadocumento.ToString("yyyyMMdd"));
                            DSPReporte.SetValue("U_MSSIC_FECONT", DSPReporte.Size - 1, det.fechacontabilizacion.ToString("yyyyMMdd"));
                            DSPReporte.SetValue("U_MSSIC_FEDEV", DSPReporte.Size - 1, det.fechavencimiento.ToString("yyyyMMdd"));
                            if (det.moneda == MaestraMoneda.SOL())
                            {
                                DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, det.monto_sol.ToString());

                                if (cab.estado == ListValues.EST_REVE || cab.estado == ListValues.EST_CANC)
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, "0");
                                }
                                else
                                {
                                    saldo_oper = det.monto_sol - lstFacturaNotaCredito.Where(o => o.Code == cab.code && o.BaseLine == det.linenum).Sum(x => x.LineTotal + x.LineVat);
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, saldo_oper.ToString());
                                }
                            }
                            else
                            {
                                DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, det.monto_usd.ToString());

                                if (cab.estado == ListValues.EST_REVE || cab.estado == ListValues.EST_CANC)
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, "0");
                                }
                                else
                                {
                                    saldo_oper = det.monto_usd - lstFacturaNotaCredito.Where(o => o.Code == cab.code && o.BaseLine == det.linenum).Sum(x => x.LineTotal + x.LineVat);
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, saldo_oper.ToString());
                                }
                            }
                            //DSPReporte.SetValue("U_MSSIC_NASIE", DSPReporte.Size - 1, det.asiento);
                            //DSPReporte.SetValue("U_MSSIC_NASIER", DSPReporte.Size - 1, det.asientorev);
                            DSPReporte.SetValue("U_MSSIC_CTAMAY", DSPReporte.Size - 1, det.cuentamayor);
                            DSPReporte.SetValue("U_MSSIC_ESTAD", DSPReporte.Size - 1, "");
                            //DSPReporte.SetValue("U_MSSIC_USUARIO", DSPReporte.Size - 1, det.usuario);
                            //DSPReporte.SetValue("U_MSSIC_DOCNUM", DSPReporte.Size - 1, det.docnum);
                            //DSPReporte.SetValue("U_MSSIC_DSCRIP", DSPReporte.Size - 1, det.descripcionarticulo);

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
                            //DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, det.foliofactura);
                            //DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, det.fechafactura.ToString("yyyyMMdd"));
                            //DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, det.usuariofactura);
                        }

                        
                    }

                    if (reporte.lstRepOperacionCab.Count == 0)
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
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
        }

        
        #endregion
    }
}
