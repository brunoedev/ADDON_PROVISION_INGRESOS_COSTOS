using Newtonsoft.Json.Linq;
using RestSharp;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.dao
{
    class FacturaNotaCreditoDAO : RestCall
    {
        public static List<FacturaNotaCreditoBean> obtenerOperacionesFacturadas(string url)
        {
            var mList = new List<FacturaNotaCreditoBean>();

            try
            {
                IRestResponse response = makeRequest(url, Method.GET);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        ResponseBean objResponse = SimpleJson.SimpleJson.DeserializeObject<ResponseBean>(response.Content);
                        if (objResponse.ResponseStatus.Equals(Constant.STATUS_SUCCESS))
                        {
                            if (objResponse.Response.message.value != null &&
                                objResponse.Response.message.value.Count > 0)
                                mList.AddRange(objResponse.Response.message.value);
                        }
                    }
                    else
                    {
                        MainProcess.log.Error("FacturaNotaCreditoDAO > obtenerOperacionesFacturadas() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("FacturaNotaCreditoDAO > obtenerOperacionesFacturadas() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FacturaNotaCreditoDAO > obtenerOperacionesFacturadas() > " + ex.Message);
            }

            return mList;
        }

        public static List<FacturaNotaCreditoBean> ListaFacturaHistorico(string url)
        {
            var mList = new List<FacturaNotaCreditoBean>();

            try
            {
                IRestResponse response = makeRequest(url, Method.GET);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        ResponseBean objResponse = SimpleJson.SimpleJson.DeserializeObject<ResponseBean>(response.Content);
                        if (objResponse.ResponseStatus.Equals(Constant.STATUS_SUCCESS))
                        {
                            if (objResponse.Response.message.value != null &&
                                objResponse.Response.message.value.Count > 0)
                                mList.AddRange(objResponse.Response.message.value);
                        }
                    }
                    else
                    {
                        MainProcess.log.Error("FacturaNotaCreditoDAO > ListaOperacionesFactura() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("FacturaNotaCreditoDAO > ListaOperacionesFactura() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FacturaNotaCreditoDAO > ListaOperacionesFactura() > " + ex.Message);
            }

            return mList;
        }

        public static List<FacturaItemBean> obtenerItemsFacturadas(string url)
        {
            var mList = new List<FacturaItemBean>();

            try
            {
                IRestResponse response = makeRequest(url, Method.GET);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        ResponseItemBean objResponse = SimpleJson.SimpleJson.DeserializeObject<ResponseItemBean>(response.Content);
                        if (objResponse.ResponseStatus.Equals(Constant.STATUS_SUCCESS))
                        {
                            if (objResponse.Response.message.value != null &&
                                objResponse.Response.message.value.Count > 0)
                                mList.AddRange(objResponse.Response.message.value);
                        }
                    }
                    else
                    {
                        MainProcess.log.Error("FacturaNotaCreditoDAO > obtenerOperacionesFacturadas() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("FacturaNotaCreditoDAO > obtenerOperacionesFacturadas() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FacturaNotaCreditoDAO > obtenerOperacionesFacturadas() > " + ex.Message);
            }

            return mList;
        }

        public static bool GenerarAsientoPorTCGasto(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstOperFacturadas, AdministrationBean decimalessap)
        {
            var res = true;

            try
            {
                OperacionProvisionICBean Operacion = new OperacionProvisionICBean();
                List<FacturaNotaCreditoBean> lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();
                List<FacturaNotaCreditoBean> lstFacturasxDocumentoPreProvision = new List<FacturaNotaCreditoBean>();

                var operacionesAgrupadas = lstOperFacturadas.GroupBy(x => new
                {
                    x.U_MSSIC_NUMOP,
                    x.U_MSSIC_TDOCU
                })
                .Select(g => g.First())
                .ToList();

                foreach (string oper in operacionesAgrupadas.Select(o => o.Code).Distinct())
                {
                    bool procesar = true;
                    string estadooper = Constant.EST_PROC;
                    string estadofact = string.Empty;
                    decimal MAcumFacturaSOL = 0;
                    decimal MAcumFacturaUSD = 0;
                    decimal IGVAcumFacturaSOL = 0;
                    decimal IGVAcumFacturaUSD = 0;
                    decimal NuevoSaldoSOL = 0;
                    decimal NuevoSaldoUSD = 0;
                    decimal diferenciadecimal = 0.5M;
                    string nservicio = string.Empty;

                    //bool incluyeIGV = true;                    
                    procesar = true;

                    Operacion = new OperacionProvisionICBean();
                    Operacion.Code = oper;

                    estadooper = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_ESTAD).FirstOrDefault();
                    Operacion.SocioNegocio = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_CCLPR).FirstOrDefault();
                    Operacion.IDDocumentoOrigen = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NUMOP).FirstOrDefault();
                    Operacion.IDAsientoProvision = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NASIE).FirstOrDefault();
                    string campoincigv = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_INCIGV).FirstOrDefault();

                    Operacion.TipoOperacion = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_PROIC).FirstOrDefault();
                    Operacion.TipoDocumento = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TDOCU).FirstOrDefault();
                    Operacion.Moneda = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_MONED).FirstOrDefault();
                    Operacion.TipoCambio = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TPCAM).FirstOrDefault();
                    Operacion.FacturaHistorica = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_FACHIS).FirstOrDefault();
                    Operacion.IncluyeIGV = Comunes.ValidaIncluyeIGV(campoincigv, Operacion.TipoDocumento);

                    Operacion.AsientoProvision = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDAsientoProvision);
                    if (Operacion.AsientoProvision != null)
                    {
                        bool estadoAsientoProv = AsientoDAO.ValidaAsientoActivo(sociedad, Operacion.AsientoProvision.JdtNum.ToString());

                        if (estadoAsientoProv)
                        {
                            decimal DocTotalSol = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Debit + x.Credit);
                            decimal DocTotalUSD = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCDebit + x.FCCredit);
                            decimal IGVSol = 0;
                            decimal IGVUSD = 0;

                            if (Operacion.IncluyeIGV)
                            {
                                IGVSol = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Debit + x.Credit);
                                IGVUSD = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.FCDebit + x.FCCredit);
                            }

                            //TipoCambio
                            if (Operacion.TipoCambio == 0)
                            {
                                if (Operacion.Moneda == Constant.MONEDA_USD)
                                {
                                    Operacion.TipoCambio = Math.Round(DocTotalSol / DocTotalUSD, decimalessap.RateDec);
                                }
                                else
                                {
                                    Operacion.TipoCambio = TipoCambioDAO.obtenerTipoCambio(sociedad, Operacion.Code, Operacion.Moneda);
                                }
                            }

                            var xd = lstOperFacturadas.Where(o => o.Code == oper && o.R_Reconciliacion == "").ToList();

                            foreach (int factura in lstOperFacturadas.Where(o => o.Code == oper && o.R_Reconciliacion == "").Select(o => o.DocEntry).Distinct())
                            {
                                DateTime FechaReversion = DateTime.Now;
                                DateTime FechaAsiento = DateTime.Now;
                                decimal DocTotal_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DocTotal_FAC).FirstOrDefault();
                                decimal DocTotalFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DocTotalFC_FAC).FirstOrDefault();
                                decimal VatSum_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.VatSum_FAC).FirstOrDefault();
                                decimal VatSumFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.VatSumFC_FAC).FirstOrDefault();
                                DateTime? FechaFactura = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DocDate).FirstOrDefault();
                                DateTime? FechaEntrega = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DocDateE).FirstOrDefault();
                                string IDAsientoReversion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.R_Asiento).FirstOrDefault();

                                decimal FCCreditE = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.FCCreditE).FirstOrDefault();
                                decimal CreditE = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.CreditE).FirstOrDefault();
                                decimal SYSCredE = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.SYSCredE).FirstOrDefault();
                                string FCCurrencyE = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.FCCurrencyE).FirstOrDefault();

                                decimal FCDebitF = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.FCDebitF).Max();
                                decimal DebitF = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DebitF).Max();
                                decimal SYSDebF = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.SYSDebF).Max();
                                string FCCurrencyF = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.FCCurrencyF).FirstOrDefault();

                                string U_MSSIC_PCPDT = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSSIC_PCPDT).FirstOrDefault();
                                string U_MSSIC_PCGDT = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSSIC_PCGDT).FirstOrDefault();

                                string ShortNameF = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.ShortNameF).FirstOrDefault();
                                string AccountF = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.AccountF).FirstOrDefault();

                                string docEntryEntrada = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSSIC_NUMOP).FirstOrDefault();
                                string transIdEntrada = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSSIC_NASIE).FirstOrDefault();

                                estadofact = Constant.FAC_PENDIENTE;
                                lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();

                                //DOCUMENTOS PREVIOS
                                //Documento Pago
                                Operacion.DocumentoPago = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, factura.ToString(), "F", decimalessap, Operacion);

                                //factura por documento
                                lstFacturasxDocumento = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, false);

                                //lstFacturasxDocumentoPreProvision = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, true);

                                //Asiento Reversion Consolidado Historico
                                //JournalEntriesBean AsientoRevConsolidado = AsientoReversionConsolidado(sociedad, lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).ToList(), Operacion);

                                //docuemnto Origen
                                Operacion.DocumentoOrigen = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDDocumentoOrigen, "T", decimalessap, Operacion);

                                decimal diferencia = 0;
                                decimal diferenciaMS = 0;
                                if (Operacion.Moneda == Constant.MONEDA_SOL)
                                {
                                    if (SYSCredE != SYSDebF)
                                    {
                                        if (CreditE != DebitF)
                                        {
                                            var tcE = Math.Round(CreditE / SYSCredE, 3);
                                            var tcF = Math.Round(DebitF / SYSDebF, 3);

                                            var montoparcialaTCE = DebitF / tcE;
                                            diferenciaMS = montoparcialaTCE - SYSDebF;
                                        }
                                        else
                                            diferenciaMS = SYSCredE - SYSDebF;
                                    }
                                }
                                else if (Operacion.Moneda == Constant.MONEDA_USD)
                                {
                                    if (CreditE != DebitF)
                                    {
                                        if (FCCreditE != FCDebitF)
                                        {
                                            var tcE = CreditE / FCCreditE;
                                            var tcF = DebitF / FCDebitF;

                                            var montoparcialaTCE = FCDebitF * tcE;
                                            diferencia = montoparcialaTCE - DebitF;
                                        }

                                        else
                                        {
                                            //diferenciaMS = SYSDebE - SYSCredF;
                                            diferencia = CreditE - DebitF;
                                        }
                                    }
                                }
                                bool tipocambiomenor = false;
                                if (diferencia < 0 || diferenciaMS < 0)
                                    tipocambiomenor = true;

                                if (diferencia != 0 || diferenciaMS != 0)
                                {

                                    var mListItems = FacturaNotaCreditoDAO.obtenerItemsFacturadas(MainProcess.mConn.urlGetSelectItemsFact + "?database=" + sociedad.base_datos + "&docEntry=" + docEntryEntrada + "&transId=" + transIdEntrada);

                                    JournalEntriesBean objasientoTC = null;
                                    JournalEntriesBean asientodiferenciaTC = AsientoDIFERENCIATC(sociedad, ShortNameF, AccountF, Math.Abs(diferenciaMS), Math.Abs(diferencia), Operacion.Moneda, tipocambiomenor, mListItems);
                                    objasientoTC = JournalEntriesDAO.ArmarAsientoTC(asientodiferenciaTC, sociedad, oper);
                                    if (objasientoTC != null && objasientoTC.JdtNum != 0)
                                    {
                                        estadofact = Constant.FAC_PROCESADO;
                                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asientoTC=" + objasientoTC.JdtNum + "&asiento=&recon=&estado=" + estadofact + "&code=" + oper);
                                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.AsientoProvision.JdtNum.ToString() + "&numrec=" + null + "&factura=" + factura.ToString());
                                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadofact + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=N");
                                    }
                                }
                                else
                                {
                                    estadofact = Constant.FAC_PROCESADO;
                                    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asientoTC=0&asiento=&recon=&estado=" + estadofact + "&code=" + oper);
                                    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.AsientoProvision.JdtNum.ToString() + "&numrec=" + null + "&factura=" + factura.ToString());
                                    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadofact + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=N");
                                }
                                //   

                                //FechaReversion = (DateTime)FechaFactura;
                                //FechaAsiento = DateTime.ParseExact(Operacion.AsientoProvision.ReferenceDate, "yyyy-MM-dd",
                                //                                    System.Globalization.CultureInfo.InvariantCulture);

                                ////valida nuevo estado
                                //if ((Operacion.Moneda == Constant.MONEDA_SOL && NuevoSaldoSOL > 0) || (Operacion.Moneda == Constant.MONEDA_USD && NuevoSaldoUSD > 0))
                                //{
                                //    estadooper = Constant.EST_FACT;
                                //    Operacion.DocumentoHistorico = null;
                                //}
                                //else
                                //{
                                //    estadooper = Constant.EST_REVE;
                                //    Operacion.DocumentoHistorico = FacturaNotaCreditoHistorico(sociedad, lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO && o.DocEntry != factura).ToList(), decimalessap, Operacion);
                                //    Operacion.AsientoReversionHistorico = AsientoRevConsolidado;
                                //    //if (Operacion.DocumentoHistorico.DocumentLines.Count() > 0)
                                //    //{
                                //    //    Operacion.AjusteDiferenciaCambio = ObtenerDiferenciaCambio(sociedad, Operacion);
                                //    //}
                                //}

                                ////PROCESO                                                            
                                //if (string.IsNullOrEmpty(IDAsientoReversion))
                                //{
                                //    if (estadooper == Constant.EST_FACT)
                                //    {
                                //        Operacion.AsientoReversion = JournalEntriesDAO.RegistrarAsientoRev(sociedad, MainProcess.mConn.urlServiceLayer, FechaReversion, Constant.PROC_REVERSION_PARCIAL, decimalessap, Operacion);
                                //    }
                                //    else if (estadooper == Constant.EST_REVE)
                                //    {
                                //        Operacion.AsientoReversion = JournalEntriesDAO.RegistrarAsientoRev(sociedad, MainProcess.mConn.urlServiceLayer, FechaReversion, Constant.PROC_REVERSION_SALDO_PENDIENTE, decimalessap, Operacion);
                                //    }
                                //}
                                //else
                                //{
                                //    Operacion.AsientoReversion = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, IDAsientoReversion);
                                //}


                                //if (Operacion.AsientoReversion != null)
                                //{
                                //    if (Operacion.AsientoReversion.JdtNum != 0)
                                //    {
                                //        //FECHAS                                    
                                //        Operacion.FechaReconciliacion = FechaAsiento > FechaReversion ? FechaAsiento : FechaReversion;

                                //        string numcon = InternalReconciliationsDAO.RegistrarReconciliacion(sociedad, MainProcess.mConn.urlServiceLayer, Operacion);
                                //        if (numcon != "")
                                //        {
                                //            estadofact = Constant.FAC_PROCESADO;
                                //        }
                                //        else
                                //        {
                                //            estadofact = Constant.FAC_PENDIENTE;
                                //            procesar = false;
                                //        }
                                //        estadofact = Constant.FAC_PROCESADO;
                                //        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asiento=&recon=&estado=" + estadofact + "&code=" + oper);

                                //        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.AsientoReversion.JdtNum.ToString() + "&numrec=" + numcon + "&factura=" + factura.ToString());
                                //    }
                                //    else
                                //    {
                                //        procesar = false;
                                //    }
                                //}
                                //else
                                //{
                                //    procesar = false;
                                //}

                                //if (!procesar)
                                //{
                                //    estadooper = Constant.EST_FACT;
                                //}
                            }

                            //ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=N");
                            //if (estadooper == Constant.EST_REVE)
                            //{
                            //    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + oper + "&error=" + "");
                            //}
                        }
                        //else
                        //{
                        //    estadooper = Constant.EST_REVE;
                        //    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=Y&reprovisionar=N");
                        //    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + oper + "&error=" + "");
                        //}
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                res = false;
                MainProcess.log.Error("FacturaNotaCreditoDAO > ActualizarOperacionesFacturadas() > " + ex.Message);
            }

            return res;
        }

        public static bool ProcesarOperacionesFacturadas(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstOperFacturadas, AdministrationBean decimalessap)
        {
            var res = true;

            try
            {
                OperacionProvisionICBean Operacion = new OperacionProvisionICBean();
                List<FacturaNotaCreditoBean> lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();
                List<FacturaNotaCreditoBean> lstFacturasxDocumentoPreProvision = new List<FacturaNotaCreditoBean>();

                foreach (string oper in lstOperFacturadas.Select(o => o.Code).Distinct())
                {
                    bool procesar = true;
                    string estadooper = Constant.EST_PROC;
                    string estadofact = string.Empty;
                    decimal MAcumFacturaSOL = 0;
                    decimal MAcumFacturaUSD = 0;
                    decimal IGVAcumFacturaSOL = 0;
                    decimal IGVAcumFacturaUSD = 0;
                    decimal NuevoSaldoSOL = 0;
                    decimal NuevoSaldoUSD = 0;
                    decimal diferenciadecimal = 0.5M;
                    string nservicio = string.Empty;
                    //bool incluyeIGV = true;                    
                    procesar = true;

                    Operacion = new OperacionProvisionICBean();
                    Operacion.Code = oper;

                    estadooper = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_ESTAD).FirstOrDefault();
                    Operacion.SocioNegocio = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_CCLPR).FirstOrDefault();
                    Operacion.IDDocumentoOrigen = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NUMOP).FirstOrDefault();
                    Operacion.IDAsientoProvision = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NASIE).FirstOrDefault();
                    string campoincigv = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_INCIGV).FirstOrDefault();

                    Operacion.TipoOperacion = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_PROIC).FirstOrDefault();
                    Operacion.TipoDocumento = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TDOCU).FirstOrDefault();
                    Operacion.Moneda = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_MONED).FirstOrDefault();
                    Operacion.TipoCambio = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TPCAM).FirstOrDefault();
                    Operacion.FacturaHistorica = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_FACHIS).FirstOrDefault();
                    Operacion.IncluyeIGV = Comunes.ValidaIncluyeIGV(campoincigv, Operacion.TipoDocumento);

                    Operacion.AsientoProvision = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDAsientoProvision);
                    if (Operacion.AsientoProvision != null)
                    {
                        bool estadoAsientoProv = AsientoDAO.ValidaAsientoActivo(sociedad, Operacion.AsientoProvision.JdtNum.ToString());

                        if (estadoAsientoProv)
                        {
                            decimal DocTotalSol = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Debit + x.Credit);
                            decimal DocTotalUSD = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCDebit + x.FCCredit);
                            decimal IGVSol = 0;
                            decimal IGVUSD = 0;

                            if (Operacion.IncluyeIGV)
                            {
                                IGVSol = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Debit + x.Credit);
                                IGVUSD = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.FCDebit + x.FCCredit);
                            }

                            //TipoCambio
                            if (Operacion.TipoCambio == 0)
                            {
                                if (Operacion.Moneda == Constant.MONEDA_USD)
                                {
                                    Operacion.TipoCambio = Math.Round(DocTotalSol / DocTotalUSD, decimalessap.RateDec);
                                }
                                else
                                {
                                    Operacion.TipoCambio = TipoCambioDAO.obtenerTipoCambio(sociedad, Operacion.Code, Operacion.Moneda);
                                }
                            }

                            foreach (int factura in lstOperFacturadas.Where(o => o.Code == oper && o.R_Reconciliacion == "").Select(o => o.DocEntry).Distinct())
                            {
                                DateTime FechaReversion = DateTime.Now;
                                DateTime FechaAsiento = DateTime.Now;
                                decimal DocTotal_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotal_FAC);
                                decimal DocTotalFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotalFC_FAC);
                                decimal VatSum_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSum_FAC);
                                decimal VatSumFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSumFC_FAC);
                                DateTime? FechaFactura = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DocDate).FirstOrDefault();
                                string IDAsientoReversion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.R_Asiento).FirstOrDefault();

                                estadofact = Constant.FAC_PENDIENTE;
                                lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();

                                //DOCUMENTOS PREVIOS
                                //Documento Pago
                                Operacion.DocumentoPago = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, factura.ToString(), "F", decimalessap, Operacion);

                                //factura por documento
                                lstFacturasxDocumento = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, false);

                                lstFacturasxDocumentoPreProvision = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, true);

                                //Asiento Reversion Consolidado Historico
                                JournalEntriesBean AsientoRevConsolidado = AsientoReversionConsolidado(sociedad, lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).ToList(), Operacion);

                                //docuemnto Origen
                                Operacion.DocumentoOrigen = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDDocumentoOrigen, "T", decimalessap, Operacion);

                                //SALDO HISTORICO                                
                                MAcumFacturaSOL = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Credit + x.Debit);
                                MAcumFacturaUSD = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCCredit + x.FCDebit);

                                NuevoSaldoSOL = Math.Round(DocTotalSol - MAcumFacturaSOL, decimalessap.PriceDec);
                                NuevoSaldoUSD = Math.Round(DocTotalUSD - MAcumFacturaUSD, decimalessap.PriceDec);

                                if (Operacion.IncluyeIGV)
                                {
                                    IGVAcumFacturaSOL = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Credit + x.Debit);
                                    IGVAcumFacturaUSD = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.FCCredit + x.FCDebit);

                                    NuevoSaldoSOL = Math.Round(NuevoSaldoSOL - (DocTotal_FAC + VatSum_FAC), decimalessap.PriceDec);
                                    NuevoSaldoUSD = Math.Round(NuevoSaldoUSD - (DocTotalFC_FAC + VatSumFC_FAC), decimalessap.PriceDec);
                                }
                                else
                                {
                                    NuevoSaldoSOL = Math.Round(NuevoSaldoSOL - (DocTotal_FAC), decimalessap.PriceDec);
                                    NuevoSaldoUSD = Math.Round(NuevoSaldoUSD - (DocTotalFC_FAC), decimalessap.PriceDec);
                                }

                                //valida diferencia de decimales
                                if (Operacion.Moneda == Constant.MONEDA_SOL)
                                {
                                    if (Math.Abs(NuevoSaldoSOL) > 0 && Math.Abs(NuevoSaldoSOL) <= diferenciadecimal)
                                    {
                                        Operacion.diferenciadecimal_sol = true;
                                        Operacion.ajustediferenciadecimal = (Decimal)NuevoSaldoSOL;

                                        NuevoSaldoSOL = 0;
                                        AplicarAjusteDecimalOperacion(Operacion);
                                    }
                                }
                                else if (Operacion.Moneda == Constant.MONEDA_USD)
                                {
                                    if (Math.Abs(NuevoSaldoUSD) > 0 && Math.Abs(NuevoSaldoUSD) <= diferenciadecimal)
                                    {
                                        Operacion.diferenciadecimal_usd = true;
                                        Operacion.ajustediferenciadecimal = (Decimal)NuevoSaldoSOL;

                                        NuevoSaldoUSD = 0;
                                        AplicarAjusteDecimalOperacion(Operacion);
                                    }
                                }

                                FechaReversion = (DateTime)FechaFactura;
                                FechaAsiento = DateTime.ParseExact(Operacion.AsientoProvision.ReferenceDate, "yyyy-MM-dd",
                                                                    System.Globalization.CultureInfo.InvariantCulture);

                                //valida nuevo estado
                                if ((Operacion.Moneda == Constant.MONEDA_SOL && NuevoSaldoSOL > 0) || (Operacion.Moneda == Constant.MONEDA_USD && NuevoSaldoUSD > 0))
                                {
                                    estadooper = Constant.EST_FACT;
                                    Operacion.DocumentoHistorico = null;
                                }
                                else
                                {
                                    estadooper = Constant.EST_REVE;
                                    Operacion.DocumentoHistorico = FacturaNotaCreditoHistorico(sociedad, lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO && o.DocEntry != factura).ToList(), decimalessap, Operacion);
                                    Operacion.AsientoReversionHistorico = AsientoRevConsolidado;
                                    //if (Operacion.DocumentoHistorico.DocumentLines.Count() > 0)
                                    //{
                                    //    Operacion.AjusteDiferenciaCambio = ObtenerDiferenciaCambio(sociedad, Operacion);
                                    //}
                                }

                                //PROCESO                                                            
                                if (string.IsNullOrEmpty(IDAsientoReversion))
                                {
                                    if (estadooper == Constant.EST_FACT)
                                    {
                                        Operacion.AsientoReversion = JournalEntriesDAO.RegistrarAsientoRev(sociedad, MainProcess.mConn.urlServiceLayer, FechaReversion, Constant.PROC_REVERSION_PARCIAL, decimalessap, Operacion);
                                    }
                                    else if (estadooper == Constant.EST_REVE)
                                    {
                                        Operacion.AsientoReversion = JournalEntriesDAO.RegistrarAsientoRev(sociedad, MainProcess.mConn.urlServiceLayer, FechaReversion, Constant.PROC_REVERSION_SALDO_PENDIENTE, decimalessap, Operacion);
                                    }
                                }
                                else
                                {
                                    Operacion.AsientoReversion = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, IDAsientoReversion);
                                }

                                if (Operacion.AsientoReversion != null)
                                {
                                    if (Operacion.AsientoReversion.JdtNum != 0)
                                    {
                                        //FECHAS                                    
                                        Operacion.FechaReconciliacion = FechaAsiento > FechaReversion ? FechaAsiento : FechaReversion;

                                        string numcon = InternalReconciliationsDAO.RegistrarReconciliacion(sociedad, MainProcess.mConn.urlServiceLayer, Operacion);
                                        if (numcon != "")
                                        {
                                            estadofact = Constant.FAC_PROCESADO;
                                        }
                                        else
                                        {
                                            estadofact = Constant.FAC_PENDIENTE;
                                            procesar = false;
                                        }

                                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asientoTC=0&asiento=&recon=&estado=" + estadofact + "&code=" + oper);

                                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.AsientoReversion.JdtNum.ToString() + "&numrec=" + numcon + "&factura=" + factura.ToString());
                                    }
                                    else
                                    {
                                        procesar = false;
                                    }
                                }
                                else
                                {
                                    procesar = false;
                                }

                                if (!procesar)
                                {
                                    estadooper = Constant.EST_FACT;
                                }
                            }

                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=N");
                            if (estadooper == Constant.EST_REVE)
                            {
                                ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + oper + "&error=" + "");
                            }
                        }
                        else
                        {
                            estadooper = Constant.EST_REVE;
                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=Y&reprovisionar=N");
                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + oper + "&error=" + "");
                        }
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                res = false;
                MainProcess.log.Error("FacturaNotaCreditoDAO > ActualizarOperacionesFacturadas() > " + ex.Message);
            }

            return res;
        }

        public static bool ProcesarOperacionesxDocumentoOrigen(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstOperFacturadas, AdministrationBean decimalessap, string vencido, AddOnConfigBean addonconfig)
        {
            var res = true;

            try
            {

                foreach (string oper in lstOperFacturadas.Select(o => o.Code).Distinct())
                {
                    bool procesar = true;
                    string estadooper = Constant.EST_PROC;
                    string procesorev = string.Empty;
                    string estadofact = string.Empty;
                    decimal MAcumFacturaSOL = 0;
                    decimal MAcumFacturaUSD = 0;
                    //decimal IGVAcumFacturaSOL = 0;
                    //decimal IGVAcumFacturaUSD = 0;
                    decimal NuevoSaldoSOL = 0;
                    decimal NuevoSaldoUSD = 0;
                    string nservicio = string.Empty;
                    //decimal diferenciadecimal = 0.3M;
                    string U_MSSIC_INCIGV = string.Empty;
                    string reprovisionar = vencido;

                    procesar = true;
                    //string Servicio = string.Empty;

                    OperacionProvisionICBean Operacion = new OperacionProvisionICBean();
                    List<FacturaNotaCreditoBean> lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();

                    reprovisionar = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_REPROV).FirstOrDefault();
                    Operacion.IDAsientoProvision = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NASIE).FirstOrDefault();
                    Operacion.IDAsientoReversion = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NASIER).FirstOrDefault();
                    //string numoper = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NUMOP).FirstOrDefault();
                    estadooper = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_ESTAD).FirstOrDefault();
                    U_MSSIC_INCIGV = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_INCIGV).FirstOrDefault();

                    Operacion.Code = oper;
                    Operacion.SocioNegocio = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_CCLPR).FirstOrDefault();
                    Operacion.TipoOperacion = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_PROIC).FirstOrDefault();
                    Operacion.TipoDocumento = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TDOCU).FirstOrDefault();
                    Operacion.Moneda = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_MONED).FirstOrDefault();
                    Operacion.TipoCambio = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TPCAM).FirstOrDefault();
                    Operacion.IDDocumentoOrigen = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NUMOP).FirstOrDefault();
                    Operacion.FacturaHistorica = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_FACHIS).FirstOrDefault();

                    //servicio documento
                    //Servicio = SeleccionarServicio(Operacion.TipoDocumento, "T");
                    Operacion.IncluyeIGV = Comunes.ValidaIncluyeIGV(U_MSSIC_INCIGV, Operacion.TipoDocumento);

                    //factura por documento
                    lstFacturasxDocumento = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, false);

                    Operacion.AsientoProvision = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDAsientoProvision);
                    if (Operacion.AsientoProvision != null)
                    {
                        bool estadoAsientoProv = AsientoDAO.ValidaAsientoActivo(sociedad, Operacion.AsientoProvision.JdtNum.ToString());

                        if (estadoAsientoProv)
                        {
                            decimal DocTotalSol = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Debit + x.Credit);
                            decimal DocTotalUSD = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCDebit + x.FCCredit);
                            decimal IGVSol = 0;
                            decimal IGVUSD = 0;

                            if (Operacion.IncluyeIGV)
                            {
                                IGVSol = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Debit + x.Credit);
                                IGVUSD = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.FCDebit + x.FCCredit);
                            }

                            //TipoCambio
                            if (Operacion.TipoCambio == 0)
                            {
                                if (Operacion.Moneda == Constant.MONEDA_USD)
                                {
                                    Operacion.TipoCambio = Math.Round(DocTotalSol / DocTotalUSD, decimalessap.RateDec);
                                }
                                else
                                {
                                    Operacion.TipoCambio = TipoCambioDAO.obtenerTipoCambio(sociedad, Operacion.Code, Operacion.Moneda);
                                }
                            }

                            //Validar existe Facturas no reconciliadas
                            foreach (int factura in lstOperFacturadas.Where(o => o.Code == oper && o.R_Reconciliacion == "").Select(o => o.DocEntry).Distinct())
                            {
                                bool cancelasiento = false;
                                string IDAsientoReversion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.R_Asiento).FirstOrDefault();
                                //Cancelar asiento reversion
                                if (!string.IsNullOrEmpty(IDAsientoReversion))
                                {
                                    cancelasiento = JournalEntriesDAO.CancelarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, IDAsientoReversion, oper);
                                    //item.U_MSS_IC_NASIER = cancelrecon ? "" : item.U_MSS_IC_NASIER;

                                    if (cancelasiento)
                                    {
                                        estadofact = Constant.FAC_CANCELADO;
                                    }
                                    else
                                    {
                                        estadofact = Constant.FAC_PROCESADO;
                                    }

                                    //actualizar factura
                                    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asientoTC=0&asiento=&recon=&estado=" + estadofact + "&code=" + oper);

                                    //actualiza asiento
                                    //ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + IDAsientoReversion + "&numrec=" + IDReconciliacion + "&factura=" + factura.ToString());

                                }
                            }


                            //Validar Saldo Pendiente Reversion
                            //    foreach (int factura in lstOperFacturadas.Where(o => o.Code == oper && o.R_Reconciliacion == "").Select(o => o.DocEntry).Distinct())
                            //{
                            DateTime FechaReversion = DateTime.Now;
                            DateTime FechaAsiento = DateTime.Now;
                            //decimal DocTotal_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotal_FAC);
                            //decimal DocTotalFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotalFC_FAC);
                            //decimal VatSum_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSum_FAC);
                            //decimal VatSumFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSumFC_FAC);
                            //DateTime? FechaFactura = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DocDate).FirstOrDefault();
                            //string IDAsientoReversion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.R_Asiento).FirstOrDefault();

                            estadofact = Constant.FAC_PENDIENTE;
                            lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();

                            //DOCUMENTOS PREVIOS
                            //Documento Pago
                            //Operacion.DocumentoPago = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, factura.ToString(), "F", decimalessap, Operacion);

                            //factura por documento
                            lstFacturasxDocumento = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, false);

                            //lstFacturasxDocumentoPreProvision = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, true);

                            //Asiento Reversion Consolidado Historico
                            JournalEntriesBean AsientoRevConsolidado = AsientoReversionConsolidado(sociedad, lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).ToList(), Operacion);

                            //docuemnto Origen
                            Operacion.DocumentoOrigen = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDDocumentoOrigen, "T", decimalessap, Operacion);

                            //SALDO HISTORICO                                
                            MAcumFacturaSOL = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Credit + x.Debit);
                            MAcumFacturaUSD = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCCredit + x.FCDebit);

                            NuevoSaldoSOL = Math.Round(DocTotalSol - MAcumFacturaSOL, decimalessap.PriceDec);
                            NuevoSaldoUSD = Math.Round(DocTotalUSD - MAcumFacturaUSD, decimalessap.PriceDec);

                            //if (Operacion.IncluyeIGV)
                            //{
                            //    IGVAcumFacturaSOL = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Credit + x.Debit);
                            //    IGVAcumFacturaUSD = AsientoRevConsolidado.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.FCCredit + x.FCDebit);

                            //    NuevoSaldoSOL = Math.Round(NuevoSaldoSOL - (DocTotal_FAC + VatSum_FAC), decimalessap.PriceDec);
                            //    NuevoSaldoUSD = Math.Round(NuevoSaldoUSD - (DocTotalFC_FAC + VatSumFC_FAC), decimalessap.PriceDec);
                            //}
                            //else
                            //{                                    
                            //    NuevoSaldoSOL = Math.Round(NuevoSaldoSOL - (DocTotal_FAC), decimalessap.PriceDec);
                            //    NuevoSaldoUSD = Math.Round(NuevoSaldoUSD - (DocTotalFC_FAC), decimalessap.PriceDec);
                            //}

                            //valida diferencia de decimales
                            //if (Operacion.Moneda == Constant.MONEDA_SOL)
                            //{
                            //    if (Math.Abs(NuevoSaldoSOL) > 0 && Math.Abs(NuevoSaldoSOL) <= diferenciadecimal)
                            //    {
                            //        Operacion.diferenciadecimal_sol = true;
                            //        Operacion.ajustediferenciadecimal = (Decimal)NuevoSaldoSOL;

                            //        NuevoSaldoSOL = 0;
                            //        AplicarAjusteDecimalOperacion(Operacion);
                            //    }
                            //}
                            //else if (Operacion.Moneda == Constant.MONEDA_USD)
                            //{
                            //    if (Math.Abs(NuevoSaldoUSD) > 0 && Math.Abs(NuevoSaldoUSD) <= diferenciadecimal)
                            //    {
                            //        Operacion.diferenciadecimal_usd = true;
                            //        Operacion.ajustediferenciadecimal = (Decimal)NuevoSaldoSOL;

                            //        NuevoSaldoUSD = 0;
                            //        AplicarAjusteDecimalOperacion(Operacion);
                            //    }
                            //}

                            if ((Operacion.Moneda == Constant.MONEDA_SOL && NuevoSaldoSOL > 0) || (Operacion.Moneda == Constant.MONEDA_USD && NuevoSaldoUSD > 0))
                            {
                                NuevoSaldoSOL = 0;
                                NuevoSaldoUSD = 0;

                                //Fecha Reversion
                                FechaAsiento = DateTime.ParseExact(Operacion.AsientoProvision.ReferenceDate, "yyyy-MM-dd",
                                                                    System.Globalization.CultureInfo.InvariantCulture);
                                if (vencido == "Y")
                                {
                                    FechaReversion = FechaAsiento.AddDays(addonconfig.U_MSSIC_DIAVEN);
                                }
                                else
                                {
                                    //FechaReversion = (DateTime)FechaFactura;
                                    DateTime? fechacancelado = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_FECAN).FirstOrDefault();
                                    if (fechacancelado != null)
                                    {
                                        FechaReversion = (DateTime)fechacancelado;
                                    }
                                }

                                decimal TipoCambioFecha = TipoCambioDAO.obtenerTipoCambioxFecha(sociedad, FechaReversion.ToString("yyyyMMdd"));
                                if (TipoCambioFecha != 0)
                                {
                                    //valida nuevo estado
                                    //if ((Operacion.Moneda == Constant.MONEDA_SOL && NuevoSaldoSOL > 0) || (Operacion.Moneda == Constant.MONEDA_USD && NuevoSaldoUSD > 0))
                                    //{
                                    //    estadooper = Constant.EST_FACT;
                                    //    Operacion.DocumentoHistorico = null;
                                    //    continue;
                                    //}
                                    //else
                                    //{
                                    //estadooper = Constant.EST_REVE;
                                    Operacion.DocumentoHistorico = null;// FacturaNotaCreditoHistorico(sociedad, lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).ToList(), decimalessap, Operacion);
                                    Operacion.AsientoReversionHistorico = AsientoRevConsolidado;
                                    //}

                                    //PROCESO                                                            
                                    if (string.IsNullOrEmpty(Operacion.IDAsientoReversion))
                                    {
                                        Operacion.AsientoReversion = JournalEntriesDAO.RegistrarAsientoRev(sociedad, MainProcess.mConn.urlServiceLayer, FechaReversion, Constant.PROC_REVERSION_SALDO_PENDIENTE, decimalessap, Operacion);
                                    }
                                    else
                                    {
                                        Operacion.AsientoReversion = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDAsientoReversion);
                                    }

                                    if (Operacion.AsientoReversion != null)
                                    {
                                        if (Operacion.AsientoReversion.JdtNum != 0)
                                        {
                                            //FECHAS                                    
                                            Operacion.FechaReconciliacion = FechaAsiento > FechaReversion ? FechaAsiento : FechaReversion;

                                            string numcon = InternalReconciliationsDAO.RegistrarReconciliacion(sociedad, MainProcess.mConn.urlServiceLayer, Operacion);
                                            if (numcon != "")
                                            {
                                                //estadofact = Constant.FAC_PROCESADO;
                                                estadooper = Constant.EST_REVE;
                                            }
                                            else
                                            {
                                                //estadofact = estadooper;
                                                procesar = false;
                                            }

                                            //ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asiento=&recon=&estado=" + estadofact + "&code=" + oper);

                                            //ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.AsientoReversion.JdtNum.ToString() + "&numrec=" + numcon + "&factura=" + factura.ToString());
                                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.AsientoReversion.JdtNum.ToString() + "&numrec=" + numcon + "&vencido=" + vencido + "&estado=" + estadooper + "&asientocancel=N&reprovisionar=" + reprovisionar);
                                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + oper + "&error=" + "");
                                        }
                                        else
                                        {
                                            estadooper = Constant.EST_FACT;
                                            procesar = false;
                                        }
                                    }
                                    else
                                    {
                                        estadooper = Constant.EST_FACT;
                                        procesar = false;
                                    }

                                    if (!procesar)
                                    {
                                        estadooper = Constant.EST_FACT;
                                    }
                                }
                                else
                                {
                                    estadooper = Constant.EST_FACT;
                                    MainProcess.log.Error(string.Format("FacturaNotaCreditoDAO > ProcesarOperacionesxDocumentoOrigen() > Oper:{0} Error:{1} {2}", Operacion.Code, "No se detecto el tipo de cambio para la fecha del asiento de reversión", FechaReversion.ToString("yyyyMMdd")));
                                    procesar = false;
                                }
                            }
                            else
                            {
                                estadooper = Constant.EST_REVE;
                                ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.IDAsientoReversion + "&numrec=&vencido=Y" + "&estado=" + estadooper + "&asientocancel=Y&reprovisionar=" + reprovisionar);
                                ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + oper + "&error=" + "");
                            }
                            //}

                            //ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=N");
                            //ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=" + vencido + "&asientocancel=N&reprovisionar=" + reprovisionar);
                        }
                        else
                        {
                            estadooper = Constant.EST_REVE;
                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsientoRev + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.IDAsientoReversion + "&numrec=&vencido=Y" + "&estado=" + estadooper + "&asientocancel=Y&reprovisionar=" + reprovisionar);
                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + oper + "&error=" + "");
                        }
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                res = false;
                MainProcess.log.Error("FacturaNotaCreditoDAO > ProcesarOperacionesxDocumentoOrigen() > " + ex.Message);
            }

            return res;
        }

        public static bool ActualizarOperacionesFacturadas(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstOperFacturadas, AdministrationBean decimalessap)
        {
            var res = true;

            try
            {
                foreach (string oper in lstOperFacturadas.Select(o => o.Code).Distinct())
                {
                    bool procesar = true;
                    string estadooper = Constant.EST_PROC;
                    string estadofact = string.Empty;
                    decimal MAcumFacturaSOL = 0;
                    decimal MAcumFacturaUSD = 0;
                    decimal IGVAcumFacturaSOL = 0;
                    decimal IGVAcumFacturaUSD = 0;
                    decimal NuevoSaldoSOL = 0;
                    decimal NuevoSaldoUSD = 0;
                    string nservicio = string.Empty;
                    bool incluyeIGV = true;
                    procesar = true;

                    OperacionProvisionICBean Operacion = new OperacionProvisionICBean();
                    List<FacturaNotaCreditoBean> lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();

                    Operacion.IDAsientoProvision = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NASIE).FirstOrDefault();

                    Operacion.TipoOperacion = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_PROIC).FirstOrDefault();
                    Operacion.TipoDocumento = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TDOCU).FirstOrDefault();
                    Operacion.Moneda = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_MONED).FirstOrDefault();
                    Operacion.FacturaHistorica = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_FACHIS).FirstOrDefault();
                    string campoincigv = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_INCIGV).FirstOrDefault();

                    decimal DocTotalSol = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.DocTotal_OPE).FirstOrDefault();
                    decimal DocTotalUSD = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.DocTotalFC_OPE).FirstOrDefault();
                    decimal IGVSol = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.VatSum_OPE).FirstOrDefault();
                    decimal IGVUSD = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.VatSumFC_OPE).FirstOrDefault();

                    //servicio documento
                    string Servicio = SeleccionarServicio(Operacion.TipoDocumento, "F");
                    Operacion.IncluyeIGV = Comunes.ValidaIncluyeIGV(campoincigv, Operacion.TipoDocumento);

                    //factura por documento
                    lstFacturasxDocumento = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, false);

                    //SALDO HISTORICO
                    MAcumFacturaSOL = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.DocTotal_FAC);
                    MAcumFacturaUSD = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.DocTotalFC_FAC);
                    IGVAcumFacturaSOL = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.VatSum_FAC);
                    IGVAcumFacturaUSD = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.VatSumFC_FAC);

                    if (incluyeIGV)
                    {
                        NuevoSaldoSOL = Math.Round(DocTotalSol - (MAcumFacturaSOL + IGVAcumFacturaSOL), decimalessap.PriceDec);
                        NuevoSaldoUSD = Math.Round(DocTotalUSD - (MAcumFacturaUSD + IGVAcumFacturaUSD), decimalessap.PriceDec);
                    }
                    else
                    {
                        NuevoSaldoSOL = Math.Round((DocTotalSol - IGVSol) - (MAcumFacturaSOL), decimalessap.PriceDec);
                        NuevoSaldoUSD = Math.Round((DocTotalUSD - IGVUSD) - (MAcumFacturaUSD), decimalessap.PriceDec);
                    }

                    JournalEntriesBean AsientoProv = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.IDAsientoProvision);
                    if (AsientoProv != null)
                    {
                        foreach (int factura in lstOperFacturadas.Where(o => o.Code == oper && o.R_Reconciliacion == "").Select(o => o.DocEntry).Distinct())
                        {
                            decimal DocTotal_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotal_FAC);
                            decimal DocTotalFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotalFC_FAC);
                            decimal VatSum_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSum_FAC);
                            decimal VatSumFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSumFC_FAC);

                            estadofact = Constant.FAC_PROCESADO;

                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asientoTC=0&asiento=&recon=&estado=" + estadofact + "&code=" + oper);

                            if (procesar)
                            {
                                if (incluyeIGV)
                                {
                                    NuevoSaldoSOL = Math.Round(NuevoSaldoSOL - (DocTotal_FAC + VatSum_FAC), decimalessap.PriceDec);
                                    NuevoSaldoUSD = Math.Round(NuevoSaldoUSD - (DocTotalFC_FAC + VatSumFC_FAC), decimalessap.PriceDec);
                                }
                                else
                                {
                                    NuevoSaldoSOL = Math.Round(NuevoSaldoSOL - (DocTotal_FAC), decimalessap.PriceDec);
                                    NuevoSaldoUSD = Math.Round(NuevoSaldoUSD - (DocTotalFC_FAC), decimalessap.PriceDec);
                                }
                            }

                            ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + Operacion.IDAsientoProvision.ToString() + "&numrec=" + null + "&factura=" + factura.ToString());
                        }

                        estadooper = Constant.EST_FACT;

                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=N");
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                res = false;
                MainProcess.log.Error("FacturaNotaCreditoDAO > ActualizarOperacionesFacturadas() > " + ex.Message);
            }

            return res;
        }

        public static bool ActualizarFacturasCanceladas(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstOperFacturadas, AdministrationBean decimalessap)
        {
            var res = true;

            try
            {
                foreach (string oper in lstOperFacturadas.Select(o => o.Code).Distinct())
                {
                    bool cancelasiento = true;
                    bool cancelrecon = true;
                    string estadooper = Constant.EST_PROC;
                    string estadofact = string.Empty;
                    decimal MAcumFacturaSOL = 0;
                    decimal MAcumFacturaUSD = 0;
                    decimal IGVAcumFacturaSOL = 0;
                    decimal IGVAcumFacturaUSD = 0;
                    decimal NuevoSaldoSOL = 0;
                    decimal NuevoSaldoUSD = 0;
                    string nservicio = string.Empty;
                    bool incluyeIGV = true;

                    OperacionProvisionICBean Operacion = new OperacionProvisionICBean();
                    List<FacturaNotaCreditoBean> lstFacturasxDocumento = new List<FacturaNotaCreditoBean>();

                    Operacion.IDAsientoProvision = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_NASIE).FirstOrDefault();
                    Operacion.TipoOperacion = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_PROIC).FirstOrDefault();
                    Operacion.TipoDocumento = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_TDOCU).FirstOrDefault();
                    Operacion.Moneda = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_MONED).FirstOrDefault();
                    Operacion.FacturaHistorica = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_FACHIS).FirstOrDefault();
                    string oper_incluyeigv = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.U_MSSIC_INCIGV).FirstOrDefault();

                    decimal DocTotalSol = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.DocTotal_OPE).FirstOrDefault();
                    decimal DocTotalUSD = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.DocTotalFC_OPE).FirstOrDefault();
                    decimal IGVSol = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.VatSum_OPE).FirstOrDefault();
                    decimal IGVUSD = lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.VatSumFC_OPE).FirstOrDefault();

                    //servicio documento
                    //string Servicio = SeleccionarServicio(tdoc, "F");
                    Operacion.IncluyeIGV = Comunes.ValidaIncluyeIGV(oper_incluyeigv, Operacion.TipoDocumento);

                    //factura por documento
                    lstFacturasxDocumento = ValidarFacturasHistoricas(sociedad.base_datos, oper, Operacion.TipoDocumento, false);

                    //SALDO HISTORICO
                    MAcumFacturaSOL = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.DocTotal_FAC);
                    MAcumFacturaUSD = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.DocTotalFC_FAC);
                    IGVAcumFacturaSOL = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.VatSum_FAC);
                    IGVAcumFacturaUSD = lstFacturasxDocumento.Where(o => o.U_MSS_IC_ESTADO == Constant.FAC_PROCESADO).Sum(o => o.VatSumFC_FAC);

                    if (incluyeIGV)
                    {
                        NuevoSaldoSOL = Math.Round(DocTotalSol - (MAcumFacturaSOL + IGVAcumFacturaSOL), decimalessap.PriceDec);
                        NuevoSaldoUSD = Math.Round(DocTotalUSD - (MAcumFacturaUSD + IGVAcumFacturaUSD), decimalessap.PriceDec);
                    }
                    else
                    {
                        NuevoSaldoSOL = Math.Round((DocTotalSol - IGVSol) - (MAcumFacturaSOL), decimalessap.PriceDec);
                        NuevoSaldoUSD = Math.Round((DocTotalUSD - IGVUSD) - (MAcumFacturaUSD), decimalessap.PriceDec);
                    }

                    //foreach (FacturaNotaCreditoBean item in lstOperFacturadas.Where(o => o.Code == oper).ToList())
                    foreach (int factura in lstOperFacturadas.Where(o => o.Code == oper).Select(o => o.DocEntry).Distinct())
                    {
                        DateTime fechareversion = DateTime.Now;
                        decimal DocTotal_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotal_FAC);
                        decimal DocTotalFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.DocTotalFC_FAC);
                        decimal VatSum_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSum_FAC);
                        decimal VatSumFC_FAC = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Sum(o => o.VatSumFC_FAC);
                        DateTime? FechaFactura = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.DocDate).FirstOrDefault();
                        string IDAsientoReversion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.R_Asiento).FirstOrDefault();
                        if (IDAsientoReversion == "")
                        {
                            IDAsientoReversion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSS_IC_NASIER).FirstOrDefault();
                        }

                        string IDReconciliacion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.R_Reconciliacion).FirstOrDefault();
                        if (IDReconciliacion == "")
                        {
                            IDReconciliacion = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSS_IC_NRECOM).FirstOrDefault();
                        }
                        string EstadoOper = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSSIC_ESTAD).FirstOrDefault();
                        string EstadoFactura = lstOperFacturadas.Where(o => o.Code == oper && o.DocEntry == factura).Select(o => o.U_MSS_IC_ESTADO).FirstOrDefault();

                        //PurchaseInvoicesBean DocumentoPago = BuscarDocumentoPago(sociedad, MainProcess.mConn.urlServiceLayer, item.DocEntry.ToString(), Servicio);

                        if (!string.IsNullOrEmpty(IDReconciliacion))
                        {
                            cancelrecon = InternalReconciliationsDAO.CancelarReconciliacion(sociedad, MainProcess.mConn.urlServiceLayer, IDReconciliacion, oper);
                            //item.U_MSS_IC_NRECOM = cancelasiento ? "" : item.U_MSS_IC_NRECOM;
                        }

                        if (!string.IsNullOrEmpty(IDAsientoReversion))
                        {
                            cancelasiento = JournalEntriesDAO.CancelarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, IDAsientoReversion, oper);
                            //item.U_MSS_IC_NASIER = cancelrecon ? "" : item.U_MSS_IC_NASIER;
                        }

                        if (cancelasiento && cancelrecon)
                        {
                            estadofact = Constant.FAC_CANCELADO;


                            if (incluyeIGV)
                            {
                                NuevoSaldoSOL = Math.Round(NuevoSaldoSOL + (DocTotal_FAC + VatSum_FAC), decimalessap.PriceDec);
                                NuevoSaldoUSD = Math.Round(NuevoSaldoUSD + (DocTotalFC_FAC + VatSumFC_FAC), decimalessap.PriceDec);
                            }
                            else
                            {
                                NuevoSaldoSOL = Math.Round(NuevoSaldoSOL + (VatSum_FAC), decimalessap.PriceDec);
                                NuevoSaldoUSD = Math.Round(NuevoSaldoUSD + (VatSumFC_FAC), decimalessap.PriceDec);
                            }

                            estadooper = Constant.EST_FACT;

                        }
                        else
                        {
                            estadofact = EstadoFactura;
                            estadooper = EstadoOper;
                        }

                        //actualizar factura
                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&docentry=" + factura.ToString() + "&asientoTC=0&asiento=&recon=&estado=" + estadofact + "&code=" + oper);

                        //actualiza asiento
                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + oper + "&asientorev=" + IDAsientoReversion + "&numrec=" + IDReconciliacion + "&factura=" + factura.ToString());

                        //actualiza operacion
                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + Operacion.TipoDocumento + "&code=" + oper + "&saldosol=" + NuevoSaldoSOL + "&saldousd=" + NuevoSaldoUSD + "&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=N");

                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                res = false;
                MainProcess.log.Error("FacturaNotaCreditoDAO > ActualizarOperacionesFacturadas() > " + ex.Message);
            }

            return res;
        }

        public static bool ActualizarOperacionIC(string url)
        {
            var res = true;

            try
            {
                IRestResponse response = makeRequest(url, Method.GET, null, null, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (!response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        res = false;
                        string messageError = response.Content.ToString();
                        MainProcess.log.Error("ActualizarOperacionesFacturadas() > " + response.Content);
                    }
                }
                else
                {
                    res = false;
                    MainProcess.log.Error("FacturaNotaCreditoDAO > ActualizarOperacionesFacturadas() > Error al ejecutar el servicio");
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FacturaNotaCreditoDAO > ActualizarOperacionesFacturadas() > " + ex.Message);
            }

            return res;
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

        public static PurchaseInvoicesBean EjecutarCancelacion(CompanyBean sociedad, string urlSL, string docentry, string servicio)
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

        private static Decimal ObtenerDiferenciaCambio(CompanyBean sociedad, OperacionProvisionICBean Operacion)
        {
            Decimal DiferenciaCambio = 0;
            try
            {
                List<AsientoDetalleBean> lstAsientoDetalle = new List<AsientoDetalleBean>();
                lstAsientoDetalle.AddRange(AsientoDetalleDAO.ListaAsientoDetalle(MainProcess.mConn.urlGetAsientoDetalle + "?database=" + sociedad.base_datos + "&nroasiento=" + Operacion.AsientoProvision.JdtNum));

                decimal MontoPendienteAsientoProv = lstAsientoDetalle.Where(o => o.Line_ID == 0).Sum(x => x.BalDueCred) + lstAsientoDetalle.Where(o => o.Line_ID == 0).Sum(x => x.BalDueDeb);
                decimal MontoPagoUltimaFactura = 0; // Operacion.DocumentoPago.DocTotal;

                if (Operacion.IncluyeIGV)
                {
                    MontoPagoUltimaFactura = Operacion.DocumentoPago.DocTotal;
                }
                else
                {
                    MontoPagoUltimaFactura = (Operacion.DocumentoPago.DocTotal - Operacion.DocumentoPago.VatSum);
                }

                DiferenciaCambio = MontoPendienteAsientoProv - MontoPagoUltimaFactura;
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ObtenerDiferenciaCambio > " + ex.Message);
            }

            return DiferenciaCambio;
        }

        private static PurchaseInvoicesBean FacturaNotaCreditoHistorico(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstFacturaNota, AdministrationBean decimalessap, OperacionProvisionICBean Operacion)
        {
            PurchaseInvoicesBean Historico = new PurchaseInvoicesBean();
            Historico.DocumentLines = new List<Documentline>();
            try
            {

                foreach (int DocEntry in lstFacturaNota.Select(o => o.DocEntry).Distinct())
                {
                    PurchaseInvoicesBean DocumentoPago = FormatearDocumentoxMoneda(sociedad, MainProcess.mConn.urlServiceLayer, DocEntry.ToString(), "F", decimalessap, Operacion);
                    if (DocumentoPago.DocEntry != 0)
                    {
                        Historico.DocTotal = Historico.DocTotal + DocumentoPago.DocTotal;
                        Historico.VatSum = Historico.VatSum + DocumentoPago.VatSum;

                        Historico.DocTotalFc = Historico.DocTotalFc + DocumentoPago.DocTotalFc;
                        Historico.DocTotalSys = Historico.DocTotalSys + DocumentoPago.DocTotalSys;

                        Historico.VatSumFc = Historico.VatSumFc + DocumentoPago.VatSumFc;
                        Historico.VatSumSys = Historico.VatSumSys + DocumentoPago.VatSumSys;

                        Historico.DocumentLines.AddRange(DocumentoPago.DocumentLines.Where(o => o.BaseEntry.ToString() == Operacion.IDDocumentoOrigen));
                    }
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FacturaNotaCreditoDAO > FacturaNotaCreditoHistorico() > " + ex.Message);
            }
            return Historico;
        }
        private static JournalEntriesBean AsientoDIFERENCIATC(CompanyBean sociedadsociedad, string ShortNameF, string AccountF, decimal diferenciaMS, decimal diferencia, string Moneda, bool tipocambiomenor, List<FacturaItemBean> mListItems)
        {
            JournalEntriesBean AsiRevCon = new JournalEntriesBean();
            AsiRevCon.JournalEntryLines = new List<Journalentryline>();
            try
            {

                int numlinea = 0;

                Journalentryline linea = new Journalentryline();

                foreach (var item in mListItems)
                {
                    linea = new Journalentryline();

                    linea.Line_ID = numlinea;

                    if (tipocambiomenor)
                    {
                        if (Moneda == Constant.MONEDA_SOL)
                        {
                            linea.AccountCode = item.Account;
                            linea.Credit = Math.Abs(Convert.ToDecimal(item.DifferenceME));
                            linea.CreditSys = Math.Round(diferenciaMS * Convert.ToDecimal(item.PercentageMN), 2);
                            //Math.Round(DocTotalSol / DocTotalUSD, decimalessap.RateDec);
                        }
                        else
                        {
                            linea.AccountCode = item.Account;
                            linea.Credit = Math.Abs(Convert.ToDecimal(item.DifferenceMN));
                            linea.CreditSys = Math.Round(diferenciaMS * Convert.ToDecimal(item.PercentageME), 2);
                        }
                    }

                    else
                    {
                        if (Moneda == Constant.MONEDA_SOL)
                        {
                            linea.AccountCode = item.Account;
                            linea.Debit = Math.Abs(Convert.ToDecimal(item.DifferenceME));
                            linea.DebitSys = Math.Round(diferenciaMS * Convert.ToDecimal(item.PercentageMN), 2);
                        }
                        else
                        {
                            linea.AccountCode = item.Account;
                            linea.Debit = Math.Abs(Convert.ToDecimal(item.DifferenceMN));
                            linea.DebitSys = Math.Round(diferenciaMS * Convert.ToDecimal(item.PercentageME), 2);
                        }
                    }

                    linea.CostingCode = item.CostingCode;
                    linea.CostingCode2 = item.CostingCode2;
                    linea.CostingCode3 = item.CostingCode3;
                    linea.CostingCode4 = item.CostingCode4;
                    linea.CostingCode5 = item.CostingCode5;
                    linea.ProjectCode = item.ProjectCode;

                    AsiRevCon.JournalEntryLines.Add(linea);
                    numlinea++;
                }


                linea = new Journalentryline();

                linea.Line_ID = numlinea + 1;
                linea.AccountCode = AccountF;
                linea.ShortName = ShortNameF;
                if (!tipocambiomenor)
                {
                    linea.Credit = diferencia;
                    linea.CreditSys = diferenciaMS;
                }

                else
                {
                    linea.Debit = diferencia;
                    linea.DebitSys = diferenciaMS;
                }


                AsiRevCon.JournalEntryLines.Add(linea);
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FacturaNotaCreditoDAO > FacturaNotaCreditoHistorico() > " + ex.Message);
            }
            return AsiRevCon;
        }

        //private static JournalEntriesBean AsientoDIFERENCIATC(CompanyBean sociedadsociedad, string ShortNameF, string AccountF, decimal diferenciaMS, decimal diferencia, string U_MSSIC_PCPDT, string U_MSSIC_PCGDT, string Moneda, bool tipocambiomenor)
        //{
        //    JournalEntriesBean AsiRevCon = new JournalEntriesBean();
        //    AsiRevCon.JournalEntryLines = new List<Journalentryline>();
        //    try
        //    {

        //        int numlinea = 0;
        //        Journalentryline linea = new Journalentryline();
        //        linea.Line_ID = numlinea;

        //        if (tipocambiomenor)
        //        {
        //            linea.AccountCode = U_MSSIC_PCPDT;
        //            linea.Credit = diferencia;
        //            linea.CreditSys = diferenciaMS;
        //        }

        //        else
        //        {
        //            linea.AccountCode = U_MSSIC_PCGDT;
        //            linea.Debit = diferencia;
        //            linea.DebitSys = diferenciaMS;
        //        }

        //        AsiRevCon.JournalEntryLines.Add(linea);

        //        linea = new Journalentryline();

        //        linea.Line_ID = numlinea + 1;
        //        linea.AccountCode = AccountF;
        //        linea.ShortName = ShortNameF;
        //        if (!tipocambiomenor)
        //        {
        //            linea.Credit = diferencia;
        //            linea.CreditSys = diferenciaMS;
        //        }

        //        else
        //        {
        //            linea.Debit = diferencia;
        //            linea.DebitSys = diferenciaMS;
        //        }


        //        AsiRevCon.JournalEntryLines.Add(linea);
        //    }
        //    catch (Exception ex)
        //    {
        //        MainProcess.log.Error("FacturaNotaCreditoDAO > FacturaNotaCreditoHistorico() > " + ex.Message);
        //    }
        //    return AsiRevCon;
        //}

        private static JournalEntriesBean AsientoReversionConsolidado(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstFacturaNota, OperacionProvisionICBean Operacion)//AdministrationBean decimalessap, OperacionProvisionICBean Operacion
        {
            JournalEntriesBean AsiRevCon = new JournalEntriesBean();
            AsiRevCon.JournalEntryLines = new List<Journalentryline>();
            try
            {
                foreach (string idAsiento in lstFacturaNota.Select(o => o.R_Asiento).Distinct())
                {
                    JournalEntriesBean AsientoReversion = JournalEntriesDAO.BuscarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, idAsiento);
                    if (AsientoReversion != null)
                    {
                        int numlinea = 0;
                        Journalentryline linea0 = new Journalentryline();
                        linea0.Line_ID = numlinea;
                        linea0.Credit = linea0.Credit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Credit);
                        linea0.CreditSys = linea0.CreditSys + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.CreditSys);
                        linea0.FCCredit = linea0.FCCredit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCCredit);

                        linea0.Debit = linea0.Debit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Debit);
                        linea0.DebitSys = linea0.DebitSys + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.DebitSys);
                        linea0.FCDebit = linea0.FCDebit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCDebit);

                        if (Operacion.IncluyeIGV)
                        {
                            numlinea = numlinea + 1;

                            Journalentryline lineaIGV = new Journalentryline();
                            linea0.Line_ID = numlinea;
                            lineaIGV.Credit = lineaIGV.Credit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Credit);
                            lineaIGV.CreditSys = lineaIGV.CreditSys + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.CreditSys);
                            lineaIGV.FCCredit = lineaIGV.FCCredit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.FCCredit);

                            lineaIGV.Debit = lineaIGV.Debit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Debit);
                            lineaIGV.DebitSys = lineaIGV.DebitSys + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.DebitSys);
                            lineaIGV.FCDebit = lineaIGV.FCDebit + AsientoReversion.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.FCDebit);
                        }

                        foreach (Journalentryline asientodet in AsientoReversion.JournalEntryLines.Where(x => x.Line_ID >= numlinea).ToList())
                        {
                            if (AsiRevCon.JournalEntryLines.Where(x => x.U_MSS_IC_LINUM == asientodet.U_MSS_IC_LINUM).ToList().Count > 0)
                            {
                                foreach (Journalentryline det in AsiRevCon.JournalEntryLines.Where(x => x.U_MSS_IC_LINUM == asientodet.U_MSS_IC_LINUM).ToList())
                                {
                                    det.Credit = det.Credit + asientodet.Credit;
                                    det.CreditSys = det.CreditSys + asientodet.CreditSys;
                                    det.FCCredit = det.FCCredit + asientodet.FCCredit;

                                    det.Debit = det.Debit + asientodet.Debit;
                                    det.DebitSys = det.DebitSys + asientodet.DebitSys;
                                    det.FCDebit = det.FCDebit + asientodet.FCDebit;
                                }
                            }
                            else
                            {
                                AsiRevCon.JournalEntryLines.Add(asientodet);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("FacturaNotaCreditoDAO > FacturaNotaCreditoHistorico() > " + ex.Message);
            }
            return AsiRevCon;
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

            return service;
        }

        private static bool AplicarAjusteDecimalOperacion(OperacionProvisionICBean operacion)
        {
            bool proceso = true;
            bool aplicarajuste = true;

            //DOCUMENTO PAGO
            if (operacion.Moneda == Constant.MONEDA_SOL)
            {
                operacion.DocumentoPago.DocTotal = operacion.DocumentoPago.DocTotal + operacion.ajustediferenciadecimal;

                foreach (Documentline linea in operacion.DocumentoPago.DocumentLines)
                {
                    decimal monto = linea.LineTotal + operacion.ajustediferenciadecimal;
                    if (monto > 0 && aplicarajuste)
                    {
                        linea.LineTotal = monto;
                        aplicarajuste = false;
                    }
                }
            }
            else if (operacion.Moneda == Constant.MONEDA_USD)
            {
                operacion.DocumentoPago.DocTotalFc = operacion.DocumentoPago.DocTotalFc + operacion.ajustediferenciadecimal;

                foreach (Documentline linea in operacion.DocumentoPago.DocumentLines)
                {
                    decimal monto = linea.RowTotalFC + operacion.ajustediferenciadecimal;
                    if (monto > 0 && aplicarajuste)
                    {
                        linea.RowTotalFC = monto;
                        aplicarajuste = false;
                    }
                }
            }

            //DOCUMENTO ORIGEN
            if (operacion.Moneda == Constant.MONEDA_SOL)
            {
                operacion.DocumentoOrigen.DocTotal = operacion.DocumentoOrigen.DocTotal + operacion.ajustediferenciadecimal;

                foreach (Documentline linea in operacion.DocumentoOrigen.DocumentLines)
                {
                    decimal monto = linea.LineTotal + operacion.ajustediferenciadecimal;
                    if (monto > 0 && aplicarajuste)
                    {
                        linea.LineTotal = monto;
                        aplicarajuste = false;
                    }
                }
            }
            else if (operacion.Moneda == Constant.MONEDA_USD)
            {
                operacion.DocumentoOrigen.DocTotalFc = operacion.DocumentoOrigen.DocTotalFc + operacion.ajustediferenciadecimal;

                foreach (Documentline linea in operacion.DocumentoOrigen.DocumentLines)
                {
                    decimal monto = linea.RowTotalFC + operacion.ajustediferenciadecimal;
                    if (monto > 0 && aplicarajuste)
                    {
                        linea.RowTotalFC = monto;
                        aplicarajuste = false;
                    }
                }
            }

            return proceso;
        }

        public static PurchaseInvoicesBean ValidarDocOrigenxFacturaPreProvision(OperacionProvisionICBean Operacion, AdministrationBean decimalessap, List<FacturaNotaCreditoBean> lstFacturasxDocumentoPreProvision)
        {
            //if(Operacion.Moneda == Constant.MONEDA_USD)
            //{
            //    foreach(FacturaNotaCreditoBean fac in lstFacturasxDocumentoPreProvision)
            //    {
            //        fac.DocTotal_FAC = Math.Round(fac.DocTotalFC_FAC * Operacion.TipoCambio, decimalessap.PriceDec);
            //        fac.VatSum_FAC = Math.Round(fac.VatSumFC_FAC * Operacion.TipoCambio, decimalessap.PriceDec);
            //    }
            //}

            Operacion.DocumentoOrigen.DocTotal = Operacion.DocumentoOrigen.DocTotal - lstFacturasxDocumentoPreProvision.Sum(x => x.DocTotal_FAC + x.VatSum_FAC);
            Operacion.DocumentoOrigen.DocTotalFc = Operacion.DocumentoOrigen.DocTotalFc - lstFacturasxDocumentoPreProvision.Sum(x => x.DocTotalFC_FAC + x.VatSumFC_FAC);
            Operacion.DocumentoOrigen.DocTotalSys = Operacion.DocumentoOrigen.DocTotalSys - lstFacturasxDocumentoPreProvision.Sum(x => x.DocTotalFC_FAC + x.VatSumFC_FAC);
            Operacion.DocumentoOrigen.VatSum = Operacion.DocumentoOrigen.VatSum - lstFacturasxDocumentoPreProvision.Sum(x => x.VatSum_FAC);
            Operacion.DocumentoOrigen.VatSumFc = Operacion.DocumentoOrigen.VatSumFc - lstFacturasxDocumentoPreProvision.Sum(x => x.VatSumFC_FAC);
            Operacion.DocumentoOrigen.VatSumSys = Operacion.DocumentoOrigen.VatSumSys - lstFacturasxDocumentoPreProvision.Sum(x => x.VatSumFC_FAC);

            foreach (Documentline linea in Operacion.DocumentoOrigen.DocumentLines)
            {
                linea.LineTotal = linea.LineTotal - (Decimal)lstFacturasxDocumentoPreProvision.Where(x => x.BaseLine == linea.LineNum).Sum(x => x.DocTotal_FAC);
                linea.RowTotalFC = linea.RowTotalFC - (Decimal)lstFacturasxDocumentoPreProvision.Where(x => x.BaseLine == linea.LineNum).Sum(x => x.DocTotalFC_FAC);
                linea.RowTotalSC = linea.RowTotalSC - (Decimal)lstFacturasxDocumentoPreProvision.Where(x => x.BaseLine == linea.LineNum).Sum(x => x.DocTotalFC_FAC);

                if (linea.LineTotal < 0)
                {
                    linea.LineTotal = 0;
                    linea.RowTotalFC = 0;
                    linea.RowTotalSC = 0;
                }
            }

            return Operacion.DocumentoOrigen;
        }
        public static List<FacturaNotaCreditoBean> ValidarFacturasHistoricas(string base_datos, string oper, string tipodocumento, bool solohistorico)
        {
            List<FacturaNotaCreditoBean> lstFacturasxDocumentoOrigen = new List<FacturaNotaCreditoBean>();
            List<FacturaNotaCreditoBean> lstFacturasxDocumentoPreProvision = new List<FacturaNotaCreditoBean>();
            List<FacturaNotaCreditoBean> lstFacturasxDocumentoPostProvision = new List<FacturaNotaCreditoBean>();

            lstFacturasxDocumentoOrigen.AddRange(obtenerOperacionesFacturadas(MainProcess.mConn.urlGetSelectFactNota + "?database=" + base_datos + "&code=" + oper + "&tdoc=" + tipodocumento));
            List<int> lstfacturas = lstFacturasxDocumentoOrigen.Select(x => x.DocEntry).Distinct().ToList();

            foreach (int fact in lstfacturas)
            {
                string historico = lstFacturasxDocumentoOrigen.Where(x => x.DocEntry == fact).Select(x => x.U_MSSIC_FACHIS).FirstOrDefault();
                if (!string.IsNullOrEmpty(historico))
                {
                    string[] fachis = historico.Split(',');

                    int pos = Array.IndexOf(fachis, fact.ToString());
                    if (pos > -1)
                    {
                        lstFacturasxDocumentoPreProvision.AddRange(lstFacturasxDocumentoOrigen.Where(o => o.DocEntry == fact));
                    }
                    else
                    {
                        lstFacturasxDocumentoPostProvision.AddRange(lstFacturasxDocumentoOrigen.Where(o => o.DocEntry == fact));
                    }
                }
                else
                {
                    lstFacturasxDocumentoPostProvision.AddRange(lstFacturasxDocumentoOrigen.Where(o => o.DocEntry == fact));
                }
            }

            if (solohistorico)
            {
                return lstFacturasxDocumentoPreProvision;
            }
            else
            {
                return lstFacturasxDocumentoPostProvision;
            }
        }

        public static void ProcesarFacturasPreProvision(CompanyBean sociedad, List<FacturaNotaCreditoBean> lstOperFacturadas)
        {
            try
            {
                PurchaseInvoicesBean documento = new PurchaseInvoicesBean();
                List<FacturaNotaCreditoBean> lstFacturaCanceladas = new List<FacturaNotaCreditoBean>();
                string Servicio = string.Empty;
                bool cancelasiento = true;
                bool cancelrecon = true;
                string estadooper = Constant.EST_PROC;
                string estadofact = string.Empty;
                string idoperacion = string.Empty;
                string tipodocumento = string.Empty;

                foreach (FacturaNotaCreditoBean factura in lstOperFacturadas)
                {
                    Servicio = SeleccionarServicio(factura.U_MSSIC_TDOCU, "F");
                    string[] factsplit = factura.U_MSSIC_FACHIS.Split(',');

                    foreach (string fact in factsplit)
                    {
                        documento = new PurchaseInvoicesBean();
                        documento = BuscarDocumentoPago(sociedad, MainProcess.mConn.urlServiceLayer, fact, Servicio);

                        if (documento.Cancelled == "tYES")
                        {
                            lstFacturaCanceladas.AddRange(ValidarFacturasHistoricas(sociedad.base_datos, factura.Code, factura.U_MSSIC_TDOCU, false));
                        }
                    }
                }

                //Cancelar facturas
                foreach (int factura in lstFacturaCanceladas.Where(x => x.U_MSS_IC_ESTADO != Constant.FAC_CANCELADO).Select(o => o.DocEntry).Distinct())
                {
                    DateTime fechareversion = DateTime.Now;

                    idoperacion = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.Code).FirstOrDefault();
                    tipodocumento = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.U_MSSIC_TDOCU).FirstOrDefault();

                    string IDAsientoReversion = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.R_Asiento).FirstOrDefault();
                    if (IDAsientoReversion == "")
                    {
                        IDAsientoReversion = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.U_MSS_IC_NASIER).FirstOrDefault();
                    }

                    string IDReconciliacion = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.R_Reconciliacion).FirstOrDefault();
                    if (IDReconciliacion == "")
                    {
                        IDReconciliacion = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.U_MSS_IC_NRECOM).FirstOrDefault();
                    }
                    string EstadoOper = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.U_MSSIC_ESTAD).FirstOrDefault();
                    string EstadoFactura = lstFacturaCanceladas.Where(o => o.DocEntry == factura).Select(o => o.U_MSS_IC_ESTADO).FirstOrDefault();

                    //PurchaseInvoicesBean DocumentoPago = BuscarDocumentoPago(sociedad, MainProcess.mConn.urlServiceLayer, item.DocEntry.ToString(), Servicio);

                    if (!string.IsNullOrEmpty(IDReconciliacion))
                    {
                        cancelrecon = InternalReconciliationsDAO.CancelarReconciliacion(sociedad, MainProcess.mConn.urlServiceLayer, IDReconciliacion, idoperacion);
                        //item.U_MSS_IC_NRECOM = cancelasiento ? "" : item.U_MSS_IC_NRECOM;
                    }

                    if (!string.IsNullOrEmpty(IDAsientoReversion))
                    {
                        cancelasiento = JournalEntriesDAO.CancelarAsiento(sociedad, MainProcess.mConn.urlServiceLayer, IDAsientoReversion, idoperacion);
                        //item.U_MSS_IC_NASIER = cancelrecon ? "" : item.U_MSS_IC_NASIER;
                    }

                    if (cancelasiento && cancelrecon)
                    {
                        estadofact = Constant.FAC_PENDIENTE; //DEBERIA ESTAR PENDIENTE PARA QUE SE VUELVA A REPROVISIONAR
                    }
                    else
                    {
                        estadofact = EstadoFactura;
                    }

                    //actualizar factura
                    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateFactNota + "?database=" + sociedad.base_datos + "&tdoc=" + tipodocumento + "&docentry=" + factura.ToString() + "&asientoTC=0&asiento=&recon=&estado=" + estadofact + "&code=" + idoperacion);

                    //actualiza asiento
                    ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateAsiento + "?database=" + sociedad.base_datos + "&code=" + idoperacion + "&asientorev=" + IDAsientoReversion + "&numrec=" + IDReconciliacion + "&factura=" + factura.ToString());

                    //actualiza operacion
                    if (lstFacturaCanceladas.Where(x => x.U_MSS_IC_ESTADO != Constant.FAC_CANCELADO && x.DocEntry != factura).ToList().Count() == 0)
                    {
                        if (cancelasiento && cancelrecon)
                        {
                            estadooper = Constant.EST_CANC;
                        }
                        else
                        {
                            estadofact = EstadoOper;
                        }

                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOperFact + "?database=" + sociedad.base_datos + "&tdoc=" + tipodocumento + "&code=" + idoperacion + "&saldosol=0&saldousd=0&estado=" + estadooper + "&datahis=Y&vencido=N&asientocancel=N&reprovisionar=Y");
                        ActualizarOperacionIC(MainProcess.mConn.urlGetUpdateOpeCanReprovisionar + "?database=" + sociedad.base_datos + "&code=" + idoperacion);
                    }

                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ObtenerPeriodos() > " + ex.Message);
            }
        }

        #region MODEL_RESPONSE
        private class ResponseBean
        {
            public string ResponseStatus { get; set; }
            public string ResponseType { get; set; }
            public int ResponseCount { get; set; }
            public Response Response { get; set; }
        }

        private class Response
        {
            public int code { get; set; }
            public Message message { get; set; }
        }

        private class Message
        {
            public string lang { get; set; }
            public List<FacturaNotaCreditoBean> value { get; set; }
        }

        private class ResponseItemBean
        {
            public string ResponseStatus { get; set; }
            public string ResponseType { get; set; }
            public int ResponseCount { get; set; }
            public ResponseItem Response { get; set; }
        }

        private class ResponseItem
        {
            public int code { get; set; }
            public MessageItem message { get; set; }
        }

        private class MessageItem
        {
            public string lang { get; set; }
            public List<FacturaItemBean> value { get; set; }
        }
        #endregion
    }

}
