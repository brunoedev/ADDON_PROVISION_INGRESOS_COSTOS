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
    public class BusinessPartnersDAO : RestCall
    {
        public static string MonedaSocioNegocio(CompanyBean sociedad, string urlSL, string codsocio)
        {
            string Moneda = "";
            try
            {
                BusinessPartnersBean SocioNegocio = BuscarSocioNegocio(sociedad, urlSL, codsocio);
                if(SocioNegocio != null)
                {
                    Moneda = SocioNegocio.Currency;
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("BusinessPartnersDAO > BuscarSocioNegocio() > " + ex.Message);
            }

            return Moneda;
        }
        public static BusinessPartnersBean BuscarSocioNegocio(CompanyBean sociedad, string urlSL, string codsocio)
        {
            //string numasiento = "";
            var mList = new List<BusinessPartnersBean>();
            BusinessPartnersBean SocioNegocio = null;// = new BusinessPartnersBean();
            try
            {

                IRestResponse response = makeRequest(Util.castURL(urlSL, "/") + Constant.BUSINESSPARTNERS + "('" + codsocio + "') ", Method.GET, sociedad.sessionId, sociedad.routeId, null);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (response.Content.Contains("CardCode"))
                    {
                        SocioNegocio = SimpleJson.SimpleJson.DeserializeObject<BusinessPartnersBean>(response.Content);
                    }
                    else
                    {
                        MainProcess.log.Error("BusinessPartnersDAO > BuscarSocioNegocio() > No se encontro el asiento:" + codsocio);
                    }
                }
                else
                {
                    MainProcess.log.Error("BusinessPartnersDAO > BuscarSocioNegocio() > " + response.Content);
                }
            }
            catch (Exception ex)
            {
                MainProcess.log.Error("BusinessPartnersDAO > BuscarSocioNegocio() > " + ex.Message);
            }

            return SocioNegocio;
        }
    }
}
