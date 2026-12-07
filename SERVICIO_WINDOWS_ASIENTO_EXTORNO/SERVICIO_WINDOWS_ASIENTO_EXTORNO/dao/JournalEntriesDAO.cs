using Newtonsoft.Json.Linq;
using RestSharp;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity.ProvisionBean;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.dao
{
    public class JournalEntriesDAO : RestCall
    {

        public static JournalEntriesBean RegistrarAsientoRev(CompanyBean sociedad, string urlSL, DateTime? fechareversion, string tipoproceso, AdministrationBean decimalessap, OperacionProvisionICBean Operacion, decimal TipoCambioFecha = 0)
        {
            JournalEntriesBean asientorev = null;
            //string numasiento = "";
            try
            {
                if (tipoproceso == Constant.PROC_REVERSION_TOTAL)
                {
                    asientorev = ArmarAsiento(Operacion.AsientoProvision, fechareversion, Operacion.TipoDocumento);
                }
                else if (tipoproceso == Constant.PROC_REVERSION_PARCIAL)
                {
                    asientorev = ArmarAsientoxDocumentoPagoNV(sociedad, fechareversion, decimalessap, Operacion, TipoCambioFecha);
                }
                else if (tipoproceso == Constant.PROC_REVERSION_SALDO_PENDIENTE)
                {
                    asientorev = ArmarAsientoxDocumentoOrigen(sociedad, fechareversion, decimalessap, Operacion);
                }

                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.JOURNAL_ENTRIES, Method.POST, sociedad.sessionId, sociedad.routeId, asientorev);
                if (response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    JObject jObject = JObject.Parse(response.Content.ToString());
                    asientorev.JdtNum = Convert.ToInt32(jObject["JdtNum"].ToString().Trim());
                    ProvisionICDAO.ActualizarMensajeServiceLayerError("", sociedad.base_datos, Operacion.Code);
                }
                else
                {
                    asientorev.JdtNum = 0;
                    MainProcess.log.Error(string.Format("JournalEntriesDAO > RegistrarAsientoRev() > Sociedad:{0} Oper:{1} Error:{2}", sociedad.base_datos, Operacion.Code, response.Content));
                    ProvisionICDAO.ActualizarMensajeServiceLayerError(response.Content.ToString(), sociedad.base_datos, Operacion.Code);
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error(string.Format("ProvicionCosto > RegistrarAsientoRev() > Sociedad:{0} Oper:{1} Error:{2}", sociedad.base_datos, Operacion.Code, ex.Message));
            }

            return asientorev;
        }

        public static JournalEntryRev BuscarAsientoreversion(
    CompanyBean sociedad,
    string urlSL,
    string idasiento,
    string docdate)
        {
            JournalEntryGET Asientoreferencia = null;

            try
            {
                IRestResponse response = makeRequest(
                    Util.castURL(urlSL, "/") +
                    Constant.JOURNAL_ENTRIES +
                    "(" + idasiento + ")",
                    Method.GET,
                    sociedad.sessionId,
                    sociedad.routeId,
                    null);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains("JdtNum"))
                    {
                        Asientoreferencia =
                            SimpleJson.SimpleJson.DeserializeObject<JournalEntryGET>(response.Content);

                        JournalEntryRev asientonuevo = new JournalEntryRev();

                        // CABECERA
                        asientonuevo.ReferenceDate = docdate;
                        asientonuevo.TaxDate = docdate;
                        asientonuevo.Series = Asientoreferencia.Series;

                        asientonuevo.Memo =
                            Asientoreferencia.Memo + "(Reversal) - " + idasiento;

                        asientonuevo.Reference = Asientoreferencia.Reference;
                        asientonuevo.Reference2 = Asientoreferencia.Reference2;
                        asientonuevo.Reference3 = Asientoreferencia.Reference3;

                        asientonuevo.TransactionCode =
                            Asientoreferencia.TransactionCode;

                        asientonuevo.ProjectCode =
                            Asientoreferencia.ProjectCode;

                        asientonuevo.U_MSS_IC_PROIC =
                            Asientoreferencia.U_MSS_IC_PROIC;

                        asientonuevo.U_MSS_IC_TASIC =
                            Asientoreferencia.U_MSS_IC_TASIC;

                        asientonuevo.U_MSS_IC_CODIC =
                            Asientoreferencia.U_MSS_IC_CODIC;

                        asientonuevo.JournalEntryLines =
                            new List<JournalentrylineREV>();

                        // ==============================
                        // LINEAS
                        // ==============================

                        foreach (JournalentrylineREV line in
                            Asientoreferencia.JournalEntryLines
                                .OrderBy(x => x.Line_ID))
                        {
                            JournalentrylineREV nuevaLinea =
                                new JournalentrylineREV();

                            nuevaLinea.Line_ID = line.Line_ID;

                            nuevaLinea.AccountCode = line.AccountCode;

                            nuevaLinea.Debit = line.Credit;
                            nuevaLinea.Credit = line.Debit;

                            nuevaLinea.FCDebit = line.FCCredit;
                            nuevaLinea.FCCredit = line.FCDebit;

                            nuevaLinea.DebitSys = line.CreditSys;
                            nuevaLinea.CreditSys = line.DebitSys;

                            nuevaLinea.FCCurrency = line.FCCurrency;

                            nuevaLinea.ShortName = line.ShortName;

                            nuevaLinea.LineMemo =
                                 line.LineMemo;

                            nuevaLinea.U_MSS_IC_LINUM =
                                line.U_MSS_IC_LINUM;

                            nuevaLinea.Reference1 = line.Reference1;
                            nuevaLinea.Reference2 = line.Reference2;

                            nuevaLinea.U_MSS_RUCSN =
                                line.U_MSS_RUCSN;

                            nuevaLinea.U_MSS_NOMSN =
                                line.U_MSS_NOMSN;

                            nuevaLinea.ProjectCode =
                                line.ProjectCode;

                            nuevaLinea.CostingCode =
                                line.CostingCode;

                            nuevaLinea.CostingCode2 =
                                line.CostingCode2;

                            nuevaLinea.CostingCode3 =
                                line.CostingCode3;

                            nuevaLinea.CostingCode4 =
                                line.CostingCode4;

                            nuevaLinea.CostingCode5 =
                                line.CostingCode5;

                            nuevaLinea.AdditionalReference =
                                line.AdditionalReference;

                            asientonuevo.JournalEntryLines
                                .Add(nuevaLinea);
                        }

                        return asientonuevo;
                    }
                    else
                    {
                        MainProcess.log.Error(
                            "JournalEntriesDAO > BuscarAsiento() > No se encontro el asiento: "
                            + idasiento);
                    }
                }
                else
                {
                    MainProcess.log.Error(
                        "JournalEntriesDAO > BuscarAsiento() > "
                        + response.Content);
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error(
                    "ProvicionCosto > BuscarAsiento() > "
                    + ex.Message);
            }

            return null;
        }

        public static int CrearAsientoReversion(
            CompanyBean sociedad,
            string urlSL,
            int docEntryOrigen,
            JournalEntryRev asientoNuevo)
        {
            int nuevoJdtNum = 0;

            try
            {

                string json =
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        asientoNuevo,
                        Newtonsoft.Json.Formatting.Indented,
                        new Newtonsoft.Json.JsonSerializerSettings
                        {
                            NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore
                        });

                MainProcess.log.Info(
                    "JSON ENVIO REVERSA: " + json);


                IRestResponse response = makeRequest(
                    Util.castURL(urlSL, "/") +
                    Constant.JOURNAL_ENTRIES +
                    null,
                    Method.POST,
                    sociedad.sessionId,
                    sociedad.routeId,
                    asientoNuevo);

                if (response.StatusCode == HttpStatusCode.Created ||
                    response.StatusCode == HttpStatusCode.OK)
                {
                    MainProcess.log.Info(
                        "Asiento reversa creado correctamente");

                    dynamic obj =
                        Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);

                    nuevoJdtNum = obj.JdtNum;

                    return nuevoJdtNum;
                }
                else
                {
                    MainProcess.log.Error(
                        "Error creando asiento reversa: "
                        + response.Content);
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error(
                    "CrearAsientoReversion() > "
                    + ex.Message);
            }

            return 0;
        }

        public static bool CancelarAsiento(CompanyBean sociedad, string urlSL, string nroasiento, string code)
        {
            //JournalEntriesBean asientorev = null;
            bool resultado = false;
            try
            {
                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.JOURNAL_ENTRIES + "(" + nroasiento + ")/Cancel", Method.POST, sociedad.sessionId, sociedad.routeId);
                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    resultado = true;
                }
                else
                {
                    if (response.Content.Contains("canceled") || response.Content.Contains("cancelado"))
                    {
                        resultado = true;
                    }
                    else
                    {
                        MainProcess.log.Error(string.Format("JournalEntriesDAO > CancelarAsiento() > Sociedad:{0} Asiento:{1} Error:{2} ", sociedad.base_datos, nroasiento, response.Content));
                        ProvisionICDAO.ActualizarMensajeServiceLayerError(response.Content.ToString(), sociedad.base_datos, code);
                    }
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error(string.Format("ProvicionCosto > CancelarAsiento() > Sociedad:{0} Asiento:{1} Error:{2}", sociedad.base_datos, nroasiento, ex.Message));
            }

            return resultado;
        }

        public static JournalEntriesBean BuscarAsiento(CompanyBean sociedad, string urlSL, string idasiento)
        {
            //string numasiento = "";
            var mList = new List<JournalEntriesBean>();
            JournalEntriesBean Asiento = null;// = new JournalEntriesBean();
            try
            {

                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.JOURNAL_ENTRIES + "(" + idasiento + ") ", Method.GET, sociedad.sessionId, sociedad.routeId, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains("JdtNum"))
                    {
                        Asiento = SimpleJson.SimpleJson.DeserializeObject<JournalEntriesBean>(response.Content);

                        //validar campos
                        foreach (Journalentryline line in Asiento.JournalEntryLines)
                        {
                            if (string.IsNullOrEmpty(line.U_MSS_IC_LINUM))
                            {
                                line.U_MSS_IC_LINUM = "";
                            }
                        }
                    }
                    else
                    {
                        MainProcess.log.Error("JournalEntriesDAO > BuscarAsiento() > No se encontro el asiento:" + idasiento);
                    }
                }
                else
                {
                    MainProcess.log.Error("JournalEntriesDAO > BuscarAsiento() > " + response.Content);
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > BuscarAsiento() > " + ex.Message);
            }

            return Asiento;
        }

        public static JournalEntriesBean ArmarAsiento(JournalEntriesBean AsientoProvision, DateTime? fechareversion, string tipdoc)
        {

            JournalEntriesBean objasiento = new JournalEntriesBean();

            DateTime FechaAsientoRev = (DateTime)fechareversion;

            objasiento.ReferenceDate = FechaAsientoRev.ToString("yyyyMMdd");
            objasiento.DueDate = FechaAsientoRev.ToString("yyyyMMdd");
            objasiento.TaxDate = FechaAsientoRev.ToString("yyyyMMdd");
            if (tipdoc == "CEM" || tipdoc == "CSD")
            {
                objasiento.Memo = "Extorno de Provision de Costo";
                objasiento.U_MSS_IC_TASIC = "ARC";
            }
            else if (tipdoc == "IEM" || tipdoc == "ISD")
            {
                objasiento.Memo = "Extorno de Provision de Ingreso";
                objasiento.U_MSS_IC_TASIC = "ARI";
            }

            objasiento.Reference = AsientoProvision.Reference;
            objasiento.Reference2 = AsientoProvision.Reference2;
            objasiento.Reference3 = AsientoProvision.JdtNum;
            objasiento.U_MSS_IC_PROIC = "Y";
            objasiento.JournalEntryLines = new List<Journalentryline>();
            //objasiento.AttachmentEntry
            foreach (Journalentryline linea in AsientoProvision.JournalEntryLines)
            {

                Journalentryline Asientolinea0 = new Journalentryline();
                Asientolinea0.Line_ID = linea.Line_ID;
                Asientolinea0.AccountCode = linea.AccountCode;
                if (linea.Line_ID == 0)
                {
                    Asientolinea0.ShortName = linea.ShortName;
                }

                if (linea.FCCurrency == null) //SOL
                {
                    Asientolinea0.Debit = linea.Credit;
                    Asientolinea0.Credit = linea.Debit;
                    Asientolinea0.DebitSys = linea.CreditSys;
                    Asientolinea0.CreditSys = linea.DebitSys;
                }
                else // USD
                {
                    Asientolinea0.FCCurrency = linea.FCCurrency;
                    Asientolinea0.Debit = linea.Credit;
                    Asientolinea0.Credit = linea.Debit;
                    Asientolinea0.DebitSys = linea.CreditSys;
                    Asientolinea0.CreditSys = linea.DebitSys;
                    Asientolinea0.FCDebit = linea.FCCredit;
                    Asientolinea0.FCCredit = linea.FCDebit;
                }

                Asientolinea0.CostingCode = linea.CostingCode;
                Asientolinea0.CostingCode2 = linea.CostingCode2;
                Asientolinea0.CostingCode3 = linea.CostingCode3;
                Asientolinea0.CostingCode4 = linea.CostingCode4;
                Asientolinea0.CostingCode5 = linea.CostingCode5;
                Asientolinea0.ProjectCode = linea.ProjectCode;
                Asientolinea0.Reference1 = linea.Reference1;
                Asientolinea0.Reference2 = linea.Reference2;
                Asientolinea0.AdditionalReference = linea.AdditionalReference;
                Asientolinea0.LineMemo = linea.LineMemo;
                Asientolinea0.U_MSS_IC_LINUM = linea.U_MSS_IC_LINUM;
                objasiento.JournalEntryLines.Add(Asientolinea0);

            }

            return objasiento;
        }
        public static JournalEntriesBean ArmarAsientoTC(JournalEntriesBean ASIENTODIFERENCIATC, CompanyBean sociedad, string codigooperacion)
        {

            JournalEntriesBean objasiento = new JournalEntriesBean();


            objasiento.ReferenceDate = DateTime.Now.ToString("yyyyMMdd");
            objasiento.DueDate = DateTime.Now.ToString("yyyyMMdd");
            objasiento.TaxDate = DateTime.Now.ToString("yyyyMMdd");
            objasiento.TransactionCode = "PRVG";

            objasiento.Memo = "Asiento por diferencia de TC";
            //objasiento.U_MSS_IC_TASIC = "ARC";

            //objasiento.Reference = ASIENTODIFERENCIATC.Reference;
            //objasiento.Reference2 = ASIENTODIFERENCIATC.Reference2;
            //objasiento.Reference3 = 0;
            //objasiento.U_MSS_IC_CODIC = ASIENTODIFERENCIATC.U_MSS_IC_CODIC;
            objasiento.U_MSS_IC_PROIC = "Y";
            objasiento.JournalEntryLines = new List<Journalentryline>();

            //objasiento.AttachmentEntry
            foreach (Journalentryline linea in ASIENTODIFERENCIATC.JournalEntryLines)
            {

                Journalentryline Asientolinea0 = new Journalentryline();
                Asientolinea0.Line_ID = linea.Line_ID;
                Asientolinea0.AccountCode = linea.AccountCode;
                if (linea.Line_ID == 1)
                {
                    //Asientolinea0.ShortName = linea.ShortName;
                }

                if (linea.FCCurrency == null) //SOL
                {
                    Asientolinea0.Debit = linea.Credit;
                    Asientolinea0.Credit = linea.Debit;
                    Asientolinea0.DebitSys = linea.CreditSys;
                    Asientolinea0.CreditSys = linea.DebitSys;
                }
                else // USD
                {
                    Asientolinea0.FCCurrency = linea.FCCurrency;
                    Asientolinea0.Debit = linea.Credit;
                    Asientolinea0.Credit = linea.Debit;
                    Asientolinea0.DebitSys = linea.CreditSys;
                    Asientolinea0.CreditSys = linea.DebitSys;
                    Asientolinea0.FCDebit = linea.FCCredit;
                    Asientolinea0.FCCredit = linea.FCDebit;
                }

                Asientolinea0.CostingCode = linea.CostingCode;
                Asientolinea0.CostingCode2 = linea.CostingCode2;
                Asientolinea0.CostingCode3 = linea.CostingCode3;
                Asientolinea0.CostingCode4 = linea.CostingCode4;
                Asientolinea0.CostingCode5 = linea.CostingCode5;
                Asientolinea0.ProjectCode = linea.ProjectCode;
                Asientolinea0.Reference1 = linea.Reference1;
                Asientolinea0.Reference2 = linea.Reference2;
                Asientolinea0.AdditionalReference = linea.AdditionalReference;
                Asientolinea0.LineMemo = linea.LineMemo;
                Asientolinea0.U_MSS_IC_LINUM = linea.U_MSS_IC_LINUM;
                objasiento.JournalEntryLines.Add(Asientolinea0);

            }

            IRestResponse response = makeRequest(Util.castURL(MainProcess.mConn.urlServiceLayer, "/") + Constant.JOURNAL_ENTRIES, Method.POST, sociedad.sessionId, sociedad.routeId, objasiento);
            string json = JsonSerializer.Serialize(objasiento);
            if (response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                JObject jObject = JObject.Parse(response.Content.ToString());
                objasiento.JdtNum = Convert.ToInt32(jObject["JdtNum"].ToString().Trim());
                ProvisionICDAO.ActualizarMensajeServiceLayerError("", sociedad.base_datos, codigooperacion);
            }
            else
            {
                objasiento.JdtNum = 0;
                MainProcess.log.Error(string.Format("JournalEntriesDAO > RegistrarAsientoRev() > Sociedad:{0} Oper:{1} Error:{2}", sociedad.base_datos, codigooperacion, response.Content));
                ProvisionICDAO.ActualizarMensajeServiceLayerError(response.Content.ToString(), sociedad.base_datos, codigooperacion);
            }

            return objasiento;
        }
        public static JournalEntriesBean ArmarAsientoxDocumentoPagoNV(CompanyBean sociedad, DateTime? fechareversion, AdministrationBean decimalessap, OperacionProvisionICBean Operacion, decimal TipoCambioFecha)
        {

            JournalEntriesBean objasiento = new JournalEntriesBean();
            DateTime FechaAsientoRev = (DateTime)fechareversion;
            string joinItemCode = string.Empty;
            int linea = 0;

            List<AccountCodeBean> lstItemCuenta = new List<AccountCodeBean>();

            var codigos = Operacion.DocumentoPago.DocumentLines.Select(o => string.IsNullOrWhiteSpace(o.ItemCode) ? o.ItemDescription : o.ItemCode)
                                                                .Distinct()
                                                                .ToList();

            //Obtener Cuenta Contable

            joinItemCode = "'" + string.Join("','", codigos) + "'";

            lstItemCuenta.AddRange(AccountCodeDAO.obtenerCuentaContable(MainProcess.mConn.urlGetselectAccountCode +
                                                                        "?database=" + sociedad.base_datos +
                                                                        "&itemcode=" + joinItemCode));

            //Armar Asiento
            BusinessPartnersBean socionegocio = BusinessPartnersDAO.BuscarSocioNegocio(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.SocioNegocio);

            objasiento.ReferenceDate = Operacion.DocumentoPago.DocDate; // FechaAsientoRev.ToString("yyyyMMdd");
            objasiento.DueDate = FechaAsientoRev.ToString("yyyyMMdd");
            objasiento.TransactionCode = "PRVI";
            objasiento.TaxDate = FechaAsientoRev.ToString("yyyyMMdd");
            if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "CSD")
            {
                objasiento.Memo = "Extorno de Provision de Costo";
                objasiento.U_MSS_IC_TASIC = "ARC";
            }
            else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "ISD")
            {
                objasiento.Memo = "Extorno de Provision de Ingreso";
                objasiento.U_MSS_IC_TASIC = "ARI";
            }


            objasiento.Reference = Operacion.AsientoProvision.Reference;
            objasiento.Reference2 = Operacion.AsientoProvision.Reference2;
            objasiento.Reference3 = Operacion.AsientoProvision.JdtNum;
            objasiento.U_MSS_IC_PROIC = "Y";
            objasiento.JournalEntryLines = new List<Journalentryline>();
            //objasiento.AttachmentEntry

            var entrarasientoreversoespejo = false;
            var flagSoles = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null;
            if (Operacion.TipoDocumento == "IEM")
            {
                if (flagSoles) //SOL
                {
                    if ((Operacion.DocumentoPago.DocTotal == Operacion.DocumentoOrigen.DocTotal))
                    {
                        entrarasientoreversoespejo = true;
                    }
                }
                else
                {
                    if ((Operacion.DocumentoPago.DocTotalFc == Operacion.DocumentoOrigen.DocTotalFc))
                    {
                        entrarasientoreversoespejo = true;
                    }
                }

            }


            if (entrarasientoreversoespejo)
            {
                //Journalentryline Asientolinea0 = new Journalentryline();

                foreach (var item in Operacion.AsientoProvision.JournalEntryLines)
                {
                    var line = new Journalentryline();

                    line.Line_ID = item.Line_ID;
                    line.AccountCode = item.AccountCode;

                    line.Debit = item.Credit;
                    line.DebitSys = item.CreditSys;
                    line.FCDebit = item.FCCredit;

                    line.Credit = item.Debit;
                    line.CreditSys = item.DebitSys;
                    line.FCCredit = item.FCDebit;

                    line.CostingCode = item.CostingCode;
                    line.CostingCode2 = item.CostingCode2;
                    line.CostingCode3 = item.CostingCode3;
                    line.CostingCode4 = item.CostingCode4;
                    line.CostingCode5 = item.CostingCode5;
                    line.ProjectCode = item.ProjectCode;
                    line.Reference1 = item.Reference1;
                    line.Reference2 = item.Reference2;

                    line.U_MSS_RUCSN = item.U_MSS_RUCSN;
                    line.U_MSS_NOMSN = item.U_MSS_NOMSN;

                    line.AdditionalReference = item.AdditionalReference;

                    line.LineMemo = item.LineMemo;

                    if (!flagSoles)
                        line.FCCurrency = item.FCCurrency;

                    objasiento.JournalEntryLines.Add(line);

                }
            }

            else
            {
                //Linea 0
                linea = 0;
                Journalentryline Asientolinea0 = new Journalentryline();
                Asientolinea0.Line_ID = linea;
                Asientolinea0.AccountCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AccountCode).FirstOrDefault();
                //Asientolinea0.ShortName = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.ShortName).FirstOrDefault();

                if (Operacion.IncluyeIGV)
                {
                    if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                        {
                            Asientolinea0.Debit = Operacion.DocumentoPago.DocTotal;
                            Asientolinea0.DebitSys = Operacion.DocumentoPago.DocTotalSys;
                        }
                        else // USD
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Debit = Operacion.DocumentoPago.DocTotal;
                            }
                            else
                            {
                                decimal sumaDocTotalProv = Operacion.AsientoProvision.JournalEntryLines.Sum(x => x.Credit);
                                Asientolinea0.Debit = Math.Round((sumaDocTotalProv - Operacion.DocumentoHistorico.DocTotal) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                            }

                            Asientolinea0.DebitSys = Operacion.DocumentoPago.DocTotalSys;
                            Asientolinea0.FCDebit = Operacion.DocumentoPago.DocTotalFc;
                        }
                    }
                    else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "CSD")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                        {
                            Asientolinea0.Credit = Operacion.DocumentoPago.DocTotal;
                            Asientolinea0.CreditSys = Operacion.DocumentoPago.DocTotalSys;
                        }
                        else // USD
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Credit = Operacion.DocumentoPago.DocTotal;
                            }
                            else
                            {
                                decimal sumaDocTotalProv = Operacion.AsientoProvision.JournalEntryLines.Sum(x => x.Debit);
                                Asientolinea0.Credit = Math.Round((sumaDocTotalProv - Operacion.DocumentoHistorico.DocTotal) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                            }

                            Asientolinea0.CreditSys = Operacion.DocumentoPago.DocTotalSys;
                            Asientolinea0.FCCredit = Operacion.DocumentoPago.DocTotalFc;
                        }
                    }
                }
                else
                {
                    if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                        {
                            Asientolinea0.Debit = Math.Round(Operacion.DocumentoPago.DocTotal - Operacion.DocumentoPago.VatSum, decimalessap.PriceDec);
                            Asientolinea0.DebitSys = Math.Round(Operacion.DocumentoPago.DocTotalSys - Operacion.DocumentoPago.VatSumSys, decimalessap.PriceDec);
                        }
                        else // USD
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Debit = Math.Round(Operacion.DocumentoPago.DocTotal - Operacion.DocumentoPago.VatSum, decimalessap.PriceDec);
                            }
                            else
                            {
                                decimal sumaDocTotalProv = Operacion.AsientoProvision.JournalEntryLines.Sum(x => x.Credit);
                                Asientolinea0.Debit = Math.Round((sumaDocTotalProv - (Operacion.DocumentoHistorico.DocTotal - Operacion.DocumentoHistorico.VatSum)) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                            }

                            Asientolinea0.DebitSys = Math.Round(Operacion.DocumentoPago.DocTotalSys - Operacion.DocumentoPago.VatSumSys, decimalessap.PriceDec);
                            Asientolinea0.FCDebit = Math.Round(Operacion.DocumentoPago.DocTotalFc - Operacion.DocumentoPago.VatSumFc, decimalessap.PriceDec);
                        }
                    }
                    else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "CSD")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                        {
                            Asientolinea0.Credit = Math.Round(Operacion.DocumentoPago.DocTotal - Operacion.DocumentoPago.VatSum, decimalessap.PriceDec);
                            if (TipoCambioFecha == 0)
                            {
                                Asientolinea0.CreditSys = Math.Round(Operacion.DocumentoPago.DocTotalSys - Operacion.DocumentoPago.VatSumSys, decimalessap.PriceDec);
                            }
                            else
                            {
                                if (Operacion.DocumentoOrigen.DocTotal == Operacion.DocumentoPago.DocTotal)
                                {
                                    var asientoLineDebit = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.DebitSys).FirstOrDefault();
                                    Asientolinea0.CreditSys = asientoLineDebit;
                                }
                                else
                                    Asientolinea0.CreditSys = Math.Round(Asientolinea0.Credit / TipoCambioFecha, decimalessap.PriceDec);

                            }
                            //Math.Round(Operacion.DocumentoPago.DocTotalSys - Operacion.DocumentoPago.VatSumSys, decimalessap.PriceDec);
                        }
                        else // USD
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Credit = Math.Round(Operacion.DocumentoPago.DocTotal - Operacion.DocumentoPago.VatSum, decimalessap.PriceDec);
                            }
                            else
                            {
                                decimal sumaDocTotalProv = Operacion.AsientoProvision.JournalEntryLines.Sum(x => x.Debit);
                                Asientolinea0.Credit = Math.Round((sumaDocTotalProv - (Operacion.DocumentoHistorico.DocTotal - Operacion.DocumentoHistorico.VatSum)) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                            }

                            Asientolinea0.CreditSys = Math.Round(Operacion.DocumentoPago.DocTotalSys - Operacion.DocumentoPago.VatSumSys, decimalessap.PriceDec);
                            Asientolinea0.FCCredit = Math.Round(Operacion.DocumentoPago.DocTotalFc - Operacion.DocumentoPago.VatSumFc, decimalessap.PriceDec);
                            Asientolinea0.Credit = Math.Round(Asientolinea0.FCCredit * TipoCambioFecha, 2);
                        }
                    }
                }

                Asientolinea0.CostingCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode).FirstOrDefault();
                Asientolinea0.CostingCode2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode2).FirstOrDefault();
                Asientolinea0.CostingCode3 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode3).FirstOrDefault();
                Asientolinea0.CostingCode4 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode4).FirstOrDefault();
                Asientolinea0.CostingCode5 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode5).FirstOrDefault();
                Asientolinea0.ProjectCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.ProjectCode).FirstOrDefault();
                Asientolinea0.Reference1 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference1).FirstOrDefault();
                Asientolinea0.Reference2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference2).FirstOrDefault();


                Asientolinea0.U_MSS_RUCSN = socionegocio.FederalTaxID;
                Asientolinea0.U_MSS_NOMSN = socionegocio.CardName;

                Asientolinea0.AdditionalReference = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AdditionalReference).FirstOrDefault();
                objasiento.JournalEntryLines.Add(Asientolinea0);

                //Linea Impuesto            
                if (Operacion.IncluyeIGV && Operacion.DocumentoPago.VatSum > 0)
                {
                    linea++;
                    Asientolinea0 = new Journalentryline();
                    Asientolinea0.Line_ID = linea;
                    Asientolinea0.AccountCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AccountCode).FirstOrDefault();

                    if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null)
                        {
                            Asientolinea0.Credit = Operacion.DocumentoPago.VatSum;
                            Asientolinea0.CreditSys = Operacion.DocumentoPago.VatSumSys;
                        }
                        else
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Credit = Operacion.DocumentoPago.VatSum;
                            }
                            else
                            {
                                decimal sumaIGVProv = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Debit);
                                Asientolinea0.Credit = Math.Round((sumaIGVProv - Operacion.DocumentoHistorico.VatSum), decimalessap.PriceDec); //DocumentoPago.VatSum;
                            }

                            Asientolinea0.CreditSys = Operacion.DocumentoPago.VatSumSys;
                            Asientolinea0.FCCredit = Operacion.DocumentoPago.VatSumFc;
                        }
                    }
                    else if (Operacion.TipoDocumento == "CSD" || Operacion.TipoDocumento == "IEM")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null)
                        {
                            Asientolinea0.Debit = Operacion.DocumentoPago.VatSum;
                            Asientolinea0.DebitSys = Operacion.DocumentoPago.VatSumSys;
                        }
                        else
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Debit = Operacion.DocumentoPago.VatSum;
                            }
                            else
                            {
                                decimal sumaIGVProv = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 1).Sum(x => x.Credit);
                                Asientolinea0.Debit = Math.Round((sumaIGVProv - Operacion.DocumentoHistorico.VatSum), decimalessap.PriceDec);
                            }

                            Asientolinea0.DebitSys = Operacion.DocumentoPago.VatSumSys;
                            Asientolinea0.FCDebit = Operacion.DocumentoPago.VatSumFc;
                        }
                    }

                    Asientolinea0.CostingCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode).FirstOrDefault();
                    Asientolinea0.CostingCode2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode2).FirstOrDefault();
                    Asientolinea0.CostingCode3 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode3).FirstOrDefault();
                    Asientolinea0.CostingCode4 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode4).FirstOrDefault();
                    Asientolinea0.CostingCode5 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode5).FirstOrDefault();
                    Asientolinea0.ProjectCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.ProjectCode).FirstOrDefault();
                    Asientolinea0.Reference1 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference1).FirstOrDefault();
                    Asientolinea0.Reference2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference2).FirstOrDefault();
                    Asientolinea0.AdditionalReference = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AdditionalReference).FirstOrDefault();
                    objasiento.JournalEntryLines.Add(Asientolinea0);
                }

                //int ultimalinea = Operacion.DocumentoPago.DocumentLines.OrderByDescending(x => x.LineNum).Select(o => o.LineNum).FirstOrDefault();
                bool ajustependiente = true;

                foreach (Documentline item in Operacion.DocumentoPago.DocumentLines.Where(o => o.BaseEntry.ToString() == Operacion.IDDocumentoOrigen))
                {
                    linea++;
                    Asientolinea0 = new Journalentryline();
                    Asientolinea0.Line_ID = linea;
                    if (lstItemCuenta.Where(o => o.ItemCode == item.ItemCode).Count() > 0)
                    {
                        Asientolinea0.AccountCode = lstItemCuenta.Where(o => o.ItemCode == item.ItemCode).Select(x => x.AlocCstAct).FirstOrDefault();
                    }
                    else
                    {
                        Asientolinea0.AccountCode = item.AccountCode;
                    }

                    if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                        {
                            Asientolinea0.Credit = item.LineTotal;
                            Asientolinea0.CreditSys = item.RowTotalSC;
                        }
                        else // USD
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Credit = item.LineTotal;
                            }
                            else
                            {
                                decimal sumaLineaProv = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.U_MSS_IC_LINUM == item.BaseLine.ToString()).Sum(x => x.Debit);

                                if (ajustependiente)
                                {
                                    decimal Monto = Math.Round((sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal)) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                                    if (Monto > 0)
                                    {
                                        Asientolinea0.Credit = Math.Round((sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal)) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                                        ajustependiente = false;
                                    }
                                    else
                                    {
                                        Asientolinea0.Credit = Math.Round(sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal), decimalessap.PriceDec);
                                    }
                                }
                                else
                                {
                                    Asientolinea0.Credit = Math.Round(sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal), decimalessap.PriceDec);
                                }
                            }

                            Asientolinea0.CreditSys = item.RowTotalSC;
                            Asientolinea0.FCCredit = item.RowTotalFC;
                        }
                    }
                    else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "CSD")
                    {
                        if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                        {
                            Asientolinea0.Debit = item.LineTotal;
                            Asientolinea0.DebitSys = item.RowTotalSC;

                            if (TipoCambioFecha == 0)
                            {
                                Asientolinea0.DebitSys = item.RowTotalSC;
                            }
                            else
                            {
                                if (Operacion.DocumentoOrigen.DocTotal == Operacion.DocumentoPago.DocTotal)
                                {
                                    var asientoLineCredit = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CreditSys).FirstOrDefault();
                                    Asientolinea0.DebitSys = asientoLineCredit;
                                }
                                else
                                    Asientolinea0.DebitSys = Math.Round(Asientolinea0.Debit / TipoCambioFecha, decimalessap.PriceDec);
                            }
                        }
                        else // USD
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault();
                            if (Operacion.DocumentoHistorico == null)
                            {
                                Asientolinea0.Debit = item.LineTotal;
                            }
                            else
                            {
                                decimal sumaLineaProv = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.U_MSS_IC_LINUM == item.BaseLine.ToString()).Sum(x => x.Credit);

                                if (ajustependiente)
                                {
                                    decimal Monto = Math.Round((sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal)) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                                    if (Monto > 0)
                                    {
                                        Asientolinea0.Debit = Math.Round((sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal)) + Operacion.AjusteDiferenciaCambio, decimalessap.PriceDec);
                                        ajustependiente = false;
                                    }
                                    else
                                    {
                                        Asientolinea0.Debit = Math.Round(sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal), decimalessap.PriceDec);
                                    }
                                }
                                else
                                {
                                    Asientolinea0.Debit = Math.Round(sumaLineaProv - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.BaseLine).Sum(x => x.LineTotal), decimalessap.PriceDec);
                                }
                            }

                            Asientolinea0.DebitSys = item.RowTotalSC;
                            Asientolinea0.FCDebit = item.RowTotalFC;
                            Asientolinea0.Debit = Math.Round(Asientolinea0.FCDebit * TipoCambioFecha, 2);
                        }
                    }

                    Asientolinea0.CostingCode = item.CostingCode;
                    Asientolinea0.CostingCode2 = item.CostingCode2;
                    Asientolinea0.CostingCode3 = item.CostingCode3;
                    Asientolinea0.CostingCode4 = item.CostingCode4;
                    Asientolinea0.CostingCode5 = item.CostingCode5;
                    Asientolinea0.ProjectCode = item.ProjectCode;
                    Asientolinea0.Reference1 = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.BaseLine.ToString()).Select(o => o.Reference1).FirstOrDefault(); //Operacion.DocumentoPago.CardName;
                    Asientolinea0.Reference2 = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.BaseLine.ToString()).Select(o => o.Reference2).FirstOrDefault(); //DocumentoPago.DocNum;
                    Asientolinea0.U_MSS_RUCSN = socionegocio.FederalTaxID;
                    Asientolinea0.U_MSS_NOMSN = socionegocio.CardName;
                    Asientolinea0.AdditionalReference = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.BaseLine.ToString()).Select(o => o.AdditionalReference).FirstOrDefault(); //item.ItemDescription;
                    Asientolinea0.LineMemo = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.BaseLine.ToString()).Select(o => o.LineMemo).FirstOrDefault();
                    Asientolinea0.U_MSS_IC_LINUM = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.BaseLine.ToString()).Select(o => o.U_MSS_IC_LINUM).FirstOrDefault();
                    objasiento.JournalEntryLines.Add(Asientolinea0);

                }

                if (Operacion.TipoDocumento == "IEM")

                {
                    if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                    {
                        if ((Operacion.DocumentoPago.DocTotal != Operacion.DocumentoOrigen.DocTotal))
                        {
                            var debitsyssum = objasiento.JournalEntryLines.Sum(x => x.DebitSys);
                            var creditsyssum = objasiento.JournalEntryLines.Sum(x => x.CreditSys);

                            var diferencia = debitsyssum - creditsyssum;

                            if (debitsyssum - creditsyssum != 0)
                            {
                                objasiento.JournalEntryLines.FirstOrDefault(x => x.CreditSys > 0).CreditSys += diferencia;
                            }
                        }
                    }
                    else
                    {
                        if ((Operacion.DocumentoPago.DocTotalFc != Operacion.DocumentoOrigen.DocTotalFc))
                        {
                            var debitsum = objasiento.JournalEntryLines.Sum(x => x.Debit);
                            var creditsum = objasiento.JournalEntryLines.Sum(x => x.Credit);

                            var diferencia = debitsum - creditsum;

                            if (debitsum - creditsum != 0)
                            {
                                objasiento.JournalEntryLines.FirstOrDefault(x => x.Credit > 0).Credit += diferencia;
                            }
                        }
                    }

                }
            }
            return objasiento;
        }

        public static JournalEntriesBean ArmarAsientoxDocumentoOrigen(CompanyBean sociedad, DateTime? fechareversion, AdministrationBean decimalessap, OperacionProvisionICBean Operacion)
        {

            JournalEntriesBean objasiento = new JournalEntriesBean();
            DateTime FechaAsientoRev = (DateTime)fechareversion;
            string joinItemCode = string.Empty;
            int linea = 0;

            //Obtener Cuenta Contable
            List<AccountCodeBean> lstItemCuenta = new List<AccountCodeBean>();
            joinItemCode = string.Join("','", Operacion.DocumentoOrigen.DocumentLines.Select(o => o.ItemCode).Distinct());
            joinItemCode = "'" + joinItemCode + "'";
            lstItemCuenta.AddRange(AccountCodeDAO.obtenerCuentaContable(MainProcess.mConn.urlGetselectAccountCode + "?database=" + sociedad.base_datos + "&itemcode=" + joinItemCode));


            //Armar Asiento
            objasiento.ReferenceDate = FechaAsientoRev.ToString("yyyyMMdd");
            objasiento.DueDate = FechaAsientoRev.ToString("yyyyMMdd");
            objasiento.TaxDate = FechaAsientoRev.ToString("yyyyMMdd");
            if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "CSD")
            {
                objasiento.Memo = "Extorno de Provision de Costo";
                objasiento.U_MSS_IC_TASIC = "ARC";
            }
            else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "ISD")
            {
                objasiento.Memo = "Extorno de Provision de Ingreso";
                objasiento.U_MSS_IC_TASIC = "ARI";
            }

            objasiento.Reference = Operacion.AsientoProvision.Reference;
            objasiento.Reference2 = Operacion.AsientoProvision.Reference2;
            objasiento.Reference3 = Operacion.AsientoProvision.JdtNum;
            objasiento.U_MSS_IC_PROIC = "Y";
            objasiento.U_MSS_IC_CODIC = Operacion.Code;
            objasiento.JournalEntryLines = new List<Journalentryline>();
            //objasiento.AttachmentEntry

            //Linea 0
            linea = 0;
            Journalentryline Asientolinea0 = new Journalentryline();
            Asientolinea0.Line_ID = linea;
            Asientolinea0.AccountCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AccountCode).FirstOrDefault();
            Asientolinea0.ShortName = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.ShortName).FirstOrDefault();

            //if (Operacion.IncluyeIGV)
            //{
            if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
            {
                if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                {
                    //Asientolinea0.Debit = (Operacion.DocumentoOrigen.DocTotal - Operacion.DocumentoHistorico.DocTotal);
                    //Asientolinea0.DebitSys = (Operacion.DocumentoOrigen.DocTotalSys - Operacion.DocumentoHistorico.DocTotalSys);
                    Asientolinea0.Debit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit));
                    Asientolinea0.DebitSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys));
                }
                else // USD
                {
                    Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                    //Asientolinea0.Debit = (Operacion.DocumentoOrigen.DocTotal - Operacion.DocumentoHistorico.DocTotal);
                    //Asientolinea0.DebitSys = (Operacion.DocumentoOrigen.DocTotalSys - Operacion.DocumentoHistorico.DocTotalSys);
                    //Asientolinea0.FCDebit = (Operacion.DocumentoOrigen.DocTotalFc - Operacion.DocumentoHistorico.DocTotalFc);
                    Asientolinea0.Debit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit));
                    Asientolinea0.DebitSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys));
                    Asientolinea0.FCDebit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCCredit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCDebit));
                }
            }
            else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "CSD")
            {
                if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                {
                    //Asientolinea0.Credit = (Operacion.DocumentoOrigen.DocTotal - Operacion.DocumentoHistorico.DocTotal);
                    //Asientolinea0.CreditSys = (Operacion.DocumentoOrigen.DocTotalSys - Operacion.DocumentoHistorico.DocTotalSys);
                    Asientolinea0.Credit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit));
                    Asientolinea0.CreditSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys));
                }
                else // USD
                {
                    Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                    //Asientolinea0.Credit = (Operacion.DocumentoOrigen.DocTotal - Operacion.DocumentoHistorico.DocTotal);
                    //Asientolinea0.CreditSys = (Operacion.DocumentoOrigen.DocTotalSys - Operacion.DocumentoHistorico.DocTotalSys);
                    //Asientolinea0.FCCredit = (Operacion.DocumentoOrigen.DocTotalFc - Operacion.DocumentoHistorico.DocTotalFc);
                    Asientolinea0.Credit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit));
                    Asientolinea0.CreditSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys));
                    Asientolinea0.FCCredit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCDebit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCCredit));
                }
            }

            Asientolinea0.CostingCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode).FirstOrDefault();
            Asientolinea0.CostingCode2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode2).FirstOrDefault();
            Asientolinea0.CostingCode3 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode3).FirstOrDefault();
            Asientolinea0.CostingCode4 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode4).FirstOrDefault();
            Asientolinea0.CostingCode5 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode5).FirstOrDefault();
            Asientolinea0.ProjectCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.ProjectCode).FirstOrDefault();
            Asientolinea0.Reference1 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference1).FirstOrDefault();
            Asientolinea0.Reference2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference2).FirstOrDefault();
            Asientolinea0.AdditionalReference = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AdditionalReference).FirstOrDefault();
            objasiento.JournalEntryLines.Add(Asientolinea0);

            //Linea Impuesto            
            if (Operacion.IncluyeIGV && Operacion.DocumentoOrigen.VatSum > 0)
            {
                linea++;
                Asientolinea0 = new Journalentryline();
                Asientolinea0.Line_ID = linea;
                Asientolinea0.AccountCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AccountCode).FirstOrDefault();

                if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
                {
                    if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null)
                    {
                        //Asientolinea0.Credit = (Operacion.DocumentoOrigen.VatSum - Operacion.DocumentoHistorico.VatSum);
                        //Asientolinea0.CreditSys = (Operacion.DocumentoOrigen.VatSumSys - Operacion.DocumentoHistorico.VatSumSys);
                        Asientolinea0.Credit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit));
                        Asientolinea0.CreditSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys));
                    }
                    else
                    {
                        Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                        //Asientolinea0.Credit = (Operacion.DocumentoOrigen.VatSum - Operacion.DocumentoHistorico.VatSum);
                        //Asientolinea0.CreditSys = (Operacion.DocumentoOrigen.VatSumSys - Operacion.DocumentoHistorico.VatSumSys);
                        //Asientolinea0.FCCredit = (Operacion.DocumentoOrigen.VatSumFc - Operacion.DocumentoHistorico.VatSumFc);
                        Asientolinea0.Credit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit));
                        Asientolinea0.CreditSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys));
                        Asientolinea0.FCCredit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCDebit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCCredit));
                    }
                }
                else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "CSD")
                {
                    if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault() == null)
                    {
                        //Asientolinea0.Debit = (Operacion.DocumentoOrigen.VatSum - Operacion.DocumentoHistorico.VatSum);
                        //Asientolinea0.DebitSys = (Operacion.DocumentoOrigen.VatSumSys - Operacion.DocumentoHistorico.VatSumSys);
                        Asientolinea0.Debit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit));
                        Asientolinea0.DebitSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys));
                    }
                    else
                    {
                        Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.FCCurrency).FirstOrDefault();
                        //Asientolinea0.Debit = (Operacion.DocumentoOrigen.VatSum - Operacion.DocumentoHistorico.VatSum);
                        //Asientolinea0.DebitSys = (Operacion.DocumentoOrigen.VatSumSys - Operacion.DocumentoHistorico.VatSumSys);
                        //Asientolinea0.FCDebit = (Operacion.DocumentoOrigen.VatSumFc - Operacion.DocumentoHistorico.VatSumFc);
                        Asientolinea0.Debit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Credit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.Debit));
                        Asientolinea0.DebitSys = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.CreditSys) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.DebitSys));
                        Asientolinea0.FCDebit = (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCCredit) - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(x => x.Line_ID == linea).Sum(x => x.FCDebit));
                    }
                }

                Asientolinea0.CostingCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode).FirstOrDefault();
                Asientolinea0.CostingCode2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode2).FirstOrDefault();
                Asientolinea0.CostingCode3 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode3).FirstOrDefault();
                Asientolinea0.CostingCode4 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode4).FirstOrDefault();
                Asientolinea0.CostingCode5 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.CostingCode5).FirstOrDefault();
                Asientolinea0.ProjectCode = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.ProjectCode).FirstOrDefault();
                Asientolinea0.Reference1 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference1).FirstOrDefault();
                Asientolinea0.Reference2 = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.Reference2).FirstOrDefault();
                Asientolinea0.AdditionalReference = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == linea).Select(o => o.AdditionalReference).FirstOrDefault();
                objasiento.JournalEntryLines.Add(Asientolinea0);
            }

            int lineadetallearticulo = linea;
            decimal totallineaprocesado = 0;

            linea++;

            foreach (Journalentryline lineasiento in Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID > lineadetallearticulo).OrderBy(x => x.Line_ID).ToList())
            {
                //linea++;
                Asientolinea0 = new Journalentryline();
                Asientolinea0.Line_ID = linea;
                Asientolinea0.AccountCode = lineasiento.AccountCode;

                if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
                {
                    if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                    {
                        totallineaprocesado = Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.Credit);
                        if (totallineaprocesado == 0 || totallineaprocesado < lineasiento.Debit)
                        {
                            Asientolinea0.Credit = lineasiento.Debit - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.Credit);
                            Asientolinea0.CreditSys = lineasiento.DebitSys - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.CreditSys);
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
                    {
                        totallineaprocesado = Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.FCCredit);
                        if (totallineaprocesado == 0 || totallineaprocesado < lineasiento.FCDebit)
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault();
                            Asientolinea0.Credit = lineasiento.Debit - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.Credit);
                            Asientolinea0.CreditSys = lineasiento.DebitSys - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.CreditSys);
                            Asientolinea0.FCCredit = lineasiento.FCDebit - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.FCCredit);
                        }
                        else
                        {
                            continue;
                        }
                    }
                }
                else
                {
                    if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
                    {
                        totallineaprocesado = Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.Debit);
                        if (totallineaprocesado == 0 || totallineaprocesado < lineasiento.Credit)
                        {
                            Asientolinea0.Debit = lineasiento.Credit - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.Debit);
                            Asientolinea0.DebitSys = lineasiento.CreditSys - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.DebitSys);
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
                    {
                        totallineaprocesado = Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.FCDebit);
                        if (totallineaprocesado == 0 || totallineaprocesado < lineasiento.FCCredit)
                        {
                            Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault();
                            Asientolinea0.Debit = lineasiento.Credit - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.Debit);
                            Asientolinea0.DebitSys = lineasiento.CreditSys - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.DebitSys);
                            Asientolinea0.FCDebit = lineasiento.FCCredit - Operacion.AsientoReversionHistorico.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM == lineasiento.U_MSS_IC_LINUM).Sum(x => x.FCDebit);
                        }
                        else
                        {
                            continue;
                        }
                    }
                }

                Asientolinea0.CostingCode = lineasiento.CostingCode;
                Asientolinea0.CostingCode2 = lineasiento.CostingCode2;
                Asientolinea0.CostingCode3 = lineasiento.CostingCode3;
                Asientolinea0.CostingCode4 = lineasiento.CostingCode4;
                Asientolinea0.CostingCode5 = lineasiento.CostingCode5;
                Asientolinea0.ProjectCode = lineasiento.ProjectCode;

                Asientolinea0.Reference1 = lineasiento.Reference1;// Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.Reference1).FirstOrDefault(); //Operacion.DocumentoPago.CardName;
                Asientolinea0.Reference2 = lineasiento.Reference2; // Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.Reference2).FirstOrDefault(); //DocumentoPago.DocNum;
                Asientolinea0.AdditionalReference = lineasiento.AdditionalReference; // Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.AdditionalReference).FirstOrDefault(); //item.ItemDescription;
                Asientolinea0.LineMemo = lineasiento.LineMemo; // Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.LineMemo).FirstOrDefault();
                Asientolinea0.U_MSS_IC_LINUM = lineasiento.U_MSS_IC_LINUM; // Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.U_MSS_IC_LINUM).FirstOrDefault();

                objasiento.JournalEntryLines.Add(Asientolinea0);
                linea++;
            }

            //Reajuste Asiento por Diferencia de Cambio
            Decimal TotalSOL = objasiento.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.Debit + x.Credit);
            Decimal TotalUSD = objasiento.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.FCDebit + x.FCCredit);
            Decimal TotalSYS = objasiento.JournalEntryLines.Where(x => x.Line_ID == 0).Sum(x => x.DebitSys + x.CreditSys);
            Decimal TotaleDetalleSOL = objasiento.JournalEntryLines.Where(x => x.Line_ID > 0).Sum(x => x.Debit + x.Credit);
            Decimal TotaleDetalleUSD = objasiento.JournalEntryLines.Where(x => x.Line_ID > 0).Sum(x => x.FCDebit + x.FCCredit);
            Decimal TotaleDetalleSYS = objasiento.JournalEntryLines.Where(x => x.Line_ID > 0).Sum(x => x.DebitSys + x.CreditSys);
            Decimal ReajusteSOL = TotalSOL - TotaleDetalleSOL;
            Decimal ReajusteUSD = TotalUSD - TotaleDetalleUSD;
            Decimal ReajusteSYS = TotalSYS - TotaleDetalleSYS;

            if (ReajusteSOL != 0 || ReajusteUSD != 0 || ReajusteSYS != 0)
            {
                bool aplicarreajuste = true;

                foreach (Journalentryline asi in objasiento.JournalEntryLines.Where(x => x.Line_ID > 0).OrderByDescending(x => x.Line_ID).ToList())
                {
                    if (aplicarreajuste && ((asi.Debit + asi.Credit) > Math.Abs(ReajusteSOL) || (asi.FCDebit + asi.FCCredit) > Math.Abs(ReajusteUSD) || (asi.DebitSys + asi.CreditSys) > Math.Abs(ReajusteSYS)))
                    {
                        if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
                        {
                            if (asi.FCCurrency == null)
                            {
                                asi.Credit = asi.Credit + ReajusteSOL;
                                asi.CreditSys = asi.CreditSys + ReajusteSYS;
                                aplicarreajuste = false;
                            }
                            else
                            {
                                asi.Credit = asi.Credit + ReajusteSOL;
                                asi.FCCredit = asi.FCCredit + ReajusteUSD;
                                asi.CreditSys = asi.CreditSys + ReajusteSYS;
                                aplicarreajuste = false;
                            }
                        }
                        else
                        {
                            if (asi.FCCurrency == null)
                            {
                                asi.Debit = asi.Debit + ReajusteSOL;
                                asi.DebitSys = asi.DebitSys + ReajusteSYS;
                                aplicarreajuste = false;
                            }
                            else
                            {
                                asi.Debit = asi.Debit + ReajusteSOL;
                                asi.FCDebit = asi.FCDebit + ReajusteUSD;
                                asi.DebitSys = asi.DebitSys + ReajusteSYS;
                                aplicarreajuste = false;
                            }
                        }
                    }

                }
            }

            //foreach (Documentline item in Operacion.DocumentoOrigen.DocumentLines)
            //{
            //    if(item.RemainingOpenInventoryQuantity > 0)
            //    {
            //        linea++;
            //        Asientolinea0 = new Journalentryline();
            //        Asientolinea0.Line_ID = linea;
            //        if (lstItemCuenta.Where(o => o.ItemCode == item.ItemCode).Count() > 0)
            //        {
            //            Asientolinea0.AccountCode = lstItemCuenta.Where(o => o.ItemCode == item.ItemCode).Select(x => x.AlocCstAct).FirstOrDefault();
            //        }
            //        else
            //        {
            //            Asientolinea0.AccountCode = item.AccountCode;
            //        }

            //        if (Operacion.TipoDocumento == "CEM" || Operacion.TipoDocumento == "ISD")
            //        {
            //            if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
            //            {
            //                Asientolinea0.Credit = item.LineTotal - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.LineTotal);
            //                Asientolinea0.CreditSys = item.RowTotalSC - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.RowTotalSC);
            //            }
            //            else // USD
            //            {
            //                Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault();
            //                Asientolinea0.Credit = item.LineTotal - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.LineTotal);
            //                Asientolinea0.CreditSys = item.RowTotalSC - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.RowTotalSC);
            //                Asientolinea0.FCCredit = item.RowTotalFC - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.RowTotalFC);
            //            }
            //        }
            //        else if (Operacion.TipoDocumento == "IEM" || Operacion.TipoDocumento == "CSD")
            //        {
            //            if (Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault() == null) //SOL
            //            {
            //                Asientolinea0.Debit = item.LineTotal - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.LineTotal);
            //                Asientolinea0.DebitSys = item.RowTotalSC - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.RowTotalSC);
            //            }
            //            else // USD
            //            {
            //                Asientolinea0.FCCurrency = Operacion.AsientoProvision.JournalEntryLines.Where(x => x.Line_ID == 0).Select(o => o.FCCurrency).FirstOrDefault();
            //                Asientolinea0.Debit = item.LineTotal - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.LineTotal);
            //                Asientolinea0.DebitSys = item.RowTotalSC - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.RowTotalSC);
            //                Asientolinea0.FCDebit = item.RowTotalFC - Operacion.DocumentoHistorico.DocumentLines.Where(o => o.BaseLine == item.LineNum).Sum(x => x.RowTotalFC);
            //            }
            //        }

            //        Asientolinea0.CostingCode = item.CostingCode;
            //        Asientolinea0.CostingCode2 = item.CostingCode2;
            //        Asientolinea0.CostingCode3 = item.CostingCode3;
            //        Asientolinea0.CostingCode4 = item.CostingCode4;
            //        Asientolinea0.CostingCode5 = item.CostingCode5;
            //        Asientolinea0.ProjectCode = item.ProjectCode;
            //        //Asientolinea0.Reference1 = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.Reference1.ToString().Trim() != "").Select(o => o.Reference1).FirstOrDefault(); //Operacion.DocumentoOrigen.CardName;
            //        //Asientolinea0.Reference2 = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.Reference2.ToString().Trim() != "").Select(o => o.Reference2).FirstOrDefault(); //DocumentoPago.DocNum;
            //        //Asientolinea0.AdditionalReference = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.AdditionalReference.ToString().Trim() != "").Select(o => o.AdditionalReference).FirstOrDefault(); //item.ItemDescription;

            //        Asientolinea0.Reference1 = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.Reference1).FirstOrDefault(); //Operacion.DocumentoPago.CardName;
            //        Asientolinea0.Reference2 = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.Reference2).FirstOrDefault(); //DocumentoPago.DocNum;
            //        Asientolinea0.AdditionalReference = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.AdditionalReference).FirstOrDefault(); //item.ItemDescription;
            //        Asientolinea0.LineMemo = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.LineMemo).FirstOrDefault();
            //        Asientolinea0.U_MSS_IC_LINUM = Operacion.AsientoProvision.JournalEntryLines.Where(o => o.U_MSS_IC_LINUM.ToString().Trim() == item.LineNum.ToString()).Select(o => o.U_MSS_IC_LINUM).FirstOrDefault();

            //        objasiento.JournalEntryLines.Add(Asientolinea0);
            //    }                
            //}

            return objasiento;
        }

        #region MODEL_RESPONSE
        private class ResponseBean
        {
            public string ResponseStatus { get; set; }
            public string ResponseType { get; set; }
            public int ResponseCount { get; set; }
            public List<JournalEntriesBean> value { get; set; }
        }

        //private class Response
        //{
        //    public int code { get; set; }
        //    public Message message { get; set; }
        //}

        //private class Message
        //{
        //    public string lang { get; set; }
        //    public List<JournalEntriesBean> value { get; set; }
        //}
        #endregion
    }
}
