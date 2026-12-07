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
    public class FrmRepVencidos : IForm
    {
        SAPbouiCOM.Form oForm;
        SAPbouiCOM.ComboBox CboProvision;
        SAPbouiCOM.ComboBox CboPeriodo;
        SAPbouiCOM.ComboBox CboMoneda;
        SAPbouiCOM.EditText txtUsuario;
        SAPbouiCOM.EditText txtSocio;
        SAPbouiCOM.UserDataSource UDUsuario;
        SAPbouiCOM.UserDataSource UDSocio;
        SAPbouiCOM.UserDataSource UDProvision;
        SAPbouiCOM.UserDataSource UDMoneda;
        SAPbouiCOM.UserDataSource UDPeriodo;
        SAPbouiCOM.DBDataSource DSPReporte;
        SAPbouiCOM.Matrix MtxReporte;
        private int CantidadDecimalesGeneral = 0;

        public const string frmRVencidoID = "RVENCIDO";
        List<CentroCostoDE> lstCentroCosto = new List<CentroCostoDE>();

        public FrmRepVencidos(Dictionary<string, IForm> dictionary)
        {
            oForm = Comunes.createForm(Properties.Resources.frmRepVencido, frmRVencidoID);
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
                            if (itemEvent.ItemUID.Equals("MtxRepoZ"))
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
                                    SAPbouiCOM.Column column = columns.Item(14);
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
                        default:
                            return response;
                            //break;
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
                                        UDUsuario.Value = oDataTable.GetValue("U_NAME", 0).Trim();
                                        break;
                                    case "txtSocio":
                                        UDSocio.Value = oDataTable.GetValue("CardCode", 0).Trim();
                                        break;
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
            txtUsuario = oForm.Items.Item("txtUsu").Specific;
            txtSocio = oForm.Items.Item("txtSocio").Specific;
            CboProvision = oForm.Items.Item("cboProv").Specific;
            CboPeriodo = oForm.Items.Item("cboPer").Specific;
            CboMoneda = oForm.Items.Item("cboMon").Specific;
            MtxReporte = oForm.Items.Item("MtxRepoZ").Specific;
            UDUsuario = oForm.DataSources.UserDataSources.Item("UD_USU");
            UDSocio = oForm.DataSources.UserDataSources.Item("UD_SNE");

            UDPeriodo = oForm.DataSources.UserDataSources.Item("UD_PER");
            UDProvision = oForm.DataSources.UserDataSources.Item("UD_PRO");
            UDMoneda = oForm.DataSources.UserDataSources.Item("UD_MON");

            DSPReporte = oForm.DataSources.DBDataSources.Item("@MSSIC_PREPOR");
        }

        private void CargarCombo()
        {
            //Estado
            CboProvision.ValidValues.Add(ListValues.EST_TODO, "Todos");
            CboProvision.ValidValues.Add(ListValues.PI, ListValues.LstProvision.Where(x => x.Key == ListValues.PI).Select(o => o.Value).FirstOrDefault());
            CboProvision.ValidValues.Add(ListValues.PC, ListValues.LstProvision.Where(x => x.Key == ListValues.PC).Select(o => o.Value).FirstOrDefault());            

            //Periodo
            SAPbobsCOM.Recordset mRS = null;
            mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            mRS.DoQuery("SELECT \"AbsEntry\",\"Code\",\"F_RefDate\",\"T_RefDate\"  FROM \"OFPR\"  ORDER BY 1");
            CboPeriodo.ValidValues.Add(ListValues.EST_TODO, "Todos");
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
            CboMoneda.ValidValues.Add(ListValues.EST_TODO, "Todos");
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

            UDPeriodo.Value = ListValues.EST_TODO;            
            UDMoneda.Value = ListValues.EST_TODO;            
            UDProvision.Value = ListValues.EST_TODO;

            Comunes.LiberarObjetoGenerico(mRS);
        }

        private void BuscarRegistros()
        {
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                if (CboPeriodo.Value.ToString() != "" && CboMoneda.Value.ToString() != "" && CboProvision.Value.ToString() != "")
                {
                   
                    mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                    DSPReporte.Clear();
                    BarraEstado.mostrarMensaje("Cargando registros, por favor espere...");
                    //DETALLE
                    //List<ReporteOperacionDE> ListReporteOperacionDetalle = new List<ReporteOperacionDE>();
                    //if(CboProvision.Value.ToString() == "C" || CboProvision.Value.ToString() == "T")
                    //{
                    //    ListReporteOperacionDetalle.AddRange(Consultas.ListaReporteOperacionDetalle("C", CboPeriodo.Value, CboMoneda.Value, "R", CantidadDecimalesGeneral));
                    //}
                    //if (CboProvision.Value.ToString() == "I" || CboProvision.Value.ToString() == "T")
                    //{
                    //    ListReporteOperacionDetalle.AddRange(Consultas.ListaReporteOperacionDetalle("I", CboPeriodo.Value, CboMoneda.Value, "R", CantidadDecimalesGeneral));
                    //}

                    //List<ReporteOperacionDE> ListReporteOperacion = new List<ReporteOperacionDE>();
                    List<ReporteOperacionDE> ListReporteOperacionFiltrado = new List<ReporteOperacionDE>();
                    //if (CboProvision.Value.ToString() == "C" || CboProvision.Value.ToString() == "T")
                    //{
                    //    ListReporteOperacion.AddRange(Consultas.ListaReporteOperacion("C", CboPeriodo.Value, CboMoneda.Value, "R", CantidadDecimalesGeneral));
                    //}
                    //if (CboProvision.Value.ToString() == "I" || CboProvision.Value.ToString() == "T")
                    //{
                    //    ListReporteOperacion.AddRange(Consultas.ListaReporteOperacion("I", CboPeriodo.Value, CboMoneda.Value, "R", CantidadDecimalesGeneral));
                    //}

                    //List<FacturaNotaCreditoDE> lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
                    //lstFacturaNotaCredito = Consultas.ListaFacturaNotaCreditoAsociado(ListReporteOperacion, "C");

                    ReporteOperacionPICDE reporte = new ReporteOperacionPICDE();
                    reporte = Consultas.ListaReporteOperacionConsilidado("R", "Y", CboProvision.Value, CboPeriodo.Value, CboMoneda.Value, "R", CantidadDecimalesGeneral);

                    if (UDUsuario.Value.Trim() == "" && UDSocio.Value.Trim() != "")
                    {
                        ListReporteOperacionFiltrado = reporte.lstRepOperacionCab.Where(o => o.codsocio.Contains(UDSocio.Value.Trim())).ToList();
                    }
                    else if (UDUsuario.Value.Trim() != "" && UDSocio.Value.Trim() == "")
                    {
                        ListReporteOperacionFiltrado = reporte.lstRepOperacionCab.Where(o => o.usuario.Contains(UDUsuario.Value.Trim())).ToList();
                    }
                    else if (UDUsuario.Value.Trim() != "" && UDSocio.Value.Trim() != "")
                    {
                        ListReporteOperacionFiltrado = reporte.lstRepOperacionCab.Where(o => o.usuario.Contains(UDUsuario.Value.Trim()) && o.codsocio.Contains(UDSocio.Value.Trim())).ToList();
                    }
                    else
                    {
                        ListReporteOperacionFiltrado = reporte.lstRepOperacionCab;
                    }

                    foreach (ReporteOperacionDE cab in ListReporteOperacionFiltrado.Where(o => o.vencido == true))
                    {
                        DSPReporte.InsertRecord(DSPReporte.Size);
                        DSPReporte.SetValue("Code", DSPReporte.Size - 1, cab.code);
                        DSPReporte.SetValue("U_MSSIC_PROIC", DSPReporte.Size - 1, cab.provision);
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
                            DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, cab.saldo_sol.ToString());
                        }
                        else
                        {
                            DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, cab.monto_usd.ToString());
                            DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, cab.saldo_usd.ToString());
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
                        DSPReporte.SetValue("U_MSSIC_USUARIO", DSPReporte.Size - 1, cab.usuario);
                        //DSPReporte.SetValue("U_MSSIC_REF1", DSPReporte.Size - 1, cab.nombresocio);                        

                        //if (cab.codfactura != "")
                        //{
                        //    DSPReporte.SetValue("U_MSSIC_CODFA", DSPReporte.Size - 1, cab.codfactura);
                        //    DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, cab.foliofactura);
                        //    DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, cab.fechafactura.ToString("yyyyMMdd"));
                        //    DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, cab.usuariofactura);
                        //}

                        DSPReporte.SetValue("U_MSSIC_COMEN", DSPReporte.Size - 1, cab.comentario);
                        AsientoContableDE asiento = Consultas.AsientoProvision(cab.asiento);
                        if(asiento != null)
                        {
                            DSPReporte.SetValue("U_MSSIC_FECPRO", DSPReporte.Size - 1, asiento.fechaasiento.ToString("yyyyMMdd"));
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
                                if (cab.saldo_sol == 0)
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, "0");
                                }
                                else
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, det.saldo_sol.ToString());
                                }
                            }
                            else
                            {
                                DSPReporte.SetValue("U_MSSIC_MONTO", DSPReporte.Size - 1, det.monto_usd.ToString());
                                if (cab.saldo_sol == 0)
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, "0");
                                }
                                else
                                {
                                    DSPReporte.SetValue("U_MSSIC_SALDO", DSPReporte.Size - 1, det.saldo_usd.ToString());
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
                            //DSPReporte.SetValue("U_MSSIC_REF1", DSPReporte.Size - 1, det.nombresocio);
                            DSPReporte.SetValue("U_MSSIC_CODART", DSPReporte.Size - 1, det.codarticulo);
                            DSPReporte.SetValue("U_MSSIC_DESART", DSPReporte.Size - 1, det.descripcionarticulo);
                            DSPReporte.SetValue("U_MSSIC_TIPMOV", DSPReporte.Size - 1, det.tipomovimiento);
                            //DSPReporte.SetValue("U_MSSIC_FOLFA", DSPReporte.Size - 1, det.foliofactura);
                            //DSPReporte.SetValue("U_MSSIC_FECFA", DSPReporte.Size - 1, det.fechafactura.ToString("yyyyMMdd"));
                            //DSPReporte.SetValue("U_MSSIC_USUFA", DSPReporte.Size - 1, det.usuariofactura);
                        }


                    }

                    if (ListReporteOperacionFiltrado.Count == 0)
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
                    BarraEstado.mostrarError("Seleccionar el Periodo, Moneda y la Tipo de Provisión");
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

