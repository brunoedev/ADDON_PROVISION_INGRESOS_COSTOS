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
    class AdministrationDAO : RestCall
    {
        public static AdministrationBean obtenerDecimalesSAP(CompanyBean sociedad)
        {
            var mList = new List<AdministrationBean>();
            var admin = new AdministrationBean();
            string url = MainProcess.mConn.urlGetselectAdministration + "?database=" + sociedad.base_datos;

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

                            admin = mList.First();
                        }
                    }
                    else
                    {
                        MainProcess.log.Error("AdministrationDAO > obtenerDecimalesSAP() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("AdministrationDAO > obtenerDecimalesSAP() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("AdministrationDAO > obtenerDecimalesSAP() > " + ex.Message);
            }

            return admin;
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
            public List<AdministrationBean> value { get; set; }
        }

        #endregion
    }
}
