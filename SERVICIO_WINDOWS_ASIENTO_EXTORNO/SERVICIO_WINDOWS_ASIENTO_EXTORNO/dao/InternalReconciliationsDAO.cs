using Newtonsoft.Json.Linq;
using RestSharp;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.dao
{
    public class InternalReconciliationsDAO : RestCall
    {
        public static string RegistrarReconciliacion(CompanyBean sociedad, string urlSL, OperacionProvisionICBean Operacion)
        {
            string numrec = "";
            
            try
            {
                InternalReconciliationsBean Reconciliacion = ArmarReconciliacion(sociedad, Operacion);

                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.INTERNAL_RECONCILIATIONS, Method.POST, sociedad.sessionId, sociedad.routeId, Reconciliacion);
                if (response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    JObject jObject = JObject.Parse(response.Content.ToString());
                    numrec = jObject["ReconNum"].ToString().Trim();
                    ProvisionICDAO.ActualizarMensajeServiceLayerError("", sociedad.base_datos, Operacion.Code);
                }
                else
                {
                    numrec = "";
                    MainProcess.log.Error(string.Format("InternalReconciliationsDAO > RegistrarReconciliacion() > Sociedad:{0} Oper:{1} Error:{2} ", sociedad.base_datos, Operacion.Code, response.Content));
                    ProvisionICDAO.ActualizarMensajeServiceLayerError(response.Content.ToString(), sociedad.base_datos, Operacion.Code);                    
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error(string.Format("InternalReconciliationsDAO > RegistrarReconciliacion() > Sociedad:{0} Oper:{0} Error:{1}", sociedad.base_datos, Operacion.Code, ex.Message));
            }

            return numrec;
        }

        public static bool CancelarReconciliacion(CompanyBean sociedad, string urlSL, string nrorecon, string code)
        {
            bool resultado = false;
            //string numrec = "";

            try
            {
                InternalReconciliationsCancelBean Reconciliacion = ArmarReconciliacionCancel(nrorecon);

                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.INTERNAL_RECONCILIATIONS_CANCEL, Method.POST, sociedad.sessionId, sociedad.routeId, Reconciliacion);
                if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    resultado = true;
                    //JObject jObject = JObject.Parse(response.Content.ToString());
                    //numrec = jObject["ReconNum"].ToString().Trim();
                }
                else
                {
                    if(response.Content.Contains("canceled") || response.Content.Contains("cancelado"))
                    {
                        resultado = true;
                    }
                    else
                    {
                        MainProcess.log.Error("InternalReconciliationsDAO > CancelarReconciliacion() > " + response.Content);
                        ProvisionICDAO.ActualizarMensajeServiceLayerError(response.Content.ToString(), sociedad.base_datos, code);
                    }                    
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("InternalReconciliationsDAO > CancelarReconciliacion() > " + ex.Message);
            }

            return resultado;
        }

        private static InternalReconciliationsBean ArmarReconciliacion(CompanyBean sociedad, OperacionProvisionICBean Operacion)
        {
            //RECONCILIACION
            string monedaSocio = BusinessPartnersDAO.MonedaSocioNegocio(sociedad, MainProcess.mConn.urlServiceLayer, Operacion.SocioNegocio);


            InternalReconciliationsBean Reconcialiacion = new InternalReconciliationsBean();
            Reconcialiacion.CardOrAccount = "coaCard";
            Reconcialiacion.InternalReconciliationOpenTransRows = new List<Internalreconciliationopentransrow>();            

            Internalreconciliationopentransrow AProvision = new Internalreconciliationopentransrow();
            AProvision.CashDiscount = null;
            AProvision.CreditOrDebit = "codCredit"; 
            
            //if(Operacion.TipoOperacion == "C")
            //{
            if(monedaSocio == Constant.MONEDA_USD)
            {
                AProvision.ReconcileAmount = (Operacion.AsientoReversion.JournalEntryLines[0].FCDebit + Operacion.AsientoReversion.JournalEntryLines[0].FCCredit);
            }
            else
            {
                AProvision.ReconcileAmount = (Operacion.AsientoReversion.JournalEntryLines[0].Debit + Operacion.AsientoReversion.JournalEntryLines[0].Credit);
            }                
            //}
            //else
            //{
            //    if (monedaSocio == Constant.MONEDA_USD)
            //    {
            //        AProvision.ReconcileAmount = (Operacion.AsientoReversion.JournalEntryLines[0].FCDebit + Operacion.AsientoReversion.JournalEntryLines[0].FCCredit);
            //    }
            //    else
            //    {
            //        AProvision.ReconcileAmount = (Operacion.AsientoReversion.JournalEntryLines[0].Debit + Operacion.AsientoReversion.JournalEntryLines[0].Credit);
            //    }                    
            //}
            
            AProvision.Selected = "tYES";
            AProvision.ShortName = Operacion.AsientoProvision.JournalEntryLines[0].ShortName;
            AProvision.SrcObjAbs = Operacion.AsientoProvision.JdtNum;
            AProvision.SrcObjTyp = "30";
            AProvision.TransId = Operacion.AsientoProvision.JdtNum;
            AProvision.TransRowId = 0;
            Reconcialiacion.InternalReconciliationOpenTransRows.Add(AProvision);

            Internalreconciliationopentransrow AExtorno = new Internalreconciliationopentransrow();
            AExtorno.CashDiscount = null;
            AExtorno.CreditOrDebit = "codDebit";

            if (monedaSocio == Constant.MONEDA_USD)
            {
                AExtorno.ReconcileAmount = (Operacion.AsientoReversion.JournalEntryLines[0].FCDebit + Operacion.AsientoReversion.JournalEntryLines[0].FCCredit);
            }
            else
            {
                AExtorno.ReconcileAmount = (Operacion.AsientoReversion.JournalEntryLines[0].Debit + Operacion.AsientoReversion.JournalEntryLines[0].Credit);
            }
                
            AExtorno.Selected = "tYES";
            AExtorno.ShortName = Operacion.AsientoReversion.JournalEntryLines[0].ShortName;
            AExtorno.SrcObjAbs = Operacion.AsientoReversion.JdtNum;
            AExtorno.SrcObjTyp = "30";
            AExtorno.TransId = Operacion.AsientoReversion.JdtNum;
            AExtorno.TransRowId = 0;
            Reconcialiacion.InternalReconciliationOpenTransRows.Add(AExtorno);

            Reconcialiacion.ReconDate = Operacion.FechaReconciliacion.ToString("yyyy-MM-dd");// AsientoExtorno.ReferenceDate;

            return Reconcialiacion;
        }

        private static InternalReconciliationsCancelBean ArmarReconciliacionCancel(string numrecon)
        {
            InternalReconciliationsCancelBean Reconciliacion = new InternalReconciliationsCancelBean();

            Internalreconciliationparams param = new Internalreconciliationparams();
            param.ReconNum = numrecon;

            Reconciliacion.InternalReconciliationParams = param;
            //Reconciliacion.InternalReconciliationParams.ReconNum = numrecon;

            return Reconciliacion;
        }
    }    
}
