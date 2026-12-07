using RestSharp;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.dao;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity.ProvisionBean;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.bl
{
    public class ProvisionICBL : RestCall
    {
        public static string ObtenerPeriodos(CompanyBean sociedad)
        {
            string Periodos = "";
            try
            {
                string SessionId = string.Empty, RouteId = string.Empty;
                var lstperiodos = PeriodoDAO.obtenerPeriodos(MainProcess.mConn.urlGetPeriodo + "?database=" + sociedad.base_datos);
                Periodos = string.Join(", ", lstperiodos.Select(o => o.AbsEntry.ToString().Trim()).ToArray());

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ObtenerPeriodos() > " + ex.Message);
            }
            return Periodos;

        }

        public static void CrearAsientoRevVencidoSAP(CompanyBean sociedad, string periodos, AdministrationBean decimalessap, AddOnConfigBean addonconfig)
        {
            try
            {
                List<ProvisionBean> lstProvisiones = new List<ProvisionBean>();
                List<ProvisionBean> lstProvisionCosto = new List<ProvisionBean>();
                List<ProvisionBean> lstProvisionIngreso = new List<ProvisionBean>();
                List<ProvisionBean> lstProvisionSinFactura = new List<ProvisionBean>();
                List<FacturaNotaCreditoBean> lstProvisionFacturado = new List<FacturaNotaCreditoBean>();

                //listar operaciones costos
                //lstProvisionCosto = ProvisionICDAO.obtenerProvision(MainProcess.mConn.urlGetProvisionIC + "?database=" + sociedad.base_datos + "&periodo="+ periodos + "&toper=C&estado=F");
                //lstProvisiones.AddRange(lstProvisionCosto);
                //lstProvisionCosto = ProvisionICDAO.obtenerProvision(MainProcess.mConn.urlGetProvisionIC + "?database=" + sociedad.base_datos + "&periodo=" + periodos + "&toper=C&estado=C");
                //lstProvisiones.AddRange(lstProvisionCosto);
                lstProvisionCosto = ProvisionICDAO.obtenerProvision(MainProcess.mConn.urlGetProvisionIC + "?database=" + sociedad.base_datos + "&periodo=" + periodos + "&toper=I&estado=F");
                lstProvisiones.AddRange(lstProvisionCosto);

                //listar operaciones ingresos
                //lstProvisionIngreso = ProvisionICDAO.obtenerProvision(MainProcess.mConn.urlGetProvisionIngreso + "?database=" + sociedad.base_datos + "&periodo=" + periodos);
                //lstProvisiones.AddRange(lstProvisionIngreso);                

                foreach (ProvisionBean operacion in lstProvisiones)
                {
                    List<FacturaNotaCreditoBean> lstFacturas = new List<FacturaNotaCreditoBean>();
                    lstFacturas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectFactNota + "?database=" + sociedad.base_datos + "&code=" + operacion.Code + "&tdoc=" + operacion.U_MSSIC_TDOCU));

                    //if (lstFacturas.Count > 0)
                    //{
                    //    lstProvisionFacturado.AddRange(lstFacturas);
                    //}
                    //else
                    //{
                    foreach (FacturaNotaCreditoBean facturas in lstFacturas)
                    {
                        operacion.DocEntry = facturas.DocEntry;
                        lstProvisionSinFactura.Add(operacion);
                    }
                }

                if (lstProvisionSinFactura.Count > 0)
                {
                    RegistrarAsientosReversion(lstProvisionSinFactura, sociedad, "N", decimalessap, addonconfig);
                }

                //if (lstProvisionFacturado.Count > 0)
                //{
                //    FacturaNotaCreditoDAO.ProcesarOperacionesxDocumentoOrigen(sociedad, lstProvisionFacturado, decimalessap, "N", addonconfig);
                //}
                //RegistrarAsientosReversion(lstProvisiones, sociedad, "N", decimalessap, addonconfig);

                /**************************************************************/
                //PROCESO DE VENCIDOS
                /**************************************************************/
                //if (MainProcess.mConn.RevertirXVencimiento == "Y") //AJUSTE PARA DESHABILITAR LOS VENCIMIENTOS AUTOMATICOS
                //{
                //    lstProvisiones = new List<ProvisionBean>();
                //    //listar operaciones ingresos / costos vencidas (>=60 dias)                
                //    lstProvisiones = ProvisionICDAO.obtenerProvision(MainProcess.mConn.urlGetAsientoVencido + "?database=" + sociedad.base_datos + "&dias=" + addonconfig.U_MSSIC_DIAVEN.ToString());
                //    //lstProvisiones.AddRange(lstProvisionCosto);
                //    //listar operaciones ingresos vencidas (>=60 dias)
                //    //lstProvisionIngreso = ProvisionICDAO.obtenerProvision(MainProcess.mConn.urlGetAsientoIngreVenc + "?database=" + sociedad.base_datos);
                //    //lstProvisiones.AddRange(lstProvisionIngreso);

                //    foreach (ProvisionBean operacion in lstProvisiones)
                //    {
                //        List<FacturaNotaCreditoBean> lstFacturas = new List<FacturaNotaCreditoBean>();
                //        lstFacturas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectFactNota + "?database=" + sociedad.base_datos + "&code=" + operacion.Code + "&tdoc=" + operacion.U_MSSIC_TDOCU));

                //        if (lstFacturas.Count > 0)
                //        {
                //            lstProvisionFacturado.AddRange(lstFacturas);
                //        }
                //        else
                //        {
                //            lstProvisionSinFactura.Add(operacion);
                //        }
                //    }

                //    if (lstProvisionSinFactura.Count > 0)
                //    {
                //        RegistrarAsientosReversion(lstProvisionSinFactura, sociedad, "Y", decimalessap, addonconfig);
                //    }

                //    if (lstProvisionFacturado.Count > 0)
                //    {
                //        FacturaNotaCreditoDAO.ProcesarOperacionesxDocumentoOrigen(sociedad, lstProvisionFacturado, decimalessap, "Y", addonconfig);
                //    }

                //    //if(lstProvisionFacturado.Count > 0)
                //    //{
                //    //    FacturaNotaCreditoDAO.ActualizarFacturasCanceladas(sociedad, lstProvisionFacturado, decimalessap);
                //    //}

                //    //RegistrarAsientosReversion(lstProvisiones, sociedad, "Y", decimalessap, addonconfig);
                //}

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > registrarProvisonCostoEnSAP() > " + ex.Message);
            }
        }

        private static void RegistrarAsientosReversion(List<ProvisionBean> lstProvisiones, CompanyBean sociedad, string vencido, AdministrationBean decimalessap, AddOnConfigBean addonconfig)
        {
            string SessionId = string.Empty, RouteId = string.Empty;
            string TransIdExtorno = string.Empty;
            string reprovisionar = "N";

            //crear asiento reversion
            if (lstProvisiones.Count > 0)
            {
                List<string> LstAsientos = lstProvisiones.Select(o => o.U_MSSIC_NASIE).Distinct().ToList();

                foreach (string asiento in LstAsientos)
                {
                    ProvisionBean item = lstProvisiones.Find(o => o.U_MSSIC_NASIE == asiento);
                    if (item != null)
                    {
                        //string mensaje = JournalEntriesDAO.RegistrarAsientoRev(SessionId, RouteId, MainProcess.mConn.urlServiceLayer, item);
                        string numoper = item.U_MSSIC_NUMOP;
                        //string tipoper = item.U_MSSIC_PROIC;
                        //string sociomoneda = item.CLPR_MONEDA;
                        //string tipdoc = item.U_MSSIC_TDOCU;
                        string estado = item.U_MSSIC_ESTAD;
                        DateTime? fechafactura = item.U_MSSIC_FECFA;
                        DateTime? fechacancelado = item.U_MSSIC_FECAN;
                        OperacionProvisionICBean Operacion = new OperacionProvisionICBean();

                        if (vencido == "Y")
                        {
                            reprovisionar = "Y";
                        }
                        else
                        {
                            reprovisionar = item.U_MSSIC_REPROV;
                        }
                        //string comentario = item.Memo + "(Reversal) - " + asiento;

                        //if (mensaje == "OK")
                        //{
                        //    string numasientorev = JournalEntriesDAO.BuscarAsientoRev(SessionId, RouteId, MainProcess.mConn.urlServiceLayer, comentario);
                        //    if(numasientorev == "")
                        //    {
                        //        comentario = item.Memo + "(Anulación) - " + asiento;
                        //        numasientorev = JournalEntriesDAO.BuscarAsientoRev(SessionId, RouteId, MainProcess.mConn.urlServiceLayer, comentario);
                        //    }

                        //    if(numasientorev != "")
                        //    {
                        //        ProvisionICDAO.ActualizarAsientoReversion(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&toper=" + tipoper + "&numop=" + numoper + "&asientorev=" + numasientorev);
                        //    }                                
                        //}

                        Operacion.Code = item.Code;
                        Operacion.SocioNegocio = item.U_MSSIC_CCLPR;
                        Operacion.DocumentoPago = null;
                        Operacion.DocumentoHistorico = null;
                        Operacion.TipoDocumento = item.U_MSSIC_TDOCU;
                        Operacion.IDDocumentoOrigen = item.U_MSSIC_NUMOP;
                        Operacion.TipoOperacion = item.U_MSSIC_PROIC;
                        Operacion.IncluyeIGV = Comunes.ValidaIncluyeIGV(item.U_MSSIC_INCIGV, item.U_MSSIC_TDOCU);
                        Operacion.Moneda = item.U_MSSIC_MONED;
                        Operacion.TipoCambio = 0;
                        Operacion.AsientoProvision = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, asiento);

                        if (Operacion.AsientoProvision != null)
                        {
                            //VALIDA ASIENTO PROVISION
                            bool estadoAsientoProv = AsientoDAO.ValidaAsientoActivo(sociedad, Operacion.AsientoProvision.JdtNum.ToString());

                            if (estadoAsientoProv)
                            {
                                //FECHA ASIENTO REV
                                DateTime fechareversion = DateTime.Now;
                                if (vencido == "Y")
                                {
                                    int diavencimiento = Convert.ToInt32(addonconfig.U_MSSIC_DIAVEN);

                                    DateTime FechaAsiento = DateTime.ParseExact(Operacion.AsientoProvision.ReferenceDate, "yyyy-MM-dd",
                                        System.Globalization.CultureInfo.InvariantCulture);
                                    fechareversion = FechaAsiento.AddDays(diavencimiento);
                                }
                                else
                                {
                                    if (fechacancelado != null)
                                    {
                                        fechareversion = (DateTime)fechacancelado;
                                    }
                                    else if (fechafactura != null)
                                    {
                                        fechareversion = (DateTime)fechafactura;
                                    }
                                }

                                decimal TipoCambioFecha = TipoCambioDAO.obtenerTipoCambioxFecha(sociedad, fechareversion.ToString("yyyyMMdd"));
                                if (TipoCambioFecha != 0)
                                {
                                    //TransIdExtorno = AsientoDAO.ValidaAsientoExtorno(sociedad, Operacion.AsientoProvision.JdtNum.ToString());

                                    //if (string.IsNullOrEmpty(item.U_MSSIC_NASIER) && string.IsNullOrEmpty(TransIdExtorno))
                                    //{
                                    Operacion.DocumentoOrigen = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, item.U_MSSIC_NUMOP.ToString(), "OV", decimalessap, Operacion);
                                    Operacion.DocumentoPago = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, item.DocEntry.ToString(), "F", decimalessap, Operacion);
                                    Operacion.AsientoReversion = JournalEntriesDAO.RegistrarAsientoRev(sociedad, MainProcess.mConn.urlServiceLayer, fechareversion, Constant.PROC_REVERSION_PARCIAL, decimalessap, Operacion, TipoCambioFecha);
                                    //}
                                    //else
                                    //{
                                    //    if (!string.IsNullOrEmpty(item.U_MSSIC_NASIER))
                                    //    {
                                    //        Operacion.AsientoReversion = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, item.U_MSSIC_NASIER);
                                    //    }
                                    //    else
                                    //        Operacion.AsientoReversion = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, TransIdExtorno);



                                    //}

                                    if (Operacion.AsientoReversion != null)
                                    {
                                        if (Operacion.AsientoReversion.JdtNum != 0)
                                        {
                                            estado = "R";
                                            ProvisionICDAO.ActualizarAsientoReversion(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&code=" + item.Code + "&asientorev=" + Operacion.AsientoReversion.JdtNum.ToString() + "&numrec=&vencido=" + vencido + "&estado=" + estado + "&asientocancel=N&reprovisionar=" + reprovisionar);
                                            FacturaNotaCreditoDAO.ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + item.DocEntry.ToString() + "&asientoTC=" + Operacion.AsientoReversion.JdtNum + "&asiento=&recon=&estado=" + "P" + "&code=" + item.Code);
                                        }
                                        else
                                        {
                                            MainProcess.log.Error("No se pudo crear el asiento >" + Operacion.Code);
                                        }
                                    }
                                }
                                else
                                {
                                    MainProcess.log.Error(string.Format("ProvicionCosto > RegistrarAsientosReversion() > Oper:{0} Error:{1} {2}", Operacion.Code, "No se detecto el tipo de cambio para la fecha del asiento de reversión", fechareversion.ToString("yyyyMMdd")));
                                }
                            }
                            //else
                            //{
                            //    estado = "R";

                            //    ProvisionICDAO.ActualizarAsientoReversion(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&code=" + item.Code + "&asientorev=" + item.U_MSSIC_NASIER + "&numrec=&vencido=" + vencido + "&estado=" + estado + "&asientocancel=Y&reprovisionar=" + reprovisionar);
                            //}
                        }
                    }
                }
            }
            else
            {
                MainProcess.log.Error("No hay Operaciones por procesar");
            }

            //string SessionId = string.Empty, RouteId = string.Empty;
            ////crear asiento reversion
            //if (lstProvisiones.Count > 0)
            //{
            //    List<int> LstAsientos = lstProvisiones.Select(o => o.TransId).Distinct().ToList();

            //    IRestResponse loginResp = LoginDAO.iniciarSesion(sociedad, MainProcess.mConn.urlServiceLayer);
            //    if (loginResp.StatusCode == HttpStatusCode.OK)
            //    {
            //        sociedad.inSession = true;
            //        SessionId = loginResp.Cookies[0].Value.ToString();
            //        RouteId = loginResp.Cookies[1].Value.ToString();
            //        sociedad.sessionId = SessionId;
            //        sociedad.routeId = RouteId;

            //        foreach (int asiento in LstAsientos)
            //        {
            //            string numasiento = JournalEntriesDAO.RegistrarAsientoRev(SessionId, RouteId, MainProcess.mConn.urlServiceLayer, lstProvisiones.Where(o => o.TransId == asiento).ToList());
            //            string numoper = lstProvisiones.Where(p => p.TransId == asiento).Select(o => o.U_MSSIC_NUMOP).FirstOrDefault();
            //            string tipoper = lstProvisiones.Where(p => p.TransId == asiento).Select(o => o.TIPO_PROV).FirstOrDefault();
            //            if (numasiento != "")
            //            {
            //                ProvisionICDAO.ActualizarAsientoReversion(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&toper=" + tipoper + "&numop=" + numoper + "&asientorev=" + numasiento);
            //            }
            //        }
            //    }
            //    else
            //    {
            //        MainProcess.log.Error("Login Failed >" + sociedad.descripcion + " > " + loginResp.Content);
            //    }
            //}
            //else
            //{
            //    MainProcess.log.Error("No hay Operaciones por procesar");
            //}
        }
        private static string SeleccionarServicio(string tdoc, string Tabla_factura)
        {
            string service = "";

            if (Tabla_factura == "F")
            {
                if (tdoc == "CEM")
                {
                    service = Constant.PurchaseInvoices;
                }
                else if (tdoc == "CSD")
                {
                    service = Constant.PurchaseCreditNotes;
                }
                else if (tdoc == "IEM")
                {
                    service = Constant.Invoices;
                }
                else if (tdoc == "ISD")
                {
                    service = Constant.CreditNotes;
                }
            }
            else if (Tabla_factura == "T")
            {
                if (tdoc == "CEM")
                {
                    service = Constant.PurchaseDeliveryNotes;
                }
                else if (tdoc == "CSD")
                {
                    service = Constant.GoodsReturnRequest;
                }
                else if (tdoc == "IEM")
                {
                    service = Constant.DeliveryNotes;
                }
                else if (tdoc == "ISD")
                {
                    service = Constant.ReturnRequest;
                }
            }
            else if (Tabla_factura == "OV")
            {
                service = Constant.ORDERS;

            }

            return service;
        }
        public static PurchaseInvoicesBean BuscarDocumentoPago(CompanyBean sociedad, string urlSL, string docentry, string servicio)
        {
            //string numasiento = "";
            var mList = new List<PurchaseInvoicesBean>();
            var documento = new PurchaseInvoicesBean();

            try
            {
                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + servicio + "(" + docentry + ") ", Method.GET, sociedad.sessionId, sociedad.routeId, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains("DocEntry"))
                    {
                        documento = SimpleJson.SimpleJson.DeserializeObject<PurchaseInvoicesBean>(response.Content);
                    }
                    else
                    {
                        MainProcess.log.Error(string.Format("FacturaNotaCreditoDAO > BuscarDocumentoPago() > Sociedad:{0} Documento:{1} Error:{2}", sociedad.base_datos, docentry, response.Content.ToString()));
                    }
                }
                else
                {
                    MainProcess.log.Error(string.Format("FacturaNotaCreditoDAO > BuscarDocumentoPago() > Sociedad:{0} Documento:{1} Error:{2}", sociedad.base_datos, docentry, response.Content));
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error(string.Format("FacturaNotaCreditoDAO > BuscarDocumentoPago() > Sociedad:{0} Documento:{1} Error:{2}", sociedad.base_datos, docentry, ex.Message));
            }

            return documento;
        }
        private static PurchaseInvoicesBean FormatearDocumentoxMoneda(CompanyBean sociedad, string urlSL, string docentry, string TipoDoc, AdministrationBean decimalessap, OperacionProvisionICBean Operacion)
        {
            PurchaseInvoicesBean documento = new PurchaseInvoicesBean();
            try
            {
                string Servicio = SeleccionarServicio(Operacion.TipoDocumento, TipoDoc);
                decimal DocTotal_sol = 0;
                decimal DocTotal_usd = 0;
                decimal VatSum_sol = 0;
                decimal VatSum_usd = 0;
                decimal DocTotal_sys = 0;
                decimal VatSum_sys = 0;

                documento = BuscarDocumentoPago(sociedad, MainProcess.mConn.urlServiceLayer, docentry, Servicio);

                if (TipoDoc == "T")
                {
                    foreach (Documentline linea in documento.DocumentLines)
                    {
                        if (Operacion.Moneda == Constant.MONEDA_USD)
                        {
                            DocTotal_sol = DocTotal_sol + Math.Round(linea.RowTotalFC * Operacion.TipoCambio, decimalessap.PriceDec);
                            DocTotal_usd = DocTotal_usd + linea.RowTotalFC;
                            DocTotal_sys = DocTotal_sys + linea.RowTotalSC;

                            VatSum_sol = VatSum_sol + Math.Round(linea.NetTaxAmountFC * Operacion.TipoCambio, decimalessap.PriceDec);
                            VatSum_usd = VatSum_usd + linea.NetTaxAmountFC;
                            VatSum_sys = VatSum_sys + linea.NetTaxAmountSC;

                            linea.LineTotal = Math.Round(linea.RowTotalFC * Operacion.TipoCambio, decimalessap.PriceDec);
                        }
                        else
                        {
                            DocTotal_sol = DocTotal_sol + linea.LineTotal;
                            DocTotal_usd = DocTotal_usd + linea.RowTotalFC;
                            DocTotal_sys = DocTotal_sys + linea.RowTotalSC;

                            VatSum_sol = VatSum_sol + linea.NetTaxAmount;
                            VatSum_usd = VatSum_usd + linea.NetTaxAmountFC;
                            VatSum_sys = VatSum_sys + linea.NetTaxAmountSC;
                        }
                    }
                }
                else if (TipoDoc == "F")
                {
                    foreach (Documentline linea in documento.DocumentLines.Where(o => o.BaseEntry.ToString() == Operacion.IDDocumentoOrigen))
                    {
                        if (Operacion.Moneda == Constant.MONEDA_USD)
                        {
                            DocTotal_sol = DocTotal_sol + Math.Round(linea.RowTotalFC * Operacion.TipoCambio, decimalessap.PriceDec);
                            DocTotal_usd = DocTotal_usd + linea.RowTotalFC;
                            DocTotal_sys = DocTotal_sys + linea.RowTotalSC;

                            VatSum_sol = VatSum_sol + Math.Round(linea.NetTaxAmountFC * Operacion.TipoCambio, decimalessap.PriceDec);
                            VatSum_usd = VatSum_usd + linea.NetTaxAmountFC;
                            VatSum_sys = VatSum_sys + linea.NetTaxAmountSC;

                            linea.LineTotal = Math.Round(linea.RowTotalFC * Operacion.TipoCambio, decimalessap.PriceDec);
                        }
                        else
                        {
                            DocTotal_sol = DocTotal_sol + linea.LineTotal;
                            DocTotal_usd = DocTotal_usd + linea.RowTotalFC;
                            DocTotal_sys = DocTotal_sys + linea.RowTotalSC;

                            VatSum_sol = VatSum_sol + linea.NetTaxAmount;
                            VatSum_usd = VatSum_usd + linea.NetTaxAmountFC;
                            VatSum_sys = VatSum_sys + linea.NetTaxAmountSC;
                        }
                    }
                }
                else
                {
                    foreach (Documentline linea in documento.DocumentLines)
                    {
                        if (Operacion.Moneda == Constant.MONEDA_USD)
                        {
                            DocTotal_sol = DocTotal_sol + Math.Round(linea.RowTotalFC * Operacion.TipoCambio, decimalessap.PriceDec);
                            DocTotal_usd = DocTotal_usd + linea.RowTotalFC;
                            DocTotal_sys = DocTotal_sys + linea.RowTotalSC;

                            VatSum_sol = VatSum_sol + Math.Round(linea.NetTaxAmountFC * Operacion.TipoCambio, decimalessap.PriceDec);
                            VatSum_usd = VatSum_usd + linea.NetTaxAmountFC;
                            VatSum_sys = VatSum_sys + linea.NetTaxAmountSC;

                            linea.LineTotal = Math.Round(linea.RowTotalFC * Operacion.TipoCambio, decimalessap.PriceDec);
                        }
                        else
                        {
                            DocTotal_sol = DocTotal_sol + linea.LineTotal;
                            DocTotal_usd = DocTotal_usd + linea.RowTotalFC;
                            DocTotal_sys = DocTotal_sys + linea.RowTotalSC;

                            VatSum_sol = VatSum_sol + linea.NetTaxAmount;
                            VatSum_usd = VatSum_usd + linea.NetTaxAmountFC;
                            VatSum_sys = VatSum_sys + linea.NetTaxAmountSC;
                        }
                    }
                }

                documento.DocTotal = DocTotal_sol + VatSum_sol;
                documento.DocTotalFc = DocTotal_usd + VatSum_usd;
                documento.DocTotalSys = DocTotal_sys + VatSum_sys;
                documento.VatSum = VatSum_sol;
                documento.VatSumFc = VatSum_usd;
                documento.VatSumSys = VatSum_sys;
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FormatearDocumentoxMoneda > " + ex.Message);
            }

            return documento;
        }

        public static void ProcesarOperacionFact(CompanyBean sociedad, string periodos, AdministrationBean decimalessap, AddOnConfigBean addonconfig)
        {
            try
            {
                //COSTO ENTRADA
                //ProvisionICDAO.ActualizarOperacionFact(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CEM");
                //COSTO DEVOLUCION
                //ProvisionICDAO.ActualizarOperacionFact(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CSD");
                //INGRESO ENTREGA
                //ProvisionICDAO.ActualizarOperacionFact(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=IEM");
                //INGRESO DEVOLUCION
                //ProvisionICDAO.ActualizarOperacionFact(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=ISD");

                //ListarOperaciones Facturadas COSTOS
                List<FacturaNotaCreditoBean> lstOperFacturadas = new List<FacturaNotaCreditoBean>();
                List<FacturaNotaCreditoBean> lstOperFacturadasAProcesar = new List<FacturaNotaCreditoBean>();

                lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFact + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CEM"));

                lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFact + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CSD"));

                lstOperFacturadasAProcesar = ValidarFacturaEsPreProvision(lstOperFacturadas);
                //Crear Reversion y Reconciliacion
                //añadir creacion de asiento por tc FacturaNotaCreditoDAO.ProcesarOperacionesFacturadas(sociedad, lstOperFacturadasAProcesar, decimalessap);
                FacturaNotaCreditoDAO.GenerarAsientoPorTCGasto(sociedad, lstOperFacturadasAProcesar, decimalessap);
                //ListarOperaciones Facturadas INGRESOS
                lstOperFacturadas = new List<FacturaNotaCreditoBean>();
                lstOperFacturadasAProcesar = new List<FacturaNotaCreditoBean>();

                //lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFact + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=IEM"));

                //lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFact + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=ISD"));

                lstOperFacturadasAProcesar = ValidarFacturaEsPreProvision(lstOperFacturadas);
                //Crear Reversion y Reconciliacion
                FacturaNotaCreditoDAO.ActualizarOperacionesFacturadas(sociedad, lstOperFacturadasAProcesar, decimalessap);

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarOperaciones() > " + ex.Message);
            }
        }

        public static void CancelarAsientoReconciliacionFactura(CompanyBean sociedad, string periodos, AdministrationBean decimalessap)
        {
            try
            {
                List<FacturaNotaCreditoBean> lstOperFacturadas = new List<FacturaNotaCreditoBean>();


                lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFactCancel + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CEM"));

                lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFactCancel + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CSD"));

                lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFactCancel + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=IEM"));

                lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectOperFactCancel + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=ISD"));

                //Cancelar Facturas Canceladas
                FacturaNotaCreditoDAO.ActualizarFacturasCanceladas(sociedad, lstOperFacturadas, decimalessap);
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarOperaciones() > " + ex.Message);
            }
        }

        public static void ActualizarOperacionCanceladas(CompanyBean sociedad, string periodos)
        {
            try
            {
                //COSTO ENTRADA
                List<EntradasCanceladas> lstentradascanceladas = ProvisionICDAO.ObtenerOperacionCanceladas(MainProcess.mConn.urlGetSelectOpeCan + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CEM");
                 
                var gruposEntradas = lstentradascanceladas
    .GroupBy(e => new { e.DocEntry, e.U_MSS_IC_NRAEE });

                foreach (var grupo in gruposEntradas)
                { 
                    EntradasCanceladas primeraEntrada = grupo.First();

                    JournalEntryRev asiento = JournalEntriesDAO.BuscarAsientoreversion(
                        sociedad,
                        MainProcess.mConn.urlServiceLayer,
                        primeraEntrada.U_MSS_IC_NRAEE.ToString(),
                        primeraEntrada.DocDate);

                    if (asiento != null)
                    {
                        int nuevoJdtNum = JournalEntriesDAO.CrearAsientoReversion(
                            sociedad,
                            MainProcess.mConn.urlServiceLayer,
                            primeraEntrada.DocEntry,
                            asiento);

                        if (nuevoJdtNum != 0)
                        {
                            MainProcess.log.Info("Asiento reversa creado: " + nuevoJdtNum);
                            System.Threading.Thread.Sleep(3000);
                             
                            foreach (EntradasCanceladas entrada in grupo)
                            {
                                ProvisionICDAO.ActualizarOperacionCanceladas(
                                    MainProcess.mConn.urlUpdateOpeCanxCode +
                                    "?database=" + sociedad.base_datos +
                                    "&toper=C&periodos=" + periodos +
                                    "&tdoc=CEM" +
                                    "&code=" + entrada.Code +
                                    "&docdate=" + entrada.DocDate +
                                    "&docentryentrada=" + entrada.DocEntry +
                                    "&asientoreversion=" + nuevoJdtNum);
                            }
                        }
                    }
                }

               
                //COSTO DEVOLUCION
                ProvisionICDAO.ActualizarOperacionCanceladas(MainProcess.mConn.urlGetUpdateOpeCan + "?database=" + sociedad.base_datos + "&toper=C&periodos=" + periodos + "&tdoc=CSD");
                //INGRESO ENTREGA
                ProvisionICDAO.ActualizarOperacionCanceladas(MainProcess.mConn.urlGetUpdateOpeCan + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=IEM");
                //INGRESO DEVOLUCION
                ProvisionICDAO.ActualizarOperacionCanceladas(MainProcess.mConn.urlGetUpdateOpeCan + "?database=" + sociedad.base_datos + "&toper=I&periodos=" + periodos + "&tdoc=ISD");

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarOperaciones() > " + ex.Message);
            }
        }

        public static void ValidarFacturasHistoricasPrepProvision(CompanyBean sociedad, string periodos)
        {
            try
            {
                List<FacturaNotaCreditoBean> lstOperFacturadas = new List<FacturaNotaCreditoBean>();

                lstOperFacturadas.AddRange(FacturaNotaCreditoDAO.ListaFacturaHistorico(MainProcess.mConn.urlGetSelectFactPreProvision + "?database=" + sociedad.base_datos + "&periodos=" + periodos));

                FacturaNotaCreditoDAO.ProcesarFacturasPreProvision(sociedad, lstOperFacturadas);
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarOperaciones() > " + ex.Message);
            }
        }

        private static List<FacturaNotaCreditoBean> ValidarFacturaEsPreProvision(List<FacturaNotaCreditoBean> lstFacturasOperacion)
        {
            List<FacturaNotaCreditoBean> lstFacturaSeleccionadas = new List<FacturaNotaCreditoBean>();
            //List<string> lstOper = lstFacturasOperacion.Select(x => x.Code).Distinct().ToList();
            List<int> lstfacturas = lstFacturasOperacion.Select(x => x.DocEntry).Distinct().ToList();

            foreach (int fact in lstfacturas)
            {
                string historico = lstFacturasOperacion.Where(x => x.DocEntry == fact).Select(x => x.U_MSSIC_FACHIS).FirstOrDefault();
                if (!string.IsNullOrEmpty(historico))
                {
                    string[] fachis = historico.Split(',');

                    int pos = Array.IndexOf(fachis, fact.ToString());
                    if (pos > -1)
                    {
                        // the array contains the string and the pos variable
                        // will have its position in the array
                    }
                    else
                    {
                        lstFacturaSeleccionadas.AddRange(lstFacturasOperacion.Where(o => o.DocEntry == fact));
                    }
                }
                else
                {
                    lstFacturaSeleccionadas.AddRange(lstFacturasOperacion.Where(o => o.DocEntry == fact));
                }
            }

            return lstFacturaSeleccionadas;
        }

        //public static void ActualizarAsientoRev(CompanyBean sociedad, string TipoProv, string NumOper, string NroAsientoRev)
        //{
        //    try
        //    {
        //        ProvisionICDAO.ActualizarAsientoReversion(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&toper=" + TipoProv + "&numop=" + NumOper + "&asientorev=" + NroAsientoRev);
        //    }
        //    catch(Exception ex)
        //    {
        //        MainProcess.log.Error("ProvicionCosto > ActualizarOperaciones() > " + ex.Message);
        //    }
        //}
    }
}
