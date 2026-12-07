$.import("MSS_PROV.Functions", "Functions");
$.import("MSS_PROV.Constants", "Constants");
var functions = $.MSS_PROV.Functions;
var Constants = $.MSS_PROV.Constants;
var val = functions.res;
var objResponse;
var objError;
var objResult;
var objType;
var objCount = 0;

try {
	val = functions.validateInput(functions.METHOD_GET, true);

	if (val.success) {
		var database = $.request.parameters.get('database');
		var tdoc = $.request.parameters.get('tdoc');
		var docentry = $.request.parameters.get('docentry');
		var asiento = $.request.parameters.get('asiento');
		var asientoTC = $.request.parameters.get('asientoTC');
		var recon = $.request.parameters.get('recon');
		var code = $.request.parameters.get('code');
		var estado = $.request.parameters.get('estado');

		var taboper;
		var tabfactcab;
		var basetype;
		var query;
		var query2;

		if (tdoc === 'IEM') //Ingresos entrega mercaderia
		{
			tabfactcab = functions.TAB_FACTURA_CAB_I_ENTREGA;
		}
		if (tdoc === 'CEM') //compras entrada mercaderia
		{
			tabfactcab = functions.TAB_FACTURA_CAB_C_ENTRADA;
		}
		if (tdoc === 'CSD') //compras sol devolucion
		{
			tabfactcab = functions.TAB_FACTURA_CAB_C_DEVOL;
		}
		if (tdoc === 'ISD') //ingresos sol devolucion
		{
			tabfactcab = functions.TAB_FACTURA_CAB_I_DEVOL;
		}
		if (tdoc === 'IEM') {
			query = 'UPDATE ' + database + '.' + tabfactcab + ' SET "U_MSS_IC_CODIC" = \'' + code + '\', "U_MSS_IC_NRARV" = \'' + asientoTC +
				'\', "U_MSS_IC_NASIER" = \'' + asiento + '\', ' +
				' "U_MSS_IC_NRECOM" = \'' + recon + '\', "U_MSS_IC_ESTADO" = \'' + estado + '\' ' +
				' WHERE "DocEntry" IN (' + docentry + ') ';

		} else {
			query = 'UPDATE ' + database + '.' + tabfactcab + ' SET "U_MSS_IC_CODIC" = \'' + code + '\', "U_MSS_IC_NRATC" = \'' + asientoTC +
				'\', "U_MSS_IC_NASIER" = \'' + asiento + '\', ' +
				' "U_MSS_IC_NRECOM" = \'' + recon + '\', "U_MSS_IC_ESTADO" = \'' + estado + '\' ' +
				' WHERE "DocEntry" IN (' + docentry + ') ';
		}
		objCount = functions.updateData(query);

		if (objCount > 0) {
			objType = Constants.SUCCESS_OBJECT_RESPONSE;
			objResult = functions.CreateJSONMessage(100, "Operacion actualizada. ");
		} else {
			objType = Constants.ERROR_MESSAGE_RESPONSE;
			objResult = functions.CreateJSONMessage(-101, "No se actualizaron registros." + query);
		}
	} else {
		objType = Constants.ERROR_MESSAGE_RESPONSE;
		objResult = functions.CreateJSONMessage(-100, val.message); // "No ha ingresado los parámetros de entrada.");
	}

	objResponse = functions.CreateResponse(objType, objResult, objCount);
	functions.DisplayJSON(objResponse, objType);
} catch (e) {
	objType = Constants.ERROR_MESSAGE_RESPONSE;
	objError = functions.CreateJSONMessage(-9703000, e.message);
	objResponse = functions.CreateResponse(objType, objError, 1);
	functions.DisplayJSON(objResponse, objType);
}