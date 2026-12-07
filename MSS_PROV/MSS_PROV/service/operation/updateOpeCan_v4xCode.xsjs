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
		var toper = $.request.parameters.get('toper');
		var tdoc = $.request.parameters.get('tdoc');
		var periodos = $.request.parameters.get('periodos');
		var code = $.request.parameters.get('code');
		var docdate = $.request.parameters.get('docdate');
		var asientoreversion = $.request.parameters.get('asientoreversion');
		var docentryentrada = $.request.parameters.get('docentryentrada');
		var tabcabecera;
		var tabdetalle;
		var basetype;
		var query;
		var query2;

		if (tdoc === 'IEM') //Ingresos entrega mercaderia
		{
			tabcabecera = functions.TAB_IN_ENT;
			tabdetalle = functions.TAB_IN_ENT1;
			basetype = functions.BASE_TYPE_I_ENTREGA;
		}
		if (tdoc === 'CEM') //compras entrada mercaderia
		{
			tabcabecera = functions.TAB_CS_ENT;
			tabdetalle = functions.TAB_CS_ENT1;
			basetype = functions.BASE_TYPE_C_ENTRADA;
		}
		if (tdoc === 'CSD') //compras sol devolucion
		{
			tabcabecera = functions.TAB_CS_DME;
			tabdetalle = functions.TAB_CS_DME1;
			basetype = functions.BASE_TYPE_C_DEVOL;
		}
		if (tdoc === 'ISD') //ingresos sol devolucion
		{
			tabcabecera = functions.TAB_IN_DME;
			tabdetalle = functions.TAB_IN_DME1;
			basetype = functions.BASE_TYPE_I_DEVOL;
		}

		query2 = 'UPDATE ' + database + '."@MSSIC_PINGCOS" ' +
			' SET "U_MSSIC_ESTAD" = \'C\', ' +
			' "U_MSSIC_CANCEL" = \'Y\', ' +
			' "U_MSSIC_FECAN" = \'' + docdate + '\' ' +
			'WHERE "Code" IN ( \'' + code + '\' ) ';
		objCount += functions.updateData(query2);

		if (objCount > 0) {
			objType = Constants.SUCCESS_OBJECT_RESPONSE;
			objResult = functions.CreateJSONMessage(100, "Operacion actualizada. ");
		} else {
			objType = Constants.ERROR_MESSAGE_RESPONSE;
			objResult = functions.CreateJSONMessage(-101, "No se actualizaron registros.");
		}
		if (tdoc === 'CEM') //compras entrada mercaderia
		{
			objCount = 0;

			query2 = 'UPDATE ' + database + '."OPDN" ' +
				' SET "U_MSS_IC_NRARV" = \'' + asientoreversion + '\' ' +
				'WHERE "DocEntry" IN ( \'' + docentryentrada + '\' ) ';
			objCount += functions.updateData(query2);

			if (objCount > 0) {
				objType = Constants.SUCCESS_OBJECT_RESPONSE;
				objResult = functions.CreateJSONMessage(100, "Operacion actualizada. ");
			} else {
				objType = Constants.ERROR_MESSAGE_RESPONSE;
				objResult = functions.CreateJSONMessage(-101, "No se actualizaron registros.");
			}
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