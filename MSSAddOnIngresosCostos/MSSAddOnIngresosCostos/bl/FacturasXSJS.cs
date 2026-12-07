using MSSAddOnIngresosCostos.entity;
using MSSAddOnIngresosCostos.funciones;
using MSSAddOnIngresosCostos.modelos;
using MSSAddOnIngresosCostos.xsjs;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.bl
{
    public class FacturasXSJS : RestCall
    {
        public static List<FacturasXSJSDE> ConsultaFacturasXSJS(string url)
        {
            var mList = new List<FacturasXSJSDE>();

            try
            {
                IRestResponse response = makeRequest(url, Method.GET);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains(ListValues.STATUS_SUCCESS))
                    {
                        ResponseBean objResponse = SimpleJson.SimpleJson.DeserializeObject<ResponseBean>(response.Content);
                        if (objResponse.ResponseStatus.Equals(ListValues.STATUS_SUCCESS))
                        {
                            if (objResponse.Response.message.value != null &&
                                objResponse.Response.message.value.Count > 0)
                                mList.AddRange(objResponse.Response.message.value);
                        }
                    }
                    else
                    {
                        BarraEstado.mostrarError("Error al obtener los registros");
                    }
                }
                else
                {
                    BarraEstado.mostrarError("Error al obtener los registros");
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }

            return mList;
        }

        public static List<FacturaNotaOperacionDE> ListaFacturasXSJS(string periodo, string moneda, string tiporep, string usuario, string socio, string SimboloMonedaSOL, List<CentroCostoDE> lstCentroCosto)
        {
            if (usuario == "")
            {
                usuario = "0";
            }

            string url = ListValues.RUTA_XSJS_FACTURAS + "database=" + Aplicacion.SBO_Company.CompanyDB + "&periodo=" + periodo + "&moneda=" + moneda + "&tiporep=" + tiporep + "&usuario=" + usuario + "&socio=" + socio;

            List<FacturasXSJSDE> lstXSJS = new List<FacturasXSJSDE>();
            List<FacturaNotaOperacionDE> lstfacturaoperacion = new List<FacturaNotaOperacionDE>();
            lstXSJS = ConsultaFacturasXSJS(url);

            foreach (FacturasXSJSDE fact in lstXSJS)
            {
                FacturaNotaOperacionDE factura = new FacturaNotaOperacionDE();
                factura.DocEntryFact = fact.DocEntryFac.ToString();
                factura.DocEntryOper = fact.DocEntryDoc.ToString();
                factura.DocDate = fact.DocDate;
                factura.ItemCode = fact.ItemCode;
                factura.BaseSOL = Comunes.SetDecimal(fact.BaseSOL);
                factura.IgvSOL = Comunes.SetDecimal(fact.IgvSOL);
                factura.TotalSOL = Comunes.SetDecimal(fact.TotalSOL);
                factura.BaseUSD = Comunes.SetDecimal(fact.BaseUSD);
                factura.IgvUSD = Comunes.SetDecimal(fact.IgvUSD);
                factura.TotalUSD = Comunes.SetDecimal(fact.TotalUSD);
                factura.BaseLineFact = Convert.ToInt32(fact.BaseLine);
                factura.LineNumOper = Convert.ToInt32(fact.LineNum);

                lstfacturaoperacion.Add(factura);
            }

            return lstfacturaoperacion;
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
            public List<FacturasXSJSDE> value { get; set; }
        }
        #endregion
    }
}
