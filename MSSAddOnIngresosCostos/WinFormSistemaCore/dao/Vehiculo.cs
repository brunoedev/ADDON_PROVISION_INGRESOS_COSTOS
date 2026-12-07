using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormSistemaCore.entidades;
using WinFormSistemaCore.util;

namespace WinFormSistemaCore.dao
{
    public class Vehiculo : RestCall
    {
        public List<VehiculoET> obtenerVehiculos(string url)
        {
            var mList = new List<VehiculoET>();
            try
            {
                var response = makeRequest(url, Method.GET);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var objResponse = SimpleJson.DeserializeObject<ResponseET<VehiculoET>>(response.Content);
                    if (objResponse.ResponseCount > 0)
                         mList.AddRange(objResponse.Response);
                }
            }
            catch (Exception ex)
            {
                //escribir en log
            }

            return mList;
        }
    }
}
