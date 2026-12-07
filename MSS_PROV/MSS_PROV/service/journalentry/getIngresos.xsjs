$.import("MSS_PROV.Functions", "Functions");
$.import("MSS_PROV.Constants","Constants");
var functions = $.MSS_PROV.Functions;
var Constants = $.MSS_PROV.Constants;
var val = functions.res;
var objResponse;
var objError;
var objResult;
var objType;
var objCount = 0;
 
try{
    val = functions.validateInput(functions.METHOD_GET, true);
    if(val.success){
         var database = $.request.parameters.get('database');
         var periodo = $.request.parameters.get('periodo');
         var query = 'SELECT 	O."Code", ' +
			'O."U_MSSIC_NUMOP",	' +
			'\'I\' AS "TIPO_PROV", '+
			'O."U_MSSIC_CCLIE" AS "U_MSSIC_CCLPR", ' +
			'A."TransId", ' +
			'A."Line_ID", ' +
			'A."Account", ' +
			'A."ShortName", ' +
			'A."FCCurrency", ' +
			'A."Debit", ' +
			'A."Credit", ' +
			'A."SYSCred", ' +
			'A."SYSDeb", ' +
			'A."FCDebit", ' +
			'A."FCCredit", ' +
			'O."U_MSSIC_CCOS1", ' +
			'O."U_MSSIC_CCOS2", ' +
			'O."U_MSSIC_CCOS3", ' +
			'O."U_MSSIC_CCOS4", ' +
			'O."U_MSSIC_CCOS5", ' +
			'O."U_MSSIC_PROYE" ' +
	'FROM '+database+'."@MSSIC_PINGRE1" O ' +
	'LEFT JOIN '+database+'."JDT1" A ON A."TransId" = O."U_MSSIC_NASIE" ' +
	'WHERE O."U_MSSIC_ESTAD" = \'F\' ' +
	'AND O."Code" IN ('+periodo+')	' +
	'ORDER BY O."Code", A."TransId", A."Line_ID";';
         val.data = functions.execQuery(query);
         val.size = val.data.length;
         
         objType = Constants.SUCCESS_OBJECT_RESPONSE;
        objResult = functions.CreateJSONObject(val.status, JSON.stringify(val.data), 1);
        objCount = val.size;
    }else{
        objType = Constants.ERROR_MESSAGE_RESPONSE;
    	objResult = functions.CreateJSONMessage(val.status, val.message);  
    }
}catch(e){
    objType = Constants.ERROR_MESSAGE_RESPONSE;
	objError = functions.CreateJSONMessage(-9703000, e.message);
	objResponse = functions.CreateResponse(objType, objError, 1);
	functions.DisplayJSON(objResponse,objType);
}finally{
    objResponse = functions.CreateResponse(objType, objResult, objCount);
	functions.DisplayJSON(objResponse, objType);
}