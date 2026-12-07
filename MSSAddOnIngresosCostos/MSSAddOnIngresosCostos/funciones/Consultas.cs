using MSSAddOnIngresosCostos.entity;
using MSSAddOnIngresosCostos.modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.funciones
{
    // Consultas comunes hacia la BD
    public class Consultas
    {
        public static bool consultarSiExiste(string query)
        {
            SAPbobsCOM.Recordset oRS = null;
            var res = true;
            try
            {
                oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery(query);

                if (oRS.RecordCount < 1)
                    res = false;
            }
            catch (Exception ex)
            {
                res = false;
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if(oRS != null)
                {
                    Comunes.LiberarObjetoGenerico(oRS);
                }                
            }
            return res;
        }

        public static bool ejecutar(string query)
        {
            SAPbobsCOM.Recordset oRS = null;
            var res = true;
            try
            {
                oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery(query);
            }
            catch (Exception ex)
            {
                res = false;
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (oRS != null)
                {
                    Comunes.LiberarObjetoGenerico(oRS);
                }
            }
            return res;
        }

        public static string obtenerValor(string query)
        {
            SAPbobsCOM.Recordset oRS = null;
            var res = string.Empty;
            try
            {
                oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery(query);

                if (oRS.RecordCount > 0)
                    res = oRS.Fields.Item(0).Value.ToString().Trim();
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (oRS != null)
                {
                    Comunes.LiberarObjetoGenerico(oRS);
                }
            }

            return res;
        }

        public static ReporteOperacionPICDE ListaReporteOperacionConsilidado(string tiporep, string vencido, string tipoprov, string periodo, string moneda, string estado, int CantidadDecimalesGeneral)
        {
            ReporteOperacionPICDE reporte = new ReporteOperacionPICDE();
            reporte.lstRepOperacionCab = new List<ReporteOperacionDE>();
            reporte.lstRepOperacionDet = new List<ReporteOperacionDE>();

            List<ReporteOperacionDE> ListaOperacionCab = new List<ReporteOperacionDE>();
            List<ReporteOperacionDE> ListaOperacionDet = new List<ReporteOperacionDE>();

            SAPbobsCOM.Recordset mRS = null;
            try
            {
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                periodo = periodo == "T" ? "0" : periodo;

                if(tiporep == "E")
                {
                    mRS.DoQuery("CALL MSS_IC_REP_DET_ERROR ('" + tipoprov + "'," + periodo + ",'" + moneda + "','" + estado + "')");
                }
                else
                {
                    mRS.DoQuery("CALL MSS_IC_REP_DET_PROVISION ('" + tipoprov + "'," + periodo + ",'" + moneda + "','" + estado + "','" + vencido + "')");
                }
                
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        ReporteOperacionDE DetalleOperacion = new ReporteOperacionDE();
                        DetalleOperacion.code = mRS.Fields.Item("Code").Value.ToString();
                        DetalleOperacion.provision = mRS.Fields.Item("U_MSSIC_PROIC").Value.ToString();
                        DetalleOperacion.docentry = mRS.Fields.Item("U_MSSIC_NUMOP").Value.ToString();
                        DetalleOperacion.docnum = mRS.Fields.Item("U_MSSIC_DOCNUM").Value.ToString();
                        DetalleOperacion.codsocio = mRS.Fields.Item("U_MSSIC_CCLPR").Value.ToString();
                        DetalleOperacion.nombresocio = mRS.Fields.Item("U_MSSIC_DCLPR").Value.ToString();
                        DetalleOperacion.fechadocumento = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDOC").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();
                        DetalleOperacion.monto_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTON").Value.ToString());
                        DetalleOperacion.saldo_sol = decimal.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDON").Value.ToString()), CantidadDecimalesGeneral);
                        DetalleOperacion.igv_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVN").Value.ToString());
                        DetalleOperacion.monto_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTOE").Value.ToString());
                        DetalleOperacion.saldo_usd = decimal.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDOE").Value.ToString()), CantidadDecimalesGeneral);
                        DetalleOperacion.igv_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVE").Value.ToString());
                        DetalleOperacion.estado = mRS.Fields.Item("U_MSSIC_ESTAD").Value.ToString();
                        DetalleOperacion.asiento = mRS.Fields.Item("U_MSSIC_NASIE").Value.ToString();
                        DetalleOperacion.asientorev = mRS.Fields.Item("U_MSSIC_NASIER").Value.ToString();
                        DetalleOperacion.reconciliacion = mRS.Fields.Item("U_MSSIC_NRECOM").Value.ToString();
                        DetalleOperacion.comentario = mRS.Fields.Item("U_MSSIC_COMEN").Value.ToString();
                        DetalleOperacion.tipodoc = mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString();
                        DetalleOperacion.comentario2 = mRS.Fields.Item("U_MSSIC_COMEN2").Value.ToString();
                        DetalleOperacion.usuario = mRS.Fields.Item("U_MSSIC_USUARIO").Value.ToString();
                        DetalleOperacion.descripcionarticulo = mRS.Fields.Item("U_MSSIC_DSCRIP").Value.ToString();
                        DetalleOperacion.cuentamayor = mRS.Fields.Item("U_MSSIC_CTAMAY").Value.ToString();
                        DetalleOperacion.fechacontabilizacion = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECONT").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.fechavencimiento = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDEV").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.centrocosto1 = mRS.Fields.Item("U_MSSIC_OCRCD").Value.ToString();
                        DetalleOperacion.centrocosto2 = mRS.Fields.Item("U_MSSIC_OCRCD2").Value.ToString();
                        DetalleOperacion.centrocosto3 = mRS.Fields.Item("U_MSSIC_OCRCD3").Value.ToString();
                        DetalleOperacion.centrocosto4 = mRS.Fields.Item("U_MSSIC_OCRCD4").Value.ToString();
                        DetalleOperacion.centrocosto5 = mRS.Fields.Item("U_MSSIC_OCRCD5").Value.ToString();
                        DetalleOperacion.proyecto = mRS.Fields.Item("U_MSSIC_PROJC").Value.ToString();
                        if (mRS.Fields.Item("U_MSSIC_CODFA").Value.ToString() != "")
                        {
                            DetalleOperacion.codfactura = mRS.Fields.Item("U_MSSIC_CODFA").Value.ToString();
                            //if (mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString() == "" || mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString() == "null" || mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString() == "-")
                            //{
                            //    DetalleOperacion.foliofactura = ObtenerFolioFactura(DetalleOperacion.tipodoc, DetalleOperacion.codfactura);
                            //}
                            //else
                            //{
                                DetalleOperacion.foliofactura = mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString();
                            //}

                            DetalleOperacion.fechafactura = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECFA").Value.ToString("yyyyMMdd"), "0000");
                            DetalleOperacion.usuariofactura = mRS.Fields.Item("U_MSSIC_USUFA").Value.ToString();
                        }
                        else
                        {
                            DetalleOperacion.codfactura = "";
                        }
                        DetalleOperacion.fechareversion = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FREVE").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.vencido = mRS.Fields.Item("U_MSSIC_VENCI").Value.ToString() == "Y" ? true : false;
                        DetalleOperacion.cancelado = mRS.Fields.Item("U_MSSIC_CANCEL").Value.ToString() == "Y" ? true : false;
                        DetalleOperacion.fechacancelacion = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECAN").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.asientocancelado = mRS.Fields.Item("U_MSSIC_ASICAN").Value.ToString() == "Y" ? true : false;
                        DetalleOperacion.mensajeerror = mRS.Fields.Item("U_MSSIC_ERROR").Value.ToString();                        
                        DetalleOperacion.periodo = mRS.Fields.Item("U_MSSIC_PERIO").Value.ToString();
                        ListaOperacionDet.Add(DetalleOperacion);
                        mRS.MoveNext();
                    }
                }

                if(ListaOperacionDet.Count > 0)
                {
                    ListaOperacionCab = ListaOperacionDet
                        //.Where(x => x.saldo_sol > 0 || x.saldo_usd > 0)
                    .GroupBy(l => l.code)
                    .Select(cl => new ReporteOperacionDE
                    {
                        code = cl.First().code,
                        provision = cl.First().provision,
                        periodo = cl.First().periodo,
                        docentry = cl.First().docentry,
                        docnum = cl.First().docnum,
                        codsocio = cl.First().codsocio,
                        nombresocio = cl.First().nombresocio,
                        fechadocumento = cl.First().fechadocumento,
                        moneda = cl.First().moneda,
                        monto_sol = cl.Sum(x => x.monto_sol),
                        saldo_sol = cl.Sum(x => x.saldo_sol),
                        igv_sol = cl.Sum(x => x.igv_sol),
                        monto_usd = cl.Sum(x => x.monto_usd),
                        saldo_usd = cl.Sum(x => x.saldo_usd),
                        igv_usd = cl.Sum(x => x.igv_usd),
                        estado = cl.First().estado,
                        asiento = cl.First().asiento,
                        asientorev = cl.First().asientorev,
                        reconciliacion = cl.First().reconciliacion,
                        comentario = cl.First().comentario,
                        tipodoc = cl.First().tipodoc,
                        comentario2 = cl.First().comentario2,
                        usuario = cl.First().usuario,
                        descripcionarticulo = cl.First().descripcionarticulo,
                        cuentamayor = cl.First().cuentamayor,
                        fechacontabilizacion = cl.First().fechacontabilizacion,
                        fechavencimiento = cl.First().fechavencimiento,
                        centrocosto1 = cl.First().centrocosto1,
                        centrocosto2 = cl.First().centrocosto2,
                        centrocosto3 = cl.First().centrocosto3,
                        centrocosto4 = cl.First().centrocosto4,
                        centrocosto5 = cl.First().centrocosto5,
                        proyecto = cl.First().proyecto,
                        codfactura = cl.First().codfactura,
                        foliofactura = cl.First().foliofactura,
                        fechafactura = cl.First().fechafactura,
                        usuariofactura = cl.First().usuariofactura,
                        fechareversion = cl.First().fechareversion,
                        vencido = cl.First().vencido,
                        cancelado = cl.First().cancelado,
                        asientocancelado = cl.First().asientocancelado,
                        fechacancelacion = cl.First().fechacancelacion,
                        codarticulo = cl.First().codarticulo,
                        descrpcionarticulo = cl.First().descrpcionarticulo,
                        tipomovimiento = cl.First().tipomovimiento,
                        mensajeerror = cl.First().mensajeerror,
                        linenum = cl.First().linenum
                    }).ToList();

                    foreach(ReporteOperacionDE opecab in ListaOperacionCab)
                    {
                        if (opecab.codfactura != "")
                        {                            
                            if (opecab.foliofactura == "" || opecab.foliofactura == "null" || opecab.foliofactura == "-")
                            {
                                opecab.foliofactura = ObtenerFolioFactura(opecab.tipodoc, opecab.codfactura);
                            }                            
                        }                        
                    }
                }

                reporte.lstRepOperacionCab = ListaOperacionCab;
                reporte.lstRepOperacionDet = ListaOperacionCab;
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }

            return reporte;
        }
        public static List<ReporteOperacionDE> ListaReporteOperacion(string tipoprov, string periodo, string moneda, string estado, int CantidadDecimalesGeneral)
        {
            List<ReporteOperacionDE> ListaOperacion = new List<ReporteOperacionDE>();
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery("CALL MSS_IC_REP_PROV_ING_COS ('"+tipoprov+"'," + periodo + ",'" + moneda + "','" + estado + "')");
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        ReporteOperacionDE DetalleOperacion = new ReporteOperacionDE();
                        DetalleOperacion.code = mRS.Fields.Item("Code").Value.ToString();
                        DetalleOperacion.provision = mRS.Fields.Item("U_MSSIC_PROIC").Value.ToString();
                        DetalleOperacion.docentry = mRS.Fields.Item("U_MSSIC_NUMOP").Value.ToString();
                        DetalleOperacion.docnum = mRS.Fields.Item("U_MSSIC_DOCNUM").Value.ToString();
                        DetalleOperacion.codsocio = mRS.Fields.Item("U_MSSIC_CCLPR").Value.ToString();
                        DetalleOperacion.nombresocio = mRS.Fields.Item("U_MSSIC_DCLPR").Value.ToString();
                        DetalleOperacion.fechadocumento = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDOC").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();
                        DetalleOperacion.monto_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTON").Value.ToString());
                        DetalleOperacion.saldo_sol = decimal.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDON").Value.ToString()), CantidadDecimalesGeneral);
                        DetalleOperacion.igv_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVN").Value.ToString());
                        DetalleOperacion.monto_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTOE").Value.ToString());
                        DetalleOperacion.saldo_usd = decimal.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDOE").Value.ToString()), CantidadDecimalesGeneral);
                        DetalleOperacion.igv_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVE").Value.ToString());
                        DetalleOperacion.estado = mRS.Fields.Item("U_MSSIC_ESTAD").Value.ToString();
                        DetalleOperacion.asiento = mRS.Fields.Item("U_MSSIC_NASIE").Value.ToString();
                        DetalleOperacion.asientorev = mRS.Fields.Item("U_MSSIC_NASIER").Value.ToString();
                        DetalleOperacion.reconciliacion = mRS.Fields.Item("U_MSSIC_NRECOM").Value.ToString();
                        DetalleOperacion.comentario = mRS.Fields.Item("U_MSSIC_COMEN").Value.ToString();
                        DetalleOperacion.tipodoc = mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString();
                        DetalleOperacion.comentario2 = mRS.Fields.Item("U_MSSIC_COMEN2").Value.ToString();
                        DetalleOperacion.usuario = mRS.Fields.Item("U_MSSIC_USUARIO").Value.ToString();
                        DetalleOperacion.descripcionarticulo = mRS.Fields.Item("U_MSSIC_DSCRIP").Value.ToString();
                        DetalleOperacion.cuentamayor = mRS.Fields.Item("U_MSSIC_CTAMAY").Value.ToString();
                        DetalleOperacion.fechacontabilizacion = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECONT").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.fechavencimiento = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDEV").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.centrocosto1 = mRS.Fields.Item("U_MSSIC_OCRCD").Value.ToString();
                        DetalleOperacion.centrocosto2 = mRS.Fields.Item("U_MSSIC_OCRCD2").Value.ToString();
                        DetalleOperacion.centrocosto3 = mRS.Fields.Item("U_MSSIC_OCRCD3").Value.ToString();
                        DetalleOperacion.centrocosto4 = mRS.Fields.Item("U_MSSIC_OCRCD4").Value.ToString();
                        DetalleOperacion.centrocosto5 = mRS.Fields.Item("U_MSSIC_OCRCD5").Value.ToString();
                        DetalleOperacion.proyecto = mRS.Fields.Item("U_MSSIC_PROJC").Value.ToString();
                        if (mRS.Fields.Item("U_MSSIC_CODFA").Value.ToString() != "")
                        {
                            DetalleOperacion.codfactura = mRS.Fields.Item("U_MSSIC_CODFA").Value.ToString();
                            if (mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString() == "" || mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString() == "null" || mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString() == "-")
                            {
                                DetalleOperacion.foliofactura = ObtenerFolioFactura(DetalleOperacion.tipodoc, DetalleOperacion.codfactura);
                            }
                            else
                            {
                                DetalleOperacion.foliofactura = mRS.Fields.Item("U_MSSIC_FOLFA").Value.ToString();
                            }

                            DetalleOperacion.fechafactura = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECFA").Value.ToString("yyyyMMdd"), "0000");
                            DetalleOperacion.usuariofactura = mRS.Fields.Item("U_MSSIC_USUFA").Value.ToString();
                        }
                        else
                        {
                            DetalleOperacion.codfactura = "";
                        }
                        DetalleOperacion.fechareversion = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FREVE").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.vencido = mRS.Fields.Item("U_MSSIC_VENCI").Value.ToString() == "Y" ? true: false;
                        DetalleOperacion.cancelado = mRS.Fields.Item("U_MSSIC_CANCEL").Value.ToString() == "Y" ? true: false;
                        DetalleOperacion.fechacancelacion = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECAN").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.asientocancelado = mRS.Fields.Item("U_MSSIC_ASICAN").Value.ToString() == "Y" ? true : false;
                        DetalleOperacion.mensajeerror = mRS.Fields.Item("U_MSSIC_ERROR").Value.ToString();
                        ListaOperacion.Add(DetalleOperacion);
                        mRS.MoveNext();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return ListaOperacion;
        }

        public static List<ReporteOperacionDE> ListaReporteOperacionDetalle(string tipoprov, string periodo, string moneda, string estado, int CantidadDecimalesGeneral)
        {
            List<ReporteOperacionDE> ListaOperacion = new List<ReporteOperacionDE>();
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery("CALL MSS_IC_REP_DET_PROV_ING_COS ('" + tipoprov + "'," + periodo + ",'" + moneda + "','" + estado + "')");
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        ReporteOperacionDE DetalleOperacion = new ReporteOperacionDE();
                        DetalleOperacion.code = mRS.Fields.Item("Code").Value.ToString();
                        DetalleOperacion.docentry = mRS.Fields.Item("U_MSSIC_NUMOP").Value.ToString();
                        DetalleOperacion.docnum = mRS.Fields.Item("U_MSSIC_DOCNUM").Value.ToString();
                        DetalleOperacion.codsocio = mRS.Fields.Item("U_MSSIC_CCLPR").Value.ToString();
                        DetalleOperacion.nombresocio = mRS.Fields.Item("U_MSSIC_DCLPR").Value.ToString();
                        DetalleOperacion.fechadocumento = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDOC").Value.ToString("yyyyMMdd"),"0000");
                        DetalleOperacion.moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();
                        DetalleOperacion.monto_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTON").Value.ToString());
                        DetalleOperacion.saldo_sol = decimal.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDON").Value.ToString()), CantidadDecimalesGeneral);
                        DetalleOperacion.igv_sol = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVN").Value.ToString());
                        DetalleOperacion.monto_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MONTOE").Value.ToString());
                        DetalleOperacion.saldo_usd = decimal.Round(Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_SALDOE").Value.ToString()), CantidadDecimalesGeneral);
                        DetalleOperacion.igv_usd = Comunes.SetDecimal(mRS.Fields.Item("U_MSSIC_MOIGVE").Value.ToString());
                        DetalleOperacion.estado = mRS.Fields.Item("U_MSSIC_ESTAD").Value.ToString();
                        DetalleOperacion.asiento = mRS.Fields.Item("U_MSSIC_NASIE").Value.ToString();
                        DetalleOperacion.asientorev = mRS.Fields.Item("U_MSSIC_NASIER").Value.ToString();
                        DetalleOperacion.comentario = mRS.Fields.Item("U_MSSIC_COMEN").Value.ToString();
                        DetalleOperacion.tipodoc = mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString();
                        DetalleOperacion.comentario2 = mRS.Fields.Item("U_MSSIC_COMEN2").Value.ToString();
                        DetalleOperacion.usuario = mRS.Fields.Item("U_MSSIC_USUARIO").Value.ToString();
                        DetalleOperacion.descripcionarticulo = mRS.Fields.Item("U_MSSIC_DSCRIP").Value.ToString();
                        DetalleOperacion.cuentamayor = mRS.Fields.Item("U_MSSIC_CTAMAY").Value.ToString();
                        DetalleOperacion.fechacontabilizacion = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FECONT").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.fechavencimiento = Comunes.SetFechaHora(mRS.Fields.Item("U_MSSIC_FEDEV").Value.ToString("yyyyMMdd"), "0000");
                        DetalleOperacion.centrocosto1 = mRS.Fields.Item("U_MSSIC_OCRCD").Value.ToString();
                        DetalleOperacion.centrocosto2 = mRS.Fields.Item("U_MSSIC_OCRCD2").Value.ToString();
                        DetalleOperacion.centrocosto3 = mRS.Fields.Item("U_MSSIC_OCRCD3").Value.ToString();
                        DetalleOperacion.centrocosto4 = mRS.Fields.Item("U_MSSIC_OCRCD4").Value.ToString();
                        DetalleOperacion.centrocosto5 = mRS.Fields.Item("U_MSSIC_OCRCD5").Value.ToString();
                        DetalleOperacion.proyecto = mRS.Fields.Item("U_MSSIC_PROJC").Value.ToString();
                        DetalleOperacion.codarticulo = mRS.Fields.Item("ItemCode").Value.ToString();
                        DetalleOperacion.descripcionarticulo = mRS.Fields.Item("ItemName").Value.ToString();
                        DetalleOperacion.tipomovimiento = mRS.Fields.Item("U_MSS_TIP").Value.ToString();
                        DetalleOperacion.linenum = Convert.ToInt32(mRS.Fields.Item("LineNum").Value.ToString());

                        ListaOperacion.Add(DetalleOperacion);
                        mRS.MoveNext();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return ListaOperacion;
        }

        public static List<FacturaNotaCreditoDE> ListaFacturaNotaCreditoAsociado(List<ReporteOperacionDE> ListReporteOperacion, string TipoOper)
        {
            List<FacturaNotaCreditoDE> lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
            try
            {
                string codejoin = "";
                if(TipoOper == "C")
                {
                    if(ListReporteOperacion.Where(o => o.tipodoc == "CEM").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "CEM").Select(x => x.code).Distinct());
                        if(codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoAsociadoxCode(codejoin, "CEM", false));
                        }                        
                    }
                    
                    if(ListReporteOperacion.Where(o => o.tipodoc == "CSD").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "CSD").Select(x => x.code).Distinct());
                        if (codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoAsociadoxCode(codejoin, "CSD", false));
                        }                                                    
                    }
                    
                }
                else if (TipoOper == "I")
                {
                    if(ListReporteOperacion.Where(o => o.tipodoc == "IEM").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "IEM").Select(x => x.code).Distinct());
                        if (codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoAsociadoxCode(codejoin, "IEM", false));
                        }                            
                    }

                    if (ListReporteOperacion.Where(o => o.tipodoc == "ISD").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "ISD").Select(x => x.code).Distinct());
                        if (codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoAsociadoxCode(codejoin, "ISD", false));
                        }                            
                    }
                        
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return lstFacturaNotaCredito;
        }
        public static List<FacturaNotaCreditoDE> ListaFacturaNotaCreditoDetalleAsociado(List<ReporteOperacionDE> ListReporteOperacion, string TipoOper)
        {
            List<FacturaNotaCreditoDE> lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
            try
            {
                string codejoin = "";
                if (TipoOper == "C")
                {
                    if (ListReporteOperacion.Where(o => o.tipodoc == "CEM").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "CEM").Select(x => x.code).Distinct());
                        if (codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoDetalleAsociadoxCode(codejoin, "CEM", false));
                        }
                    }

                    if (ListReporteOperacion.Where(o => o.tipodoc == "CSD").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "CSD").Select(x => x.code).Distinct());
                        if (codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoDetalleAsociadoxCode(codejoin, "CSD", false));
                        }
                    }

                }
                else if (TipoOper == "I")
                {
                    if (ListReporteOperacion.Where(o => o.tipodoc == "IEM").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "IEM").Select(x => x.code).Distinct());
                        if (codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoDetalleAsociadoxCode(codejoin, "IEM", false));
                        }
                    }

                    if (ListReporteOperacion.Where(o => o.tipodoc == "ISD").Count() > 0)
                    {
                        codejoin = string.Join(",", ListReporteOperacion.Where(o => o.tipodoc == "ISD").Select(x => x.code).Distinct());
                        if (codejoin != "")
                        {
                            lstFacturaNotaCredito.AddRange(ListaFacturaNotaCreditoDetalleAsociadoxCode(codejoin, "ISD", false));
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return lstFacturaNotaCredito;
        }
        public static List<OperacionReprovisionarDE> ListaOperacionesReprovisionar(string toper)
        {
            List<OperacionReprovisionarDE> lstOperReprovisionar = new List<OperacionReprovisionarDE>();
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery(QueryOperacionesReprovisionar(toper));
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        OperacionReprovisionarDE oper = new OperacionReprovisionarDE();
                        oper.code = mRS.Fields.Item("Code").Value.ToString();
                        oper.provision = mRS.Fields.Item("U_MSSIC_PROIC").Value.ToString();
                        oper.docentryope = mRS.Fields.Item("U_MSSIC_NUMOP").Value.ToString();
                        oper.tipodocumento = mRS.Fields.Item("U_MSSIC_TDOCU").Value.ToString();

                        lstOperReprovisionar.Add(oper);

                        mRS.MoveNext();
                    }
                }

            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return lstOperReprovisionar;
        }
        public static List<FacturaNotaCreditoDE> ListaFacturaNotaCreditoDetalleAsociadoxCode(string code, string tdoc, bool quitarcancelados)
        {
            List<FacturaNotaCreditoDE> lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
            SAPbobsCOM.Recordset mRS = null;

            try
            {

                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery(QueryFacturaNotaCreditoDetalle(code, tdoc, quitarcancelados));
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        FacturaNotaCreditoDE facnota = new FacturaNotaCreditoDE();
                        facnota.Code = mRS.Fields.Item("Code").Value.ToString();
                        facnota.DocEntry = mRS.Fields.Item("DocEntry").Value.ToString();
                        if (mRS.Fields.Item("FolioPref").Value.ToString() != "" || mRS.Fields.Item("FolioNum").Value.ToString() != "")
                        {
                            facnota.Folio = mRS.Fields.Item("FolioPref").Value.ToString() + "-" + mRS.Fields.Item("FolioNum").Value.ToString();
                        }
                        else
                        {
                            facnota.Folio = mRS.Fields.Item("FolioPrefB").Value.ToString();
                            if (mRS.Fields.Item("FolioNumB").Value.ToString() != "0")
                            {
                                facnota.Folio = facnota.Folio + "-" + mRS.Fields.Item("FolioNumB").Value.ToString();
                            }
                        }
                        facnota.DocDate = Comunes.SetFechaHora(mRS.Fields.Item("DocDate").Value.ToString("yyyyMMdd"), "0000"); //mRS.Fields.Item("DocDate").Value.ToString();
                        facnota.Usuario = mRS.Fields.Item("Usuario").Value.ToString();
                        if (mRS.Fields.Item("R_Asiento").Value.ToString() != "" && mRS.Fields.Item("R_Asiento").Value.ToString() != "0")
                        {
                            facnota.Asiento = mRS.Fields.Item("R_Asiento").Value.ToString();
                            facnota.Reconciliacion = mRS.Fields.Item("R_Reconciliacion").Value.ToString();
                            facnota.Memo = mRS.Fields.Item("Memo").Value.ToString();
                            facnota.Revertido = true;
                        }
                        else
                        {
                            facnota.Asiento = mRS.Fields.Item("Asiento").Value.ToString();
                            facnota.Reconciliacion = mRS.Fields.Item("Reconciliacion").Value.ToString();
                        }
                        facnota.Estado = mRS.Fields.Item("Estado").Value.ToString();
                        facnota.Moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();                        
                        facnota.ItemCode = mRS.Fields.Item("ItemCode").Value.ToString();
                        facnota.U_MSS_IC_NRATC = mRS.Fields.Item("U_MSS_IC_NRATC").Value.ToString();
                        facnota.U_MSS_IC_NRARV = mRS.Fields.Item("U_MSS_IC_NRARV").Value.ToString();
                        facnota.BaseLine = Convert.ToInt32(mRS.Fields.Item("BaseLine").Value.ToString());
                        if(facnota.Moneda == MaestraMoneda.SOL())
                        {
                            facnota.LineTotal = Comunes.SetDecimal(mRS.Fields.Item("LineTotal").Value.ToString());
                            facnota.LineVat = Comunes.SetDecimal(mRS.Fields.Item("LineVat").Value.ToString());
                        }
                        else
                        {
                            facnota.LineTotal = Comunes.SetDecimal(mRS.Fields.Item("TotalFrgn").Value.ToString());
                            facnota.LineVat = Comunes.SetDecimal(mRS.Fields.Item("LineVatlF").Value.ToString());
                        }                        

                        lstFacturaNotaCredito.Add(facnota);

                        mRS.MoveNext();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return lstFacturaNotaCredito;
        }
        public static List<FacturaNotaCreditoDE> ListaFacturaNotaCreditoAsociadoxCode(string code, string tdoc, bool quitarcancelados)
        {
            List<FacturaNotaCreditoDE> lstFacturaNotaCredito = new List<FacturaNotaCreditoDE>();
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                mRS.DoQuery(QueryFacturaNotaCredito(code, tdoc, quitarcancelados));
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        FacturaNotaCreditoDE facnota = new FacturaNotaCreditoDE();
                        facnota.Code = mRS.Fields.Item("Code").Value.ToString();
                        facnota.DocEntry = mRS.Fields.Item("DocEntry").Value.ToString();
                        if(mRS.Fields.Item("FolioPref").Value.ToString() != "" || mRS.Fields.Item("FolioNum").Value.ToString() != "")
                        {
                            facnota.Folio = mRS.Fields.Item("FolioPref").Value.ToString() + "-"+ mRS.Fields.Item("FolioNum").Value.ToString();
                        }
                        else
                        {
                            facnota.Folio = mRS.Fields.Item("FolioPrefB").Value.ToString();
                            if(mRS.Fields.Item("FolioNumB").Value.ToString() != "0")
                            {
                                facnota.Folio = facnota.Folio + "-" + mRS.Fields.Item("FolioNumB").Value.ToString();
                            }                            
                        }                        
                        facnota.DocDate = Comunes.SetFechaHora(mRS.Fields.Item("DocDate").Value.ToString("yyyyMMdd"), "0000"); //mRS.Fields.Item("DocDate").Value.ToString();
                        facnota.Usuario = mRS.Fields.Item("Usuario").Value.ToString();
                        if(mRS.Fields.Item("R_Asiento").Value.ToString() != "" && mRS.Fields.Item("R_Asiento").Value.ToString() != "0")
                        {
                            facnota.Asiento = mRS.Fields.Item("R_Asiento").Value.ToString();
                            facnota.Reconciliacion = mRS.Fields.Item("R_Reconciliacion").Value.ToString();
                            facnota.Memo = mRS.Fields.Item("Memo").Value.ToString();
                            facnota.Revertido = true;                            
                        }
                        else
                        {
                            facnota.Asiento = mRS.Fields.Item("Asiento").Value.ToString();
                            facnota.Reconciliacion = mRS.Fields.Item("Reconciliacion").Value.ToString();
                        }                        
                        facnota.Estado = mRS.Fields.Item("Estado").Value.ToString();
                        facnota.Moneda = mRS.Fields.Item("U_MSSIC_MONED").Value.ToString();
                        if (facnota.Moneda == MaestraMoneda.SOL())
                        {
                            facnota.DocTotal = Comunes.SetDecimal(mRS.Fields.Item("DocTotal").Value.ToString());
                            facnota.VatSum = Comunes.SetDecimal(mRS.Fields.Item("VatSum").Value.ToString());
                        }
                        else
                        {
                            facnota.DocTotal = Comunes.SetDecimal(mRS.Fields.Item("DocTotalFC").Value.ToString());
                            facnota.VatSum = Comunes.SetDecimal(mRS.Fields.Item("VatSumFC").Value.ToString());
                        }
                        lstFacturaNotaCredito.Add(facnota);

                        mRS.MoveNext();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return lstFacturaNotaCredito;
        }

        private static string QueryOperacionesReprovisionar(string toper)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                query.AppendFormat("SELECT \"Code\", \"U_MSSIC_PROIC\", \"U_MSSIC_NUMOP\", \"U_MSSIC_TDOCU\"  "
                                        + "FROM \"@MSSIC_PINGCOS\" WHERE \"U_MSSIC_REPROV\" = 'Y' "
                                         + "AND \"U_MSSIC_PROIC\" = '{0}'", toper);
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return query.ToString();
        }
        public static string QueryFacturaNotaCreditoxDocEntry(string iddocumento, string docentry, string tdoc)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                switch (tdoc)
                {                    
                    case "IEM":
                        query.AppendFormat("SELECT O.\"DocNum\", FF.\"CardCode\", FF.\"CardName\", F.\"LineNum\", F.\"AcctCode\", F.\"ItemCode\", F.\"Dscription\", F.\"Currency\",  "
                                        + "F.\"LineTotal\", F.\"TotalFrgn\", F.\"TotalSumSy\", F.\"VatSum\", F.\"VatSumFrgn\", F.\"VatSumSy\","
                                        + "F.\"OcrCode\", F.\"OcrCode2\", F.\"OcrCode3\", F.\"OcrCode4\", F.\"OcrCode5\", F.\"Project\", "
                                        + "SUBSTRING(O.\"U_SYP_REFERENCE1\",1,100) AS  \"U_SYP_REFERENCE1\", "
                                        + "SUBSTRING(O.\"U_SYP_REFERENCE2\",1,100) AS  \"U_SYP_REFERENCE2\", "
                                        + "SUBSTRING(O.\"U_SYP_REFERENCE3\",1,100) AS  \"U_SYP_REFERENCE3\", "
                                        + "O.\"Comments\", F.\"BaseLine\" "
                                        + "FROM \"ODLN\" O  "
                                        + "INNER JOIN \"INV1\" F ON F.\"BaseEntry\" = O.\"DocEntry\" AND F.\"BaseType\" = '15'   "
                                        + "INNER JOIN \"OINV\" FF ON F.\"DocEntry\" = FF.\"DocEntry\" "
                                        + "WHERE FF.\"DocEntry\" = '{0}'"
                                        //+ "AND IFNULL(FF.\"U_MSS_IC_NASIER\",'') = ''"
                                        + "AND IFNULL(FF.\"U_MSS_IC_ESTADO\",'P') IN ('P','S')"
                                        + "AND O.\"DocEntry\" = '{1}' AND F.\"LineTotal\" > 0 ", docentry, iddocumento);
                        break;
                    case "ISD":
                        query.AppendFormat("SELECT O.\"DocNum\", FF.\"CardCode\", FF.\"CardName\", F.\"LineNum\", F.\"AcctCode\", F.\"ItemCode\", F.\"Dscription\", F.\"Currency\",  "
                                        + "F.\"LineTotal\", F.\"TotalFrgn\", F.\"TotalSumSy\", F.\"VatSum\", F.\"VatSumFrgn\", F.\"VatSumSy\","
                                        + "F.\"OcrCode\", F.\"OcrCode2\", F.\"OcrCode3\", F.\"OcrCode4\", F.\"OcrCode5\", F.\"Project\", "
                                        + "SUBSTRING(O.\"U_SYP_REFERENCE1\",1,100) AS  \"U_SYP_REFERENCE1\", "
                                        + "SUBSTRING(O.\"U_SYP_REFERENCE2\",1,100) AS  \"U_SYP_REFERENCE2\", "
                                        + "SUBSTRING(O.\"U_SYP_REFERENCE3\",1,100) AS  \"U_SYP_REFERENCE3\", "
                                        + "O.\"Comments\", F.\"BaseLine\" "
                                        + "FROM \"ORRR\" O "
                                        + "INNER JOIN \"RIN1\" F ON F.\"BaseEntry\" = O.\"DocEntry\" AND F.\"BaseType\" = '234000031' "
                                        + "INNER JOIN \"ORIN\" FF ON F.\"DocEntry\" = FF.\"DocEntry\" "
                                        + "WHERE FF.\"DocEntry\" = '{0}'"
                                        //+ "AND IFNULL(FF.\"U_MSS_IC_NASIER\",'') = ''"
                                        + "AND IFNULL(FF.\"U_MSS_IC_ESTADO\",'P')IN ('P','S')"
                                        + "AND O.\"DocEntry\" = '{1}' AND F.\"LineTotal\" > 0 ", docentry, iddocumento);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return query.ToString();
        }

        public static string QuerySaldoDocumentoOrigen(string codeIC, string tdoc)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                switch (tdoc)
                {
                    case "IEM":
                        query.AppendFormat("SELECT O.\"Code\",  D.\"DocTotal\" AS \"DocTotal_OPE\", D.\"DocTotalFC\" AS \"DocTotalFC_OPE\", "
                                            +"D.\"VatSum\" AS \"VatSum_OPE\", D.\"VatSumFC\" AS \"VatSumFC_OPE\", "
                                            +"FF.\"DocEntry\", FF.\"DocNum\", "
                                            //+"FF.\"DocTotal\" AS \"DocTotal_FAC\", FF.\"DocTotalFC\" AS \"DocTotalFC_FAC\", "
                                            //+"FF.\"VatSum\" AS \"VatSum_FAC\", FF.\"VatSumFC\" AS \"VatSumFC_FAC\" "
                                            +"F.\"LineTotal\" AS \"DocTotal_FAC\", F.\"TotalFrgn\" AS \"DocTotalFC_FAC\", "
                                            +"F.\"VatSum\" AS \"VatSum_FAC\", F.\"VatSumFrgn\" AS \"VatSumFC_FAC\" "
                                            +"FROM \"@MSSIC_PINGCOS\" O "
                                            +"INNER JOIN \"ODLN\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                            +"INNER JOIN \"INV1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '15' "
                                            +"INNER JOIN \"OINV\" FF ON F.\"DocEntry\" = FF.\"DocEntry\" "
                                            + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                            + "WHERE O.\"Code\" IN('{0}') "
                                            + "AND FF.\"U_MSS_IC_ESTADO\" = 'P' "
                                            + "AND IFNULL(J.\"U_MSS_IC_NRECOM\",'') != '' "
                                            + "AND FF.\"CANCELED\" = 'N'", codeIC);
                        break;
                    case "ISD":
                        query.AppendFormat("SELECT O.\"Code\",  D.\"DocTotal\" AS \"DocTotal_OPE\", D.\"DocTotalFC\" AS \"DocTotalFC_OPE\", "
                                            + "D.\"VatSum\" AS \"VatSum_OPE\", D.\"VatSumFC\" AS \"VatSumFC_OPE\", "
                                            + "FF.\"DocEntry\", FF.\"DocNum\", "
                                            //+ "FF.\"DocTotal\" AS \"DocTotal_FAC\", FF.\"DocTotalFC\" AS \"DocTotalFC_FAC\", "
                                            //+ "FF.\"VatSum\" AS \"VatSum_FAC\", FF.\"VatSumFC\" AS \"VatSumFC_FAC\" "
                                            + "F.\"LineTotal\" AS \"DocTotal_FAC\", F.\"TotalFrgn\" AS \"DocTotalFC_FAC\", "
                                            + "F.\"VatSum\" AS \"VatSum_FAC\", F.\"VatSumFrgn\" AS \"VatSumFC_FAC\" "
                                            + "FROM \"@MSSIC_PINGCOS\" O "
                                            + "INNER JOIN \"ORRR\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                            + "INNER JOIN \"RIN1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '234000031' "
                                            + "INNER JOIN \"ORIN\" FF ON F.\"DocEntry\" = FF.\"DocEntry\" "
                                            + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                            + "WHERE O.\"Code\" IN('{0}') "
                                            + "AND FF.\"U_MSS_IC_ESTADO\" = 'P' "
                                            + "AND IFNULL(J.\"U_MSS_IC_NRECOM\",'') != '' "
                                            + "AND FF.\"CANCELED\" = 'N'", codeIC);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return query.ToString();
        }

        private static string QueryFacturaNotaCreditoDetalle(string code, string tdoc, bool quitarcancelados)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                switch (tdoc)
                {
                    case "CEM":
                        query.AppendFormat("SELECT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSSL_FPC\" AS \"FolioPref\", FF.\"U_MSSL_FNC\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", F.\"ItemCode\", F.\"BaseLine\", F.\"LineTotal\", F.\"TotalFrgn\", F.\"LineVat\", F.\"LineVatlF\" , FF.U_MSS_IC_NRATC, FF.U_MSS_IC_NRARV "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"OPDN\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"PCH1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '20'  and O.\"U_MSSIC_CODART\" = F.\"ItemCode\" "
                                        + "INNER JOIN \"OPCH\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    case "CSD":
                        query.AppendFormat("SELECT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSSL_FPC\" AS \"FolioPref\", FF.\"U_MSSL_FNC\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", F.\"ItemCode\", F.\"BaseLine\", F.\"LineTotal\", F.\"TotalFrgn\", F.\"LineVat\", F.\"LineVatlF\" "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"OPRR\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"RPC1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '234000032' "
                                        + "INNER JOIN \"ORPC\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    case "IEM":
                        query.AppendFormat("SELECT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSS_PRFI\" AS \"FolioPref\", FF.\"U_MSS_NUFI\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", F.\"ItemCode\", F.\"BaseLine\", F.\"LineTotal\", F.\"TotalFrgn\", F.\"LineVat\", F.\"LineVatlF\", FF.U_MSS_IC_NRATC , FF.U_MSS_IC_NRARV "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"ORDR\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"INV1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '17' "
                                        + "INNER JOIN \"OINV\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    case "ISD":
                        query.AppendFormat("SELECT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSS_PRFI\" AS \"FolioPref\", FF.\"U_MSS_NUFI\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", F.\"ItemCode\", F.\"BaseLine\", F.\"LineTotal\", F.\"TotalFrgn\", F.\"LineVat\", F.\"LineVatlF\" "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"ORRR\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"RIN1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '234000031' "
                                        + "INNER JOIN \"ORIN\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    default:
                        break;
                }

                if (quitarcancelados)
                {
                    query.AppendFormat(" AND FF.\"CANCELED\" = 'N'");
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return query.ToString();
        }

        private static string QueryFacturaNotaCredito(string code, string tdoc, bool quitarcancelados)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                switch (tdoc)
                {
                    case "CEM":
                        query.AppendFormat("SELECT DISTINCT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSSL_FPC\" AS \"FolioPref\", FF.\"U_MSSL_FNC\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", FF.\"DocTotal\", FF.\"VatSum\", FF.\"DocTotalFC\", FF.\"VatSumFC\" "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"OPDN\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"PCH1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '20' "
                                        + "INNER JOIN \"OPCH\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    case "CSD":
                        query.AppendFormat("SELECT DISTINCT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSSL_FPC\" AS \"FolioPref\", FF.\"U_MSSL_FNC\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", FF.\"DocTotal\", FF.\"VatSum\", FF.\"DocTotalFC\", FF.\"VatSumFC\" "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"OPRR\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"RPC1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '234000032' "
                                        + "INNER JOIN \"ORPC\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    case "IEM":
                        query.AppendFormat("SELECT DISTINCT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSS_PRFI\" AS \"FolioPref\", FF.\"U_MSS_NUFI\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", FF.\"DocTotal\", FF.\"VatSum\", FF.\"DocTotalFC\", FF.\"VatSumFC\" "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"ODLN\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"INV1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '15' "
                                        + "INNER JOIN \"OINV\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    case "ISD":
                        query.AppendFormat("SELECT DISTINCT O.\"Code\" AS \"Code\",FF.\"DocEntry\",FF.\"U_MSS_PRFI\" AS \"FolioPref\", FF.\"U_MSS_NUFI\" AS \"FolioNum\", "
                                        + "FF.\"DocDate\", U.\"U_NAME\" AS \"Usuario\", FF.\"FolioPref\" AS \"FolioPrefB\", FF.\"FolioNum\" AS \"FolioNumB\", "
                                        + "FF.\"U_MSS_IC_NASIER\" AS \"Asiento\", FF.\"U_MSS_IC_NRECOM\" AS \"Reconciliacion\", "
                                        + "FF.\"U_MSS_IC_ESTADO\" AS \"Estado\", J.\"TransId\" AS \"R_Asiento\", J.\"U_MSS_IC_NRECOM\" AS \"R_Reconciliacion\", J.\"Memo\", "
                                        + "O.\"U_MSSIC_MONED\", FF.\"DocTotal\", FF.\"VatSum\", FF.\"DocTotalFC\", FF.\"VatSumFC\" "
                                        + "FROM \"@MSSIC_PINGCOS\" O "
                                        + "INNER JOIN \"ORRR\" D ON D.\"DocEntry\" = O.\"U_MSSIC_NUMOP\" "
                                        + "INNER JOIN \"RIN1\" F ON F.\"BaseEntry\" = O.\"U_MSSIC_NUMOP\" AND F.\"BaseType\" = '234000031' "
                                        + "INNER JOIN \"ORIN\" FF ON F.\"DocEntry\" = FF.\"DocEntry\"  "
                                        + "LEFT JOIN \"OUSR\" U ON FF.\"UserSign\" = U.\"USERID\" "
                                        + "LEFT JOIN \"OJDT\" J ON O.\"Code\" = J.\"U_MSS_IC_CODIC\" AND J.\"U_MSS_IC_NFACT\" = FF.\"DocEntry\" "
                                        + "WHERE O.\"Code\" IN ({0})", code);
                        //+ "AND FF.\"CANCELED\" = 'N'"
                        break;
                    default:
                        break;                        
                }

                if (quitarcancelados)
                {
                    query.AppendFormat(" AND FF.\"CANCELED\" = 'N'");
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return query.ToString();
        }

        private static string QueryPeriodo(string idPeriodo)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                query.AppendFormat("SELECT \"AbsEntry\", \"F_RefDate\", \"T_RefDate\" FROM \"OFPR\" WHERE \"AbsEntry\" = {0} ", idPeriodo);
                
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return query.ToString();
        }

        public static bool ValidarDocumentoCanceladoMismoPeriodo(string DocEntry, string tdoc, string idPeriodo)
        {
            bool validacion = false;
            SAPbobsCOM.Recordset mRS = null;
            DateTime fechainiperiodo = DateTime.Now;
            DateTime fechafinperiodo = DateTime.Now;
            DateTime fechacancelacion = DateTime.Now;

            try
            {
                
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRS.DoQuery(QueryPeriodo(idPeriodo));
                
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {                        
                        fechainiperiodo = Comunes.SetFechaHora(mRS.Fields.Item("F_RefDate").Value.ToString("yyyyMMdd"), "0000");
                        fechafinperiodo = Comunes.SetFechaHora(mRS.Fields.Item("T_RefDate").Value.ToString("yyyyMMdd"), "0000");
                        mRS.MoveNext();
                    }
                }

                mRS = null;
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRS.DoQuery(QueryDocumentoCancelacion(DocEntry, tdoc));

                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        fechacancelacion = Comunes.SetFechaHora(mRS.Fields.Item("DocDate").Value.ToString("yyyyMMdd"), "0000");                        
                        mRS.MoveNext();
                    }
                }

                if(fechacancelacion > fechafinperiodo)
                {
                    validacion = true;
                }

                
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);                
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return validacion;
        }
        private static string QueryDocumentoCancelacion(string DocEntry, string tdoc)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                switch (tdoc)
                {
                    case "CEM":
                        query.AppendFormat("SELECT DISTINCT O.\"DocEntry\", O.\"DocDate\" FROM \"PDN1\" D "
                                        + "INNER JOIN \"OPDN\" O ON O.\"DocEntry\" = D.\"DocEntry\" "
                                        + "WHERE D.\"BaseType\" = 20 AND D.\"BaseEntry\" = {0} ", DocEntry);
                        
                        break;
                    case "CSD":
                        query.AppendFormat("SELECT DISTINCT O.\"DocEntry\", O.\"DocDate\" FROM \"OPRR\" O "
                                        + "WHERE O.\"DocEntry\" = {0} ", DocEntry);
                        break;
                    case "IEM":
                        query.AppendFormat("SELECT DISTINCT O.\"DocEntry\", O.\"DocDate\" FROM \"DLN1\" D "
                                        + "INNER JOIN \"ODLN\" O ON O.\"DocEntry\" = D.\"DocEntry\" "
                                        + "WHERE D.\"BaseType\" = 15 AND D.\"BaseEntry\" = {0} ", DocEntry);
                        break;
                    case "ISD":
                        query.AppendFormat("SELECT DISTINCT O.\"DocEntry\", O.\"DocDate\" FROM \"ORRR\" O "
                                         + "WHERE O.\"DocEntry\" = {0} ", DocEntry);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return query.ToString();
        }
        public static AsientoContableDE AsientoProvision(string idasiento)
        {
            AsientoContableDE asiento = new AsientoContableDE();
            StringBuilder query = new StringBuilder();
            SAPbobsCOM.Recordset mRS = null;

            try
            {
                
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                query.AppendFormat("SELECT \"TransId\", \"RefDate\" FROM \"OJDT\" WHERE \"TransId\" = {0}", idasiento);
                mRS.DoQuery(query.ToString());
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        asiento.idasiento = mRS.Fields.Item("TransId").Value.ToString();
                        asiento.fechaasiento = Comunes.SetFechaHora(mRS.Fields.Item("RefDate").Value.ToString("yyyyMMdd"), "0000");
                        mRS.MoveNext();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return asiento;
        }
        public static Decimal TipoCambioAsientoProvision(string codIC, string moneda)
        {
            Decimal tipocambio = 0;
            StringBuilder query = new StringBuilder();
            SAPbobsCOM.Recordset mRS = null;

            try
            {
               
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                query.AppendFormat("SELECT \"Rate\" FROM \"ORTT\" "
                                        + "WHERE \"Currency\" = '{0}' "
                                        + "AND \"RateDate\" = ( "
                                        + "SELECT A.\"RefDate\" FROM \"@MSSIC_PINGCOS\" P " 
                                        + "INNER JOIN \"OJDT\" A ON P.\"U_MSSIC_NASIE\" = A.\"TransId\" "
                                        + "WHERE \"Code\" = {1})", moneda, codIC);
                mRS.DoQuery(query.ToString());
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {                       
                        tipocambio = Comunes.SetDecimal(mRS.Fields.Item("Rate").Value.ToString());                        
                        mRS.MoveNext();
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return tipocambio;
        }
        public static bool SaldoPendienteAsientoProvision(string idAsiento, string moneda, string idOper)
        {
            bool asientocerrado = false;
            Decimal saldosol = 0;
            Decimal saldusd = 0;
            StringBuilder query = new StringBuilder();
            SAPbobsCOM.Recordset mRS = null;
            try
            {
                
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                query.AppendFormat("SELECT \"BalDueDeb\", \"BalFcDeb\" FROM \"JDT1\" "
                                        + "WHERE \"TransId\" = {0} AND \"ShortName\" IN ( "
                                        + "SELECT \"U_MSSIC_CCLPR\" FROM \"@MSSIC_PINGCOS\" WHERE \"Code\" = '{1}') ", idAsiento, idOper);
                mRS.DoQuery(query.ToString());
                if (mRS.RecordCount > 0)
                {
                    while (!mRS.EoF)
                    {
                        saldosol = Comunes.SetDecimal(mRS.Fields.Item("BalDueDeb").Value.ToString());
                        saldusd = Comunes.SetDecimal(mRS.Fields.Item("BalFcDeb").Value.ToString());
                        mRS.MoveNext();
                    }

                    if (moneda == MaestraMoneda.SOL() && saldosol == 0 )
                    {
                        asientocerrado = true;
                    }
                    else if(moneda == MaestraMoneda.USD() &&  saldusd == 0)
                    {
                        asientocerrado = true;
                    }
                }
                
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (mRS != null)
                {
                    Comunes.LiberarObjetoGenerico(mRS);
                }
            }
            return asientocerrado;
        }
        private static string ObtenerFolioFactura(string Documento, string DocEntry)
        {
            string strFolioFactura = "";
            string tabla = "";
            string foliopref = "";
            string folionum = "";
            SAPbobsCOM.Recordset oRS = null;
            try
            {
                
                if (Documento == ListValues.TD_ENTRADA)
                {
                    tabla = "OPCH";
                    foliopref = "U_MSSL_FPC";
                    folionum = "U_MSSL_FNC";
                }
                else if (Documento == ListValues.TD_ENTREGA)
                {
                    tabla = "OINV";
                    foliopref = "U_MSS_PRFI";
                    folionum = "U_MSS_NUFI";
                }
                else if (Documento == ListValues.TD_SOLDEV)
                {
                    tabla = "ORPC";
                    foliopref = "U_MSSL_FPC";
                    folionum = "U_MSSL_FNC";
                }
                else if (Documento == ListValues.TD_DEVOLUCION)
                {
                    tabla = "ORIN";
                    foliopref = "U_MSS_PRFI";
                    folionum = "U_MSS_NUFI";
                }

                oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRS.DoQuery("SELECT \"" + foliopref + "\" ||'-'|| \"" + folionum + "\" AS \"folio\", \"NumAtCard\" FROM " + tabla + " WHERE \"DocEntry\" = '" + DocEntry + "' ");
                if (oRS.RecordCount > 0)
                {
                    if (oRS.Fields.Item("folio").Value.ToString().Trim() == "-")
                    {
                        strFolioFactura = oRS.Fields.Item("NumAtCard").Value.ToString();
                    }
                    else
                    {
                        strFolioFactura = oRS.Fields.Item("folio").Value.ToString();
                    }
                }
            }
            

            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (oRS != null)
                {
                    Comunes.LiberarObjetoGenerico(oRS);
                }
            }

            return strFolioFactura;
        }

        public static int DecimalesImportes()
        {
            //double Tasa = 0;
            int Importes = 0;
            SAPbobsCOM.AdminInfo oADM = null;
            SAPbobsCOM.CompanyService oCS = null;
            try
            {
                oCS = Aplicacion.SBO_Company.GetCompanyService();
                oADM = oCS.GetAdminInfo();
                Importes = oADM.TotalsAccuracy;

            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (oADM != null)
                {
                    Comunes.LiberarObjetoGenerico(oADM);
                }
                if (oCS != null)
                {
                    Comunes.LiberarObjetoGenerico(oCS);
                }
            }
            return Importes;
        }
        
    }
}
