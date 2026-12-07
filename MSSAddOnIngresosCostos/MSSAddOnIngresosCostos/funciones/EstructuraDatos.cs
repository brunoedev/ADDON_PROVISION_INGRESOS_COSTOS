using MSSAddOnIngresosCostos.modelos;
using MSSAddOnIngresosCostos.modelos.addon;
using MSSAddOnIngresosCostos.modelos.sap;
using System;

namespace MSSAddOnIngresosCostos.funciones
{
    public class EstructuraDatos
    {
        private SAPTabla oTablaADDON = null;

        public EstructuraDatos()
        {
            oTablaADDON = new SAPTabla();
            oTablaADDON.nombre = Comunes.mNombreAddOn.ToUpper();
            oTablaADDON.descripcion = Comunes.mDescripcionAddOn;
            oTablaADDON.tipo = SAPbobsCOM.BoUTBTableType.bott_NoObject;

            if (registrarTablaVersion() && esNuevaVersion())
            {
                EsquemaFinal.listaTablas().ForEach(t => crearTablaUDT(t));
                EsquemaFinal.listaColumnas().ForEach(c => crearColumnaUDF(c));
                EsquemaFinal.listaObjetos().ForEach(o => crearObjetoUDO(o));
                EsquemaFinal.listaProcAlmacenados().ForEach(p => crearProcAlmacenado(p));
                EsquemaFinal.listaBusqFormateadas().ForEach(b => crearBusquedaFormateada(b));
                EsquemaFinal.listaReportes().ForEach(r => crearReporte(r));
                EsquemaFinal.ValoresPorDefecto();
            }
        }

        #region CREACIÓN DE TABLA DE VERSIÓN, VALIDACIÓN Y REGISTRO DE VERSIÓN ACTUAL
        private bool registrarTablaVersion()
        {
            var res = true;
            try
            {
                // Validar si la tabla de versión del AddOn ha sido creada, si no, crearla
                string query = "select \"TableName\" from OUTB where \"TableName\" = '{0}'";
                if (!Consultas.consultarSiExiste(string.Format(query, oTablaADDON.nombre)))
                    res = crearTablaUDT(oTablaADDON);
            }
            catch (Exception ex)
            {
                res = false;
                BarraEstado.mostrarError(ex);
            }
            return res;
        }

        private bool esNuevaVersion()
        {
            var res = true;
            try
            {
                string query = "select \"Code\" from \"@{0}\" where \"Code\" = '{1}'";
                res = !Consultas.consultarSiExiste(string.Format(query, oTablaADDON.nombre, Comunes.mVersionAddOn));
                if (res)
                {
                    BarraEstado.mostrarMensaje("Se detectó una nueva versión del AddOn. Se actualizará la estructura de datos...");
                    res = registrarVersion();
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return res;
        }

        private bool registrarVersion()
        {
            SAPbobsCOM.UserTable oUT = null;
            var res = true;
            try
            {
                string version = Comunes.mVersionAddOn;
                oUT = Aplicacion.SBO_Company.UserTables.Item(oTablaADDON.nombre);
                oUT.Code = version;
                oUT.Name = string.Format("{0} V-{1}", oTablaADDON.nombre, version);
                if (oUT.Add() == 0)
                    BarraEstado.mostrarMensajeExito("Se ingresó la nueva versión del AddOn.");
                else
                {
                    var errMsg = string.Format("Error al ingresar la nueva versión ({0}) del AddOn {1}: {2}",
                        version, oTablaADDON.nombre, Aplicacion.SBO_Company.GetLastErrorDescription());
                    res = false;
                    BarraEstado.mostrarError(errMsg);
                    Aplicacion.log.Error(errMsg);
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                if (oUT != null)
                    Comunes.LiberarObjetoGenerico(oUT);
            }
            return res;
        }
        #endregion

        #region CREACIÓN DE TABLAS, CAMPOS Y OBJETOS
        private bool crearTablaUDT(SAPTabla tablaUDT)
        {
            var res = true;
            SAPbobsCOM.UserTablesMD oUserTablesMD = null;

            try
            {
                if (tablaUDT.nombre.Length > 20)
                {
                    BarraEstado.mostrarError(string.Format("El nombre de la tabla {0} debe tener máximo 20 caracteres.",
                        tablaUDT.nombre));
                    return false;
                }

                if (tablaUDT.descripcion.Length > 30)
                {
                    BarraEstado.mostrarError(string.Format("La descripción de la tabla {0} debe tener máximo 30 caracteres.",
                        tablaUDT.descripcion));
                    return false;
                }

                oUserTablesMD = (SAPbobsCOM.UserTablesMD)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oUserTables);
                bool shouldAdd = !oUserTablesMD.GetByKey(tablaUDT.nombre);
                oUserTablesMD.TableName = tablaUDT.nombre;
                oUserTablesMD.TableDescription = tablaUDT.descripcion;
                oUserTablesMD.TableType = tablaUDT.tipo;

                res = (shouldAdd ? oUserTablesMD.Add() : oUserTablesMD.Update()) == 0;

                if (!res)
                {
                    var errMsg = string.Format("Error registrando tabla {0}: {1}",
                        tablaUDT.nombre, Aplicacion.SBO_Company.GetLastErrorDescription());
                    BarraEstado.mostrarError(errMsg);
                    Aplicacion.log.Error(errMsg);
                }
                else
                    BarraEstado.mostrarMensajeExito(string.Format("Se ha {0} la tabla {1}",
                        shouldAdd ? "creado" : "actualizado",
                        tablaUDT.nombre));
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oUserTablesMD);
            }
            return res;
        }

        private bool crearColumnaUDF(SAPColumna columnaUDF)
        {
            var res = true;
            SAPbobsCOM.UserFieldsMD oUserFieldsMD = null;
            try
            {
                string query = "SELECT \"AliasID\" FROM CUFD where \"AliasID\" = '{0}' and \"TableID\" = '@{1}'";
                oUserFieldsMD = (SAPbobsCOM.UserFieldsMD)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oUserFields);
                bool shoulAdd = !Consultas.consultarSiExiste(string.Format(query, columnaUDF.nombreColumna, columnaUDF.nombreTabla));
                if (shoulAdd)
                {
                    oUserFieldsMD.TableName = columnaUDF.nombreTabla;
                    oUserFieldsMD.Name = columnaUDF.nombreColumna;
                    oUserFieldsMD.Description = columnaUDF.descripcionColumna;
                    oUserFieldsMD.Type = columnaUDF.tipoColumna;
                    if (columnaUDF.tipoColumna != SAPbobsCOM.BoFieldTypes.db_Date) oUserFieldsMD.EditSize = columnaUDF.tamano;
                    oUserFieldsMD.SubType = columnaUDF.subtipoColumna;

                    if (!string.IsNullOrEmpty(columnaUDF.tablaVinculada)) oUserFieldsMD.LinkedTable = columnaUDF.tablaVinculada;
                    else if (columnaUDF.valoresValidos.Count > 0)
                    {
                        foreach (var item in columnaUDF.valoresValidos)
                        {
                            oUserFieldsMD.ValidValues.Value = item.Key;
                            oUserFieldsMD.ValidValues.Description = item.Value;
                            oUserFieldsMD.ValidValues.Add();
                        }
                        oUserFieldsMD.Mandatory = columnaUDF.obligatorio;
                        if (!string.IsNullOrEmpty(columnaUDF.valorPorDefecto)) oUserFieldsMD.DefaultValue = columnaUDF.valorPorDefecto;
                    }

                    if (columnaUDF.tablasapvinculada != SAPbobsCOM.UDFLinkedSystemObjectTypesEnum.ulNone)
                        oUserFieldsMD.LinkedSystemObject = columnaUDF.tablasapvinculada;

                    if (oUserFieldsMD.Add() != 0)
                    {
                        res = false;
                        string errMsg = string.Format("Error al crear campo de usuario: {0} en la tabla: {1} Error: {2}",
                            columnaUDF.nombreColumna,
                            columnaUDF.nombreTabla,
                            Aplicacion.SBO_Company.GetLastErrorDescription());
                        BarraEstado.mostrarError(errMsg);
                        Aplicacion.log.Error(errMsg);
                    }
                    else
                        BarraEstado.mostrarMensajeExito(string.Format("Se ha creado el campo de usuario: {0} en la tabla: {1}",
                            columnaUDF.nombreColumna, columnaUDF.nombreTabla));
                }
                else
                    BarraEstado.mostrarMensaje(string.Format("El campo de usuario {0} en la tabla {1} ya existe. Si desea actualizarlo, remuévalo y vuelva a ejecutar el AddOn.",
                        columnaUDF.nombreColumna, columnaUDF.nombreTabla));
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oUserFieldsMD);
            }
            return res;
        }

        private bool crearObjetoUDO(SAPUDO udoSAP)
        {
            var res = true;
            SAPbobsCOM.UserObjectsMD oUserObjectMD = null;
            try
            {
                oUserObjectMD = (SAPbobsCOM.UserObjectsMD)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oUserObjectsMD);
                if (!oUserObjectMD.GetByKey(udoSAP.codigo))
                {
                    oUserObjectMD.Code = udoSAP.codigo;
                    oUserObjectMD.Name = udoSAP.nombre;
                    oUserObjectMD.ObjectType = udoSAP.tipoObjeto;
                    oUserObjectMD.TableName = udoSAP.nombreTabla;
                    oUserObjectMD.CanCancel = udoSAP.habilitarCancelar;
                    oUserObjectMD.CanClose = udoSAP.habilitarCerrar;
                    oUserObjectMD.CanDelete = udoSAP.habilitarEliminar;
                    oUserObjectMD.CanCreateDefaultForm = udoSAP.habilitarFormularioPorDefecto;
                    oUserObjectMD.EnableEnhancedForm = udoSAP.habilitarFormularioMejorado;
                    oUserObjectMD.RebuildEnhancedForm = udoSAP.reconstruirFormulario;
                    oUserObjectMD.CanFind = udoSAP.habilitarBuscar;
                    oUserObjectMD.CanLog = udoSAP.habilitarLog;
                    oUserObjectMD.ManageSeries = udoSAP.habilitarSeries;

                    if (udoSAP.columnasParaBuscar != null)
                    {
                        for (int i = 0; i < udoSAP.columnasParaBuscar.Length; i++)
                        {
                            oUserObjectMD.FindColumns.ColumnAlias = udoSAP.columnasParaBuscar[i];
                            oUserObjectMD.FindColumns.Add();
                        }
                    }
                    if (udoSAP.nombreTablasDetalle != null)
                    {
                        for (int i = 0; i < udoSAP.nombreTablasDetalle.Length; i++)
                        {
                            oUserObjectMD.ChildTables.TableName = udoSAP.nombreTablasDetalle[i];
                            oUserObjectMD.ChildTables.Add();
                        }
                    }
                    if (udoSAP.columnasFormPorDefecto != null)
                    {
                        oUserObjectMD.UseUniqueFormType = SAPbobsCOM.BoYesNoEnum.tYES;

                        for (int i = 0; i < udoSAP.columnasFormPorDefecto.Length; i++)
                        {
                            oUserObjectMD.FormColumns.FormColumnAlias = udoSAP.columnasFormPorDefecto[i];
                            oUserObjectMD.FormColumns.Add();
                        }
                    }
                    if (udoSAP.columnasFormPorDefectoDetalle != null)
                    {
                        if (udoSAP.nombreTablasDetalle != null)
                        {
                            for (int i = 0; i < udoSAP.nombreTablasDetalle.Length; i++)
                            {
                                oUserObjectMD.FormColumns.SonNumber = 1;
                                oUserObjectMD.FormColumns.FormColumnAlias = udoSAP.nombreTablasDetalle[i];
                                oUserObjectMD.FormColumns.Add();
                            }
                        }
                    }

                    if (oUserObjectMD.Add() != 0)
                    {
                        res = false;
                        string msgError = string.Format("Error creando UDO: {0} Error: {1} ", udoSAP.codigo,
                            Aplicacion.SBO_Company.GetLastErrorDescription());
                        BarraEstado.mostrarError(msgError);
                        Aplicacion.log.Error(msgError);
                    }
                    else
                        BarraEstado.mostrarMensajeExito(string.Format("Se ha creado el objeto definido por el usuario {0}",
                            udoSAP.codigo));
                }
                else
                    BarraEstado.mostrarMensaje(string.Format("El objeto definido por el usuario {0} ya existe. Si quiere actualizarlo, remuévalo y ejecute nuevamente el AddOn.",
                        udoSAP.codigo));
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oUserObjectMD);
            }
            return res;
        }
        #endregion

        #region CREACIÓN DE PROCEDIMIENTOS ALMACENADOS
        private bool crearProcAlmacenado(SAPProcAlmacenado pAlmacenado)
        {
            SAPbobsCOM.Recordset oRS = null;
            var res = true;
            try
            {
                try
                {
                    oRS = Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    oRS.DoQuery(string.Format("DROP PROCEDURE {0}", pAlmacenado.nombre));
                }
                catch (Exception) { }
                finally { Comunes.LiberarObjetoGenerico(oRS); }

                res = Consultas.ejecutar(Aplicacion.SBO_Company.DbServerType == SAPbobsCOM.BoDataServerTypes.dst_HANADB ?
                    pAlmacenado.consultaHANA : pAlmacenado.consultaSQL);
                if (res)
                    BarraEstado.mostrarMensajeExito(string.Format("Se ha creado con éxito el procedimiento almacenado {0}",
                        pAlmacenado.nombre));
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            return res;
        }
        #endregion

        #region CREACIÓN DE BÚSQUEDAS FORMATEADAS, QUERYS Y CATEGORÍAS DE QUERYS
        private bool crearBusquedaFormateada(SAPBusquedaFormateada bFormateada)
        {
            SAPbobsCOM.FormattedSearches oFormattedSearches = null;
            var res = true;
            try
            {
                string formattedSrQuery = "Select \"IndexID\" from CSHS where \"FormID\" = '{0}' and \"ItemID\" = '{1}' and \"ColID\" = '{2}'";
                string categoryQuery = "SELECT \"CategoryId\" FROM OQCN where \"CatName\" = '{0}'";
                string qscriptQuery = "SELECT \"IntrnalKey\" FROM OUQR where \"QName\" = '{0}' and \"QCategory\" = {1}";
                string fmSearchID = Consultas.obtenerValor(string.Format(formattedSrQuery, bFormateada.formularioUID, bFormateada.elementoUID, bFormateada.columnaUID));
                string categoryID = Consultas.obtenerValor(string.Format(categoryQuery, bFormateada.categoriaQuery));
                string queryID = string.Empty;

                if (!string.IsNullOrEmpty(categoryID) && bFormateada.eliminarSiExiste)
                {
                    queryID = Consultas.obtenerValor(string.Format(qscriptQuery,
                        bFormateada.nombreQuery, categoryID));
                    eliminarQuery(queryID, categoryID);
                }
                else if (string.IsNullOrEmpty(categoryID))
                    categoryID = crearCategoriaQuery(bFormateada.categoriaQuery);

                queryID = crearQuery(bFormateada.nombreQuery,
                    Aplicacion.SBO_Company.DbServerType == SAPbobsCOM.BoDataServerTypes.dst_HANADB ?
                    bFormateada.scriptQueryHANA : bFormateada.scriptQuerySQL,
                    int.Parse(categoryID));

                queryID = Consultas.obtenerValor(string.Format(qscriptQuery,
                        bFormateada.nombreQuery, categoryID));

                if (!string.IsNullOrEmpty(categoryID) && !string.IsNullOrEmpty(queryID))
                {
                    oFormattedSearches = (SAPbobsCOM.FormattedSearches)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oFormattedSearches);
                    if (!string.IsNullOrEmpty(fmSearchID) && oFormattedSearches.GetByKey(int.Parse(fmSearchID)) && bFormateada.eliminarSiExiste)
                    {
                        oFormattedSearches.Remove();
                        Comunes.LiberarObjetoGenerico(oFormattedSearches);
                        oFormattedSearches = (SAPbobsCOM.FormattedSearches)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oFormattedSearches);
                    }

                    oFormattedSearches.FormID = bFormateada.formularioUID;
                    oFormattedSearches.ItemID = bFormateada.elementoUID;
                    if (bFormateada.columnaUID != "-1") { oFormattedSearches.ColumnID = bFormateada.columnaUID; }
                    oFormattedSearches.Action = SAPbobsCOM.BoFormattedSearchActionEnum.bofsaQuery;
                    oFormattedSearches.QueryID = int.Parse(queryID);
                    if (bFormateada.actualizarAuto && !string.IsNullOrEmpty(bFormateada.campoActualizacionAuto))
                    {
                        oFormattedSearches.Refresh = SAPbobsCOM.BoYesNoEnum.tYES;
                        if (bFormateada.columnaUID == "-1") { oFormattedSearches.ByField = SAPbobsCOM.BoYesNoEnum.tYES; }
                        else { oFormattedSearches.ByField = SAPbobsCOM.BoYesNoEnum.tNO; }
                        oFormattedSearches.FieldID = bFormateada.campoActualizacionAuto;
                        oFormattedSearches.ForceRefresh = bFormateada.forzarActualizacion ?
                            SAPbobsCOM.BoYesNoEnum.tYES : SAPbobsCOM.BoYesNoEnum.tNO;
                    }
                    else oFormattedSearches.Refresh = SAPbobsCOM.BoYesNoEnum.tNO;

                    if (oFormattedSearches.Add() != 0)
                        BarraEstado.mostrarError(string.Format("No se pudo crear la busqueda formateada {0}. Error {1}",
                            bFormateada.nombreQuery, Aplicacion.SBO_Company.GetLastErrorDescription()));
                    else
                        BarraEstado.mostrarMensajeExito(string.Format("Se registró la búsqueda formateada {0}", bFormateada.nombreQuery));
                }

            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oFormattedSearches);
            }
            return res;
        }

        private string crearQuery(string queryName, string query, int categoryID)
        {
            var res = string.Empty;
            SAPbobsCOM.UserQueries oUserQueries = null;
            try
            {
                oUserQueries = (SAPbobsCOM.UserQueries)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oUserQueries);
                oUserQueries.Query = query;
                oUserQueries.QueryCategory = categoryID;
                oUserQueries.QueryDescription = queryName;

                if (oUserQueries.Add() != 0)
                {
                    BarraEstado.mostrarError(string.Format("No se pudo crear el query {0}, category {1}. Error {2}",
                        queryName, categoryID,
                        Aplicacion.SBO_Company.GetLastErrorDescription()));
                }
                else
                {
                    res = Aplicacion.SBO_Company.GetNewObjectKey();
                    BarraEstado.mostrarMensajeExito(string.Format("Se registró el query {0}", queryName));
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oUserQueries);
            }

            return res;
        }

        private void eliminarQuery(string queryID, string categoryID)
        {
            SAPbobsCOM.UserQueries oUserQueries = null;
            try
            {
                if (!string.IsNullOrEmpty(queryID) && !string.IsNullOrEmpty(categoryID))
                {
                    oUserQueries = (SAPbobsCOM.UserQueries)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oUserQueries);
                    oUserQueries.GetByKey(int.Parse(queryID), int.Parse(categoryID));
                    if (oUserQueries.Remove() != 0)
                    {
                        BarraEstado.mostrarError(string.Format("No se pudo eliminar el query qID {0} cID {1}. Error {2}",
                            queryID, categoryID, Aplicacion.SBO_Company.GetLastErrorDescription()));
                    }
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oUserQueries);
            }
        }

        private string crearCategoriaQuery(string queryCategory)
        {
            var res = string.Empty;
            SAPbobsCOM.QueryCategories oQueryCategories = null;
            try
            {
                oQueryCategories = (SAPbobsCOM.QueryCategories)Aplicacion.SBO_Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oQueryCategories);
                oQueryCategories.Name = queryCategory;
                oQueryCategories.Permissions = "YYYYYYYYYYYYYYYYYYYY";
                if (oQueryCategories.Add() != 0)
                {
                    BarraEstado.mostrarError(string.Format("No se pudo crear la categoría {0}. Error {1}",
                        queryCategory, Aplicacion.SBO_Company.GetLastErrorDescription()));
                }
                else
                {
                    res = Aplicacion.SBO_Company.GetNewObjectKey();
                    BarraEstado.mostrarMensajeExito(string.Format("Se creó la categoría {0}", queryCategory));
                }
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oQueryCategories);
            }

            return res;
        }
        #endregion

        #region CREACIÓN DE REPORTES CRYSTAL REPORTS B1
        private bool crearReporte(SAPReporte rpt)
        {
            var res = true;

            SAPbobsCOM.ReportLayoutsService oLayoutService = null;
            SAPbobsCOM.ReportLayoutParams oReportLayoutParams = null;
            SAPbobsCOM.ReportLayout oReport = null;
            SAPbobsCOM.ReportLayoutParams oNewReportParams = null;
            SAPbobsCOM.CompanyService oCompanyService = null;
            SAPbobsCOM.BlobParams oBlobParams = null;
            SAPbobsCOM.BlobTableKeySegment oKeySegment = null;
            SAPbobsCOM.Blob oBlob = null;
            string newReportCode = string.Empty;
            string reportCode = string.Empty;

            try
            {
                string queryReportCode = "Select \"DocCode\" from RDOC where \"Notes\" = '{0}'";
                reportCode = Consultas.obtenerValor(string.Format(queryReportCode, rpt.alias));

                oLayoutService = (SAPbobsCOM.ReportLayoutsService)Aplicacion.SBO_Company
                    .GetCompanyService().GetBusinessService(SAPbobsCOM.ServiceTypes.ReportLayoutsService);

                if (!string.IsNullOrEmpty(reportCode) && rpt.eliminarSiExiste)
                {
                    oReportLayoutParams = (SAPbobsCOM.ReportLayoutParams)oLayoutService
                        .GetDataInterface(SAPbobsCOM.ReportLayoutsServiceDataInterfaces.rlsdiReportLayoutParams);
                    oReportLayoutParams.LayoutCode = reportCode;
                    oLayoutService.DeleteReportLayout(oReportLayoutParams);
                }

                oReport = (SAPbobsCOM.ReportLayout)oLayoutService
                    .GetDataInterface(SAPbobsCOM.ReportLayoutsServiceDataInterfaces.rlsdiReportLayout);
                oReport.Name = rpt.nombre.Length > 120 ? rpt.nombre.Substring(0, 120) : rpt.nombre;
                oReport.Remarks = rpt.alias;
                oReport.TypeCode = "RCRI";
                oReport.Author = "MSS Seidor Perú S.A.C.";
                oReport.Category = SAPbobsCOM.ReportLayoutCategoryEnum.rlcCrystal;

                oNewReportParams = (SAPbobsCOM.ReportLayoutParams)oLayoutService.AddReportLayoutToMenu(oReport, rpt.menuUID);
                newReportCode = oNewReportParams.LayoutCode;

                oCompanyService = Aplicacion.SBO_Company.GetCompanyService();
                oBlobParams = (SAPbobsCOM.BlobParams)oCompanyService.GetDataInterface(SAPbobsCOM.CompanyServiceDataInterfaces.csdiBlobParams);
                oBlobParams.Table = "RDOC";
                oBlobParams.Field = "Template";

                oKeySegment = (SAPbobsCOM.BlobTableKeySegment)oBlobParams.BlobTableKeySegments.Add();
                oKeySegment.Name = "DocCode";
                oKeySegment.Value = newReportCode;

                oBlob = (SAPbobsCOM.Blob)oCompanyService.GetDataInterface(SAPbobsCOM.CompanyServiceDataInterfaces.csdiBlob);
                oBlob.Content = Convert.ToBase64String(rpt.recursoRPT, 0, rpt.recursoRPT.Length);
                oCompanyService.SetBlob(oBlobParams, oBlob);

                BarraEstado.mostrarMensajeExito(string.Format("Se registró el reporte {0}", rpt.nombre));
            }
            catch (Exception ex)
            {
                BarraEstado.mostrarError(ex);
            }
            finally
            {
                Comunes.LiberarObjetoGenerico(oLayoutService);
                Comunes.LiberarObjetoGenerico(oReportLayoutParams);
                Comunes.LiberarObjetoGenerico(oReport);
                Comunes.LiberarObjetoGenerico(oNewReportParams);
                Comunes.LiberarObjetoGenerico(oCompanyService);
                Comunes.LiberarObjetoGenerico(oBlobParams);
                Comunes.LiberarObjetoGenerico(oKeySegment);
                Comunes.LiberarObjetoGenerico(oBlob);
            }
            return res;
        }
        #endregion
    }
}