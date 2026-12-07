using RestSharp;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.dao
{
    public class CompanyDAO : RestCall
    {
        public static List<CompanyBean> obtenerSociedades()
        {
            string root = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            //var mlist = new List<CompanyBean>();
            List<CompanyBean> Sociedades = new List<CompanyBean>();
            try
            {
                //IRestResponse response = makeRequest(url, Method.GET);
                //if (response.StatusCode == System.Net.HttpStatusCode.OK)
                //{
                //    if (response.Content.Contains(Constant.STATUS_SUCCESS))
                //    {
                //        ResponseBean objResponse = SimpleJson.SimpleJson.DeserializeObject<ResponseBean>(response.Content);
                //        if (objResponse.ResponseStatus.Equals(Constant.STATUS_SUCCESS))
                //        {
                //            if (objResponse.Response.message.value != null &&
                //                objResponse.Response.message.value.Count > 0)
                //                mlist.AddRange(objResponse.Response.message.value);
                //        }
                //    }
                //}
                //Sociedad = new CompanyBean();
                string text = File.ReadAllText(string.Format(@"{0}{1}", root, "/Sociedades.json"));
                Sociedades = JsonSerializer.Deserialize<List<CompanyBean>>(text);
                //MainProcess.log.Info(text);
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("CompanyDAO > obtenerSociedades() > " + ex.Message);
            }

            return Sociedades;
        }
    }

    #region MODEL_RESPONSE
    public class ResponseBean
    {
        public string ResponseStatus { get; set; }
        public string ResponseType { get; set; }
        public int ResponseCount { get; set; }
        public Response Response { get; set; }
    }

    public class Response
    {
        public int code { get; set; }
        public Message message { get; set; }
    }

    public class Message
    {
        public string lang { get; set; }
        public List<CompanyBean> value { get; set; }
    }
    #endregion
}
