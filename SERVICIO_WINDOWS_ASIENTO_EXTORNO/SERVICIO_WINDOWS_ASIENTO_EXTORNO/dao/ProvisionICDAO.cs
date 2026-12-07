using RestSharp;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity.ProvisionBean;
using SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.dao
{
    public class ProvisionICDAO : RestCall
    {
        public static List<EntradasCanceladas> ObtenerOperacionCanceladas(string url)
        {
            var mList = new List<EntradasCanceladas>();

            try
            {
                IRestResponse response = makeRequest(url, Method.GET);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        ResponseBeanx objResponse = SimpleJson.SimpleJson.DeserializeObject<ResponseBeanx>(response.Content);
                        if (objResponse.ResponseStatus.Equals(Constant.STATUS_SUCCESS))
                        {
                            if (objResponse.Response.message.value != null &&
                                objResponse.Response.message.value.Count > 0)
                                mList.AddRange(objResponse.Response.message.value);
                        }
                    }
                    else
                    {
                        MainProcess.log.Error("ProvisionCostoDAO > ObtenerOperacionCanceladas() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("ProvisionCostoDAO > ObtenerOperacionCanceladas() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvisionCostoDAO > ObtenerOperacionCanceladas() > " + ex.Message);
            }

            return mList;

        }
        public static List<ProvisionBean> obtenerProvision(string url)
        {
            var mList = new List<ProvisionBean>();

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
                        MainProcess.log.Error("ProvisionCostoDAO > obtenerProvision() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("ProvisionCostoDAO > obtenerProvision() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvisionCostoDAO > obtenerProvision() > " + ex.Message);
            }

            return mList;
        }        

        public static bool ActualizarOperacionFact(string url)
        {
            var res = true;

            try
            {

                IRestResponse response = makeRequest(url, Method.GET, null, null, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (!response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        string messageError = response.Content.ToString();
                        MainProcess.log.Error("ActualizarOperacionFact() > "  + response.Content);
                    }
                }
                else
                {
                    res = false;
                    MainProcess.log.Error("ActualizarOperacionFact() > " + response.Content);
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarOperacionFact() > " + ex.Message);
            }

            return res;
        }
       
        public static bool ActualizarOperacionCanceladas(string url)
        {
            var res = true;

            try
            {

                IRestResponse response = makeRequest(url, Method.GET, null, null, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (!response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        string messageError = response.Content.ToString();
                        MainProcess.log.Error("ActualizarOperacionCanceladas() > " + response.Content);
                    }
                }
                else
                {
                    res = false;
                    MainProcess.log.Error("ActualizarOperacionCanceladas() > " + response.Content);
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarOperacionCanceladas() > " + ex.Message);
            }

            return res;
        }

        public static bool ActualizarAsientoReversion(string url)
        {
            var res = true;

            try
            {

                IRestResponse response = makeRequest(url, Method.GET, null, null, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (!response.Content.Contains(Constant.STATUS_SUCCESS))
                    {
                        string messageError = response.Content.ToString();
                        MainProcess.log.Error("ActualizarAsientoReversion() > " + response.Content);
                    }
                }
                else
                {
                    res = false;
                    MainProcess.log.Error("ActualizarAsientoReversion() > " + response.Content);
                }

            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarAsientoReversion() > " + ex.Message);
            }

            return res;
        }

        public static bool ActualizarMensajeServiceLayerError(string respuesta, string sociedad, string codoper)
        {
            bool proceso = true;
            try
            {
                string mensaje = "";
                if(respuesta != "")
                {
                    ServiceLayerErrorBean objresp = JsonSerializer.Deserialize<ServiceLayerErrorBean>(respuesta);
                    if (objresp != null)
                    {
                        mensaje = objresp.error.message.value.ToString();
                    }
                }                

                ActualizarOperacionFact(MainProcess.mConn.urlGetUpdateOperError + "?database=" + sociedad + "&code=" + codoper + "&error=" + mensaje);
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ProvicionCosto > ActualizarMensajeError() > " + ex.Message);
                proceso = false;
            }

            return proceso;
        }

        #region MODEL_RESPONSE
        private class ResponseBean
        {
            public string ResponseStatus { get; set; }
            public string ResponseType { get; set; }
            public int ResponseCount { get; set; }
            public Response Response { get; set; }
        }

        private class ResponseBeanx
        {
            public string ResponseStatus { get; set; }
            public string ResponseType { get; set; }
            public int ResponseCount { get; set; }
            public Responsex Response { get; set; }
        }
        private class Response
        {
            public int code { get; set; }
            public Message message { get; set; }
        }

        private class Responsex
        {
            public int code { get; set; }
            public Messagex message { get; set; }
        }
        private class Message
        {
            public string lang { get; set; }
            public List<ProvisionBean> value { get; set; }
        }
        private class Messagex
        {
            public string lang { get; set; }
            public List<EntradasCanceladas> value { get; set; }
        }
        #endregion

    }




}
