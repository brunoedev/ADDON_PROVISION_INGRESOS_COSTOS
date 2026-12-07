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
    public class AsientoDAO : RestCall
    {
        public static bool ValidaAsientoActivo(CompanyBean sociedad, string idasiento)
        {
            bool estado = true;
            try
            {
                List<AsientoBean> lstAsiento = ListaAsiento(MainProcess.mConn.urlGetAsientoCancelado + "?database=" + sociedad.base_datos + "&nroasiento=" + idasiento);
                if(lstAsiento.Count > 0)
                {
                    estado = false;
                }

                if(estado)
                {
                    estado = ValidarSaldoAsiento(sociedad, idasiento);
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error(string.Format("AsientoDAO > ValidaAsientoActivo() > Sociedad:{0} Asiento:{1} Error:{2}", sociedad.base_datos, idasiento, ex.Message));
            }

            return estado;
        }

        public static bool ValidarSaldoAsiento(CompanyBean sociedad, string idasiento)
        {
            bool procesar = true;
            try
            {
                List<AsientoDetalleBean> lstAsientoDetalle = new List<AsientoDetalleBean>();
                lstAsientoDetalle.AddRange(AsientoDetalleDAO.ListaAsientoDetalle(MainProcess.mConn.urlGetAsientoDetalle + "?database=" + sociedad.base_datos + "&nroasiento=" + idasiento));

                decimal MontoPendienteAsientoProv = lstAsientoDetalle.Where(o => o.Line_ID == 0).Sum(x => x.BalDueCred) + lstAsientoDetalle.Where(o => o.Line_ID == 0).Sum(x => x.BalDueDeb);

                if (MontoPendienteAsientoProv == 0)
                {
                    procesar = false;
                }
                //decimal MontoPagoUltimaFactura = Operacion.DocumentoPago.DocTotal;

                //DiferenciaCambio = MontoPendienteAsientoProv - MontoPagoUltimaFactura;
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("ObtenerDiferenciaCambio > " + ex.Message);
            }

            return procesar;
        }

        public static string ValidaAsientoExtorno(CompanyBean sociedad, string idasiento)
        {
            string TransIdAsientoExtorno = string.Empty;
            try
            {
                List<AsientoBean> lstAsiento = ListaAsiento(MainProcess.mConn.urlGetAsientoExtorno + "?database=" + sociedad.base_datos + "&nroasiento=" + idasiento);
                if (lstAsiento.Count > 0)
                {                    
                    foreach (AsientoBean objasiento in lstAsiento)
                    {
                        bool validacion = ValidarSaldoAsiento(sociedad, objasiento.TransId.ToString());
                        if (validacion)
                        {
                            TransIdAsientoExtorno = objasiento.TransId.ToString();
                        }
                    }
                    //TransIdAsientoExtorno = lstAsiento.Select(x=>x.TransId).FirstOrDefault().ToString();
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error(string.Format("AsientoDAO > ValidaAsientoActivo() > Sociedad:{0} Asiento:{1} Error:{2}", sociedad.base_datos, idasiento, ex.Message));
            }

            return TransIdAsientoExtorno;
        }

        public static List<AsientoBean> ListaAsiento(string url)
        {
            var mList = new List<AsientoBean>();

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
                        MainProcess.log.Error("AsientoDAO > ListaAsiento() > " + response.Content.ToString());
                    }
                }
                else
                {
                    MainProcess.log.Error("AsientoDAO > ListaAsiento() > Error al ejecutar el servicio");
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("AsientoDAO > ListaAsiento() > " + ex.Message);
            }

            return mList;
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
            public List<AsientoBean> value { get; set; }
        }
        #endregion
    }
}
