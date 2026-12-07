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
    public class ProvisionIngresoCostoDAO : RestCall
    {
        public static ProvisionIngresoCostoBean BuscarProvision(string sessionId, string routeId, string urlSL, string codeIC)
        {
            //string numasiento = "";
            var mList = new List<ProvisionIngresoCostoBean>();
            var provision = new ProvisionIngresoCostoBean();
            try
            {
                //IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.PROVISON_IC + "?$filter=Code eq '" + codeIC + "' ", Method.GET, sessionId, routeId, null);
                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.PROVISON_IC + "('" + codeIC + "') ", Method.GET, sessionId, routeId, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains("Code"))
                    {
                        var Asiento = SimpleJson.SimpleJson.DeserializeObject<ProvisionIngresoCostoBean>(response.Content);
                        //ResponseBean objResponse = SimpleJson.SimpleJson.DeserializeObject<ResponseBean>(response.Content);
                        //mList = objResponse.value;
                        //provision = mList.Where(o => o.Code == codeIC).FirstOrDefault();
                    }
                }
                else
                {
                    MainProcess.log.Error("ProvisionIngresoCostoDAO > BuscarProvision() > " + response.Content);
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvisionIngresoCostoDAO > BuscarProvision() > " + ex.Message);
            }

            return provision;
        }

        //public static string ActualizarProvision(string sessionId, string routeId, string urlSL, ProvisionIngresoCostoBean provision, JournalEntriesBean AsientoExtorno, string sociomoneda, string tipoper)
        //{
        //    string numrec = "";

        //    try
        //    {
        //        IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.INTERNAL_RECONCILIATIONS, Method.POST, sessionId, routeId, Reconciliacion);
        //        if (response.StatusCode == System.Net.HttpStatusCode.Created)
        //        {
        //            JObject jObject = JObject.Parse(response.Content.ToString());
        //            numrec = jObject["ReconNum"].ToString().Trim();
        //        }
        //        else
        //        {
        //            numrec = "";
        //            MainProcess.log.Error("JournalEntriesDAO > RegistrarAsientoRev() > Document BusinessPartner " + " > " + response.Content);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MainProcess.log.Error("ProvicionCosto > RegistrarAsientoRev() > " + ex.Message);
        //    }

        //    return numrec;
        //}

        #region MODEL_RESPONSE
        //private class ResponseBean
        //{
        //    public string Rootobject { get; set; }
        //    public List<ProvisionIngresoCostoBean> value { get; set; }
        //}

        #endregion
    }
}
