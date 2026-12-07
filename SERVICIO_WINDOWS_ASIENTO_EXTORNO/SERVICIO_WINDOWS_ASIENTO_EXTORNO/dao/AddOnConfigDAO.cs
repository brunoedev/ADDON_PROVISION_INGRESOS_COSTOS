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
    public class AddOnConfigDAO : RestCall
    {
        public static AddOnConfigBean obtenerConfiguracion(string url)
        {
            var mList = new List<AddOnConfigBean>();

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
                        MainProcess.log.Error("AddOnConfigDAO > obtenerConfiguracion() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("AddOnConfigDAO > obtenerConfiguracion() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("AddOnConfigDAO > obtenerConfiguracion() > " + ex.Message);
            }

            if (mList.Count == 0)
            {
                AddOnConfigBean config = new AddOnConfigBean();
                config.U_MSSIC_DIAVEN = 30;
                config.U_MSSIC_IGVCOS = "Y";
                mList.Add(config);
            }

            return mList.First();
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
            public Message message { get; set; } = new Message();
        }

        private class Message
        {
            public string lang { get; set; }
            public List<AddOnConfigBean> value { get; set; }
        }

        #endregion
    }
}
