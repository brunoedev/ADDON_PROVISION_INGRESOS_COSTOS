using MSSAddOnIngresosCostos.funciones;
//using MSSAddOnIngresosCostos.modelos.bfs;
using MSSAddOnIngresosCostos.modelos.pas;
using MSSAddOnIngresosCostos.modelos.sap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.modelos.addon
{
    public class EsquemaFinal
    {
        //Agregar la lista de tablas a crear para el AddOn
        public static List<SAPTabla> listaTablas()
        {
            var lstTablas = new List<SAPTabla>();
            //lstTablas.Add(ProvisionCostoDto.MSSIC_PCOSTO);
            //lstTablas.Add(ProvisionCostoDto.MSSIC_PCOSTO1);
            //lstTablas.Add(ProvisionCostoDto.MSSIC_PCOSTO2);
            //lstTablas.Add(ProvisionCostoDto.MSSIC_PCOSTO3);

            //lstTablas.Add(ProvisionIngresoDto.MSSIC_PINGRE);
            //lstTablas.Add(ProvisionIngresoDto.MSSIC_PINGRE1);
            //lstTablas.Add(ProvisionIngresoDto.MSSIC_PINGRE2);
            //lstTablas.Add(ProvisionIngresoDto.MSSIC_PINGRE3);

            lstTablas.Add(ProvisionReporteDto.MSSIC_PREPOR);

            lstTablas.Add(ConfiguracionDto.MSSIC_CONFIG);
            lstTablas.Add(ProvisionICDto.MSSIC_PINGCOS);
            //lstTablas.Add(ProvisionICDto.MSSIC_PINGCOS1);
            lstTablas.Add(ComentarioDto.MSSIC_COMENT);
            lstTablas.Add(AsientoContableDto.MSSIC_ASIENTO);
            return lstTablas;
        }

        //Agregar la lista de campos a crear para el AddOn
        public static List<SAPColumna> listaColumnas()
        {
            var lstcolumnas = new List<SAPColumna>();
            lstcolumnas.Add(JournalEntryDto.MSS_IC_PROIC);
            lstcolumnas.Add(JournalEntryDto.MSS_IC_TASIC);
            lstcolumnas.Add(JournalEntryDto.MSS_IC_CODIC);
            lstcolumnas.Add(JournalEntryDto.MSS_IC_LINUM);
            lstcolumnas.Add(JournalEntryDto.MSS_IC_NRECOM);
            lstcolumnas.Add(JournalEntryDto.MSS_IC_NFACT);
          
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_NUMOP);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_TDOCU);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_CCLPR);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DCLPR);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_FEDOC);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_MONED);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_MONTO);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_SALDO);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_NASIE);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_NASIER);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_PROCE);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_COMEN);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_ESTAD);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_COMEN2);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_NRECOM);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_NRATC);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_NRARV);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_CODFA);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_FOLFA);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_FECFA);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_USUFA);

            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_PERIO);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_PROIC);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_ESREG);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_NUMDO);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_NUMOP);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_CCLPR);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FEDOC);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FEVUE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FECONT);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FEDEV);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_MONED);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_BASEIN);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_MONTON);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_MOIGVN);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_SAIGVN);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_SALDON);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_BASEIE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_MONTOE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_MOIGVE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_SAIGVE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_SALDOE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_PROCE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_ESTAD);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_NASIE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_NASIER);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_NRECOM);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_COMEN);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_TDOCU);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_VENCI);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_CANCEL);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FREVE);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_CODFA);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_NROFA);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FOLFA);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FECFA);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_USUFA);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_USUDO);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FECAN);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DATFAC);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_TPCAM);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_ASICAN);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_NCLPR);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_CODART);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DESART);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DIMEN1);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DIMEN2);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DIMEN3);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DIMEN4);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DIMEN5);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DESDIM);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DESDIM2);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DESDIM3);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DESDIM4);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_DESDIM5);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_TIPMOV);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_CTACON);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_COMDOC);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_INCIGV);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_ERROR);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_FACHIS);
            lstcolumnas.Add(ProvisionICDto.COLUMNAS_CABECERA.MSSIC_REPROV);
          
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DOCNUM);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_USUARIO);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DSCRIP);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_CTAMAY);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_FECONT);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_FEDEV);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_OCRCD);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_OCRCD2);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_OCRCD3);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_OCRCD4);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_OCRCD5);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DESDIM);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DESDIM2);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DESDIM3);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DESDIM4);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DESDIM5);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_PROJC);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_REF1);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_REF2);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_REF3);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_CODART);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_DESART);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_TIPMOV);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_FECPRO);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_PROIC);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_PERIO);
            lstcolumnas.Add(ProvisionReporteDto.MSSIC_ERROR);

            lstcolumnas.Add(ComentarioDto.MSSIC_NUMOP);
            lstcolumnas.Add(ComentarioDto.MSSIC_TDOCU);
            lstcolumnas.Add(ComentarioDto.MSSIC_CCLPR);
            lstcolumnas.Add(ComentarioDto.MSSIC_FEDOC);
            lstcolumnas.Add(ComentarioDto.MSSIC_MONTO);
            lstcolumnas.Add(ComentarioDto.MSSIC_BASEI);
            lstcolumnas.Add(ComentarioDto.MSSIC_IGV);
            lstcolumnas.Add(ComentarioDto.MSSIC_SALDO);
            lstcolumnas.Add(ComentarioDto.MSSIC_COMEN);

            lstcolumnas.Add(AsientoContableDto.MSSIC_NUMOP);
            lstcolumnas.Add(AsientoContableDto.MSSIC_TDOCU);
            lstcolumnas.Add(AsientoContableDto.MSSIC_CUCSN);
            lstcolumnas.Add(AsientoContableDto.MSSIC_CUASO);
            lstcolumnas.Add(AsientoContableDto.MSSIC_MONED);
            lstcolumnas.Add(AsientoContableDto.MSSIC_DEBME);
            lstcolumnas.Add(AsientoContableDto.MSSIC_CREME);
            lstcolumnas.Add(AsientoContableDto.MSSIC_DEBMN);
            lstcolumnas.Add(AsientoContableDto.MSSIC_CREMN);

            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCSGAS);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCSIMP);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCUGAS);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCUIMP);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PISGAS);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PISIMP);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PIUGAS);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PIUIMP);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCSGAE);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCUGAE);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PISGAE);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PIUGAE);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_DIAVEN);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_IGVCOS);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_IGVVEN);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCGDT);
            lstcolumnas.Add(ConfiguracionDto.MSSIC_PCPDT);

            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_CODIC); 
            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_NASIER);
            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_NRECOM);
            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_ESTADO);
            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_NRATC);
            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_NRAEE);
            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_NRARV);
            lstcolumnas.Add(InvoiceCreditMemoDto.MSS_IC_NRAPI);

            return lstcolumnas;
        }

        //Agregar la lista de campos a crear para el AddOn
        public static List<SAPUDO> listaObjetos()
        {
            var lstObjetos = new List<SAPUDO>();
            //lstObjetos.Add(ProvisionCostoDto.UDO_MSSIC_PCOSTO);
            //lstObjetos.Add(ProvisionIngresoDto.UDO_MSSIC_PINGRE);
            lstObjetos.Add(ProvisionReporteDto.UDO_MSSIC_PREPOR);
            lstObjetos.Add(ConfiguracionDto.UDO_MSSIC_CONFIG);
            lstObjetos.Add(ProvisionICDto.UDO_MSSIC_PINGCOS);
            lstObjetos.Add(AsientoContableDto.UDO_MSSIC_ASIENTO);
            lstObjetos.Add(ComentarioDto.UDO_MSSIC_COMENT);
            return lstObjetos;
        }

        //Agregar la lista de procedimientos almacenados
        public static List<SAPProcAlmacenado> listaProcAlmacenados()
        {
            var lstSPs = new List<SAPProcAlmacenado>();
            //lstSPs.Add(ConfiguracionPA.MSS_IC_LST_PROV_COSTO);
            //lstSPs.Add(ConfiguracionPA.MSS_IC_LST_PROV_INGRESO);
            lstSPs.Add(ConfiguracionPA.MSS_IC_REP_DET_PROV_ING_COS);
            lstSPs.Add(ConfiguracionPA.MSS_IC_REP_PROV_ING_COS);
            //lstSPs.Add(ConfiguracionPA.MSS_IC_LST_ASIENTOS_FACT);
            lstSPs.Add(ConfiguracionPA.MSS_IC_LST_OPER_FACTURADO);
            //lstSPs.Add(ConfiguracionPA.MSS_IC_ACT_OPER_FACTURADO);

            lstSPs.Add(ConfiguracionPA.MSS_IC_LST_OPERACIONES);
            //lstSPs.Add(ConfiguracionPA.MSS_IC_LST_OPER_DETALLE);
            lstSPs.Add(ConfiguracionPA.MSS_IC_LST_OPERACIONES_PROV);
            lstSPs.Add(ConfiguracionPA.MSS_IC_LST_FACTURAS_OPERACIONES);
            lstSPs.Add(ConfiguracionPA.MSS_IC_REP_DET_ERROR);
            lstSPs.Add(ConfiguracionPA.MSS_IC_REP_DET_PROVISION);
            lstSPs.Add(ConfiguracionPA.MSS_IC_LST_OPERACIONES_PROVXENTRADA);
            return lstSPs;
        }

        //Agregar la lista de búsquedas formateadas
        public static List<SAPBusquedaFormateada> listaBusqFormateadas()
        {
            var lstSPs = new List<SAPBusquedaFormateada>();
            //lstSPs.Add(ConfiguracionBF.MSST_CONSULTA_TEST);
            //lstSPs.Add(UsuarioBF.MSST_GET_SERIES);
            return lstSPs;
        }

        //Agregar la lista de reportes
        public static List<SAPReporte> listaReportes()
        {
            var lstRpts = new List<SAPReporte>();
            /*lstRpts.Add(new SAPReporte("MSS_RPT_TEST", "MSS Informe de ejemplo AddOn Base", 
                Properties.Resources.Informe_Acta_Entrega_Devolucionv2, MenuUID.MENU_VENTAS_INFORMES_SAP));  */
            return lstRpts;
        }

        public static void ValoresPorDefecto()
        {
            try
            {
                //Dias Vencimiento
                SAPbobsCOM.Recordset mRS = null;
                mRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                mRS.DoQuery("SELECT \"U_MSSIC_DIAVEN\" FROM \"@MSSIC_CONFIG\" ");

                if (mRS.RecordCount > 0)
                {
                    if (mRS.Fields.Item("U_MSSIC_DIAVEN").Value.ToString() == "" || mRS.Fields.Item("U_MSSIC_DIAVEN").Value.ToString() == "0")
                    {
                        mRS.DoQuery("UPDATE \"@MSSIC_CONFIG\" SET \"U_MSSIC_DIAVEN\" = 90");
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex.Message);
            }
        }
    }
}
