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
    class TipoCambioDAO : RestCall
    {
        public static Decimal obtenerTipoCambio(CompanyBean sociedad, string oper, string moneda)
        {
            decimal tipocambio = 0;
            try
            {
                TipoCambioBean objtipocambio = consultarTipoCambio(MainProcess.mConn.urlGetSelectRate + "?database=" + sociedad.base_datos + "&oper=" + oper + "&moneda=" + moneda);
                tipocambio = objtipocambio.Rate;
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("TipoCambioDAO > obtenerTipoCambio() > " + ex.Message);
            }

            return tipocambio;
        }

        public static Decimal obtenerTipoCambioxFecha(CompanyBean sociedad, string fecha)
        {
            decimal tipocambio = 0;
            try
            {
                TipoCambioBean objtipocambio = consultarTipoCambio(MainProcess.mConn.urlGetSelectRatexFecha + "?database=" + sociedad.base_datos + "&fecha=" + fecha);
                if(objtipocambio.Rate > 0)
                {
                    tipocambio = objtipocambio.Rate;
                }                
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("TipoCambioDAO > obtenerTipoCambio() > " + ex.Message);
            }

            return tipocambio;
        }

        private static TipoCambioBean consultarTipoCambio(string url)
        {
            TipoCambioBean objtipocambio = new TipoCambioBean();
            List<TipoCambioBean> mList = new List<TipoCambioBean>();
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

                            if(mList.Count > 0)
                            {
                                objtipocambio = mList.FirstOrDefault();
                            }
                            else
                            {
                                MainProcess.log.Error("TipoCambioDAO > consultarTipoCambio() > No se encontro el tipo de cambio > " + url);
                            }
                        }
                    }
                    else
                    {
                        MainProcess.log.Error("TipoCambioDAO > consultarTipoCambio() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("TipoCambioDAO > consultarTipoCambio() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("TipoCambioDAO > consultarTipoCambio() > " + ex.Message);
            }

            return objtipocambio;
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
            public List<TipoCambioBean> value { get; set; }
        }
        #endregion
    }
}
