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
    public class OperacionesXSJS : RestCall
    {
        public static List<OperacionXSJSDE> ConsultaOperacionesXSJS(string url)
        {
            var mList = new List<OperacionXSJSDE>();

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
                        BarraEstado.mostrarError(string.Format("Error al obtener los registros: {0}", response.Content.ToString()));
                    }
                }
                else
                {
                    BarraEstado.mostrarError(string.Format("Error al obtener los registros: {0}", response.Content.ToString()));
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }

            return mList;
        }
        public static List<OperacionDE> ListaOperacionesXSJSxEntrada(string anio, string mes, string moneda, string tiporep, string usuario, string socio, string SimboloMonedaSOL, List<CentroCostoDE> lstCentroCosto, string docentryentrada)
        {
            string url = ListValues.RUTA_XSJS_DOCUMENTOSENTRADA + "database=" + Aplicacion.SBO_Company.CompanyDB + "&anio=" + anio + "&mes=" + mes + "&moneda=" + moneda + "&tiporep=" + tiporep + "&usuario=" + usuario + "&socio=" + socio + "&docentryentrada=" + docentryentrada;

            List<OperacionXSJSDE> lstXSJS = new List<OperacionXSJSDE>();
            List<OperacionDE> lstoperacionedetalle = new List<OperacionDE>();
            lstXSJS = ConsultaOperacionesXSJS(url);

            var listFilter = lstXSJS.Where(x => x.InvntItem != "Y").ToList();

            foreach (OperacionXSJSDE oper in listFilter)
            {
                //if (oper.InvntItem != "Y")
                //{
                OperacionDE OperDet = new OperacionDE();
                OperDet.code = oper.Code;
                OperDet.periodo = oper.U_MSSIC_PERIO.ToString();
                OperDet.registro = oper.U_MSSIC_ESREG;
                OperDet.docentrydoc = oper.U_MSSIC_NUMOP.ToString();
                OperDet.numdoc = oper.U_MSSIC_NUMDO.ToString();
                OperDet.tipodoc = oper.U_MSSIC_TDOCU;
                OperDet.clieprov = oper.U_MSSIC_CCLPR;
                OperDet.razonsocial = oper.CardName;
                OperDet.itemdescripcion = oper.ItemName;
                OperDet.moneda = oper.U_MSSIC_MONED;
                OperDet.fechadoc = oper.U_MSSIC_FEDOC;
                OperDet.fechaconta = oper.U_MSSIC_FECONT;
                OperDet.fechadev = oper.U_MSSIC_FEDEV;
                OperDet.monto_sol = Comunes.SetDecimal(oper.U_MSSIC_MONTON);
                OperDet.base_imp_sol = Comunes.SetDecimal(oper.U_MSSIC_BASEIN);
                OperDet.igv_sol = Comunes.SetDecimal(oper.U_MSSIC_MOIGVN);
                OperDet.saldo_sol = OperDet.base_imp_sol;
                OperDet.igv_saldo_sol = OperDet.igv_sol;

                if (OperDet.moneda == SimboloMonedaSOL)
                {
                    OperDet.monto_usd = 0;
                    OperDet.base_imp_usd = 0;
                    OperDet.igv_usd = 0;
                }
                else
                {
                    OperDet.monto_usd = Comunes.SetDecimal(oper.U_MSSIC_MONTOE);
                    OperDet.base_imp_usd = Comunes.SetDecimal(oper.U_MSSIC_BASEIE);
                    OperDet.igv_usd = Comunes.SetDecimal(oper.U_MSSIC_MOIGVE);
                    OperDet.saldo_usd = OperDet.base_imp_usd;
                    OperDet.igv_saldo_usd = OperDet.igv_usd;
                }

                OperDet.AcctCode = oper.AcctCode;
                OperDet.OcrCode = oper.OcrCode;
                OperDet.OcrCode2 = oper.OcrCode2;
                OperDet.OcrCode3 = oper.OcrCode3;
                OperDet.OcrCode4 = oper.OcrCode4;
                OperDet.OcrCode5 = oper.OcrCode5;
                OperDet.OcrDescripcion = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode);
                OperDet.OcrDescripcion2 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode2);
                OperDet.OcrDescripcion3 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode3);
                OperDet.OcrDescripcion4 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode4);
                OperDet.OcrDescripcion5 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode5);
                OperDet.Project = oper.Project;
                OperDet.procesado = oper.U_MSSIC_PROCE;
                OperDet.estado = oper.U_MSSIC_ESTAD;
                OperDet.asiento = oper.U_MSSIC_NASIE;
                //OperDet.asientorev = oper.U_MSSIC_NASIER;
                OperDet.comentario = oper.U_MSSIC_COMEN;
                OperDet.usuario_doc = oper.U_MSSIC_USUDO;
                OperDet.inventariable = oper.InvntItem;
                OperDet.itemcode = oper.ItemCode;
                OperDet.tipomovimiento = oper.U_MSS_TIP;
                OperDet.comentariodoc = oper.Comments;
                OperDet.doc_reference1 = oper.U_SYP_REFERENCE1;
                OperDet.doc_reference2 = oper.U_SYP_REFERENCE2;
                OperDet.doc_reference3 = oper.U_SYP_REFERENCE3;
                OperDet.linenum = Convert.ToInt32(oper.LineNum);
                OperDet.DocStatus = oper.DocStatus;
                OperDet.CANCELED = oper.CANCELED == "Y" ? true : false;
                OperDet.incluirenlista = true;
                lstoperacionedetalle.Add(OperDet);
                //}
            }

            return lstoperacionedetalle;
        }

        public static List<OperacionDE> ListaOperacionesXSJS(string periodo, string moneda, string tiporep, string usuario, string socio, string SimboloMonedaSOL, List<CentroCostoDE> lstCentroCosto)
        {
            string url = ListValues.RUTA_XSJS_DOCUMENTOS + "database=" + Aplicacion.SBO_Company.CompanyDB + "&periodo=" + periodo + "&moneda=" + moneda + "&tiporep=" + tiporep + "&usuario=" + usuario + "&socio=" + socio;

            List<OperacionXSJSDE> lstXSJS = new List<OperacionXSJSDE>();
            List<OperacionDE> lstoperacionedetalle = new List<OperacionDE>();

            lstXSJS = ConsultaOperacionesXSJS(url);

            try
            {
                foreach (OperacionXSJSDE oper in lstXSJS)
                {
                    OperacionDE OperDet = new OperacionDE();
                    OperDet.code = oper.Code;
                    OperDet.periodo = oper.U_MSSIC_PERIO.ToString();
                    OperDet.registro = oper.U_MSSIC_ESREG;
                    OperDet.docentrydoc = oper.U_MSSIC_NUMOP.ToString();
                    OperDet.numdoc = oper.U_MSSIC_NUMDO.ToString();
                    OperDet.tipodoc = oper.U_MSSIC_TDOCU;
                    OperDet.clieprov = oper.U_MSSIC_CCLPR;
                    OperDet.razonsocial = oper.CardName;
                    OperDet.itemdescripcion = oper.ItemName;
                    OperDet.moneda = oper.U_MSSIC_MONED;
                    OperDet.fechadoc = oper.U_MSSIC_FEDOC;
                    OperDet.fechaconta = oper.U_MSSIC_FECONT;
                    OperDet.fechadev = oper.U_MSSIC_FEDEV;
                    OperDet.monto_sol = Comunes.SetDecimal(oper.U_MSSIC_MONTON);
                    OperDet.base_imp_sol = Comunes.SetDecimal(oper.U_MSSIC_BASEIN);
                    OperDet.igv_sol = Comunes.SetDecimal(oper.U_MSSIC_MOIGVN);
                    OperDet.saldo_sol = OperDet.base_imp_sol;
                    OperDet.igv_saldo_sol = OperDet.igv_sol;

                    if (OperDet.moneda == SimboloMonedaSOL)
                    {
                        OperDet.monto_usd = 0;
                        OperDet.base_imp_usd = 0;
                        OperDet.igv_usd = 0;
                    }
                    else
                    {
                        OperDet.monto_usd = Comunes.SetDecimal(oper.U_MSSIC_MONTOE);
                        OperDet.base_imp_usd = Comunes.SetDecimal(oper.U_MSSIC_BASEIE);
                        OperDet.igv_usd = Comunes.SetDecimal(oper.U_MSSIC_MOIGVE);
                        OperDet.saldo_usd = OperDet.base_imp_usd;
                        OperDet.igv_saldo_usd = OperDet.igv_usd;
                    }

                    OperDet.AcctCode = oper.AcctCode;
                    OperDet.OcrCode = oper.OcrCode;
                    OperDet.OcrCode2 = oper.OcrCode2;
                    OperDet.OcrCode3 = oper.OcrCode3;
                    OperDet.OcrCode4 = oper.OcrCode4;
                    OperDet.OcrCode5 = oper.OcrCode5;
                    OperDet.OcrDescripcion = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode);
                    OperDet.OcrDescripcion2 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode2);
                    OperDet.OcrDescripcion3 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode3);
                    OperDet.OcrDescripcion4 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode4);
                    OperDet.OcrDescripcion5 = Comunes.SetCentroCostoDescripcion(lstCentroCosto, oper.OcrCode5);
                    OperDet.Project = oper.Project;
                    OperDet.procesado = oper.U_MSSIC_PROCE;
                    OperDet.estado = oper.U_MSSIC_ESTAD;
                    OperDet.asiento = oper.U_MSSIC_NASIE;
                    //OperDet.asientorev = oper.U_MSSIC_NASIER;
                    OperDet.comentario = oper.U_MSSIC_COMEN;
                    OperDet.usuario_doc = oper.U_MSSIC_USUDO;
                    OperDet.inventariable = oper.InvntItem;
                    OperDet.itemcode = oper.ItemCode;
                    OperDet.tipomovimiento = oper.U_MSS_TIP;
                    OperDet.comentariodoc = oper.Comments;
                    OperDet.doc_reference1 = oper.U_SYP_REFERENCE1;
                    OperDet.doc_reference2 = oper.U_SYP_REFERENCE2;
                    OperDet.doc_reference3 = oper.U_SYP_REFERENCE3;
                    OperDet.linenum = Convert.ToInt32(oper.LineNum);
                    OperDet.DocStatus = oper.DocStatus;
                    OperDet.CANCELED = oper.CANCELED == "Y" ? true : false;
                    OperDet.incluirenlista = true;
                    OperDet.fechaVuelo = oper.U_MSS_FVUE;
                    lstoperacionedetalle.Add(OperDet);
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }


            return lstoperacionedetalle;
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
            public List<OperacionXSJSDE> value { get; set; }
        }
        #endregion
    }
}
