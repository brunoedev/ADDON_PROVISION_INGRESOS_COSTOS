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
         var toper = $.request.parameters.get('toper');
         var estado = $.request.parameters.get('estado');
         
         var query = 'SELECT O."Code", ' +
                			' O."U_MSSIC_NUMOP", ' +	
                			' O."U_MSSIC_PROIC", ' +
                			' O."U_MSSIC_TDOCU", ' +
                			' O."U_MSSIC_NASIE", ' +
                			' O."U_MSSIC_NASIER", ' +
                			' O."U_MSSIC_ESTAD", ' +
                			//' O."U_MSSIC_FECFA", ' +
                			' IFNULL(O."U_MSSIC_FECFA", A."RefDate") AS "U_MSSIC_FECFA", ' +
                			' O."U_MSSIC_FECAN", ' +
                			' O."U_MSSIC_INCIGV", ' +
                			' O."U_MSSIC_REPROV", ' +
                			' O."U_MSSIC_CCLPR", ' +
                			' O."U_MSSIC_MONED", ' +
                			' A."Memo" ,' +
                			' C."Currency" AS "CLPR_MONEDA" ' +
                	' FROM '+database+'."@MSSIC_PINGCOS" O ' +
                	' INNER JOIN '+database+'."OJDT" A ON A."TransId" = O."U_MSSIC_NASIE" ' +
                	' INNER JOIN '+database+'."OCRD" C ON C."CardCode" = O."U_MSSIC_CCLPR" ' +
                	' WHERE O."U_MSSIC_ESTAD" = \''+estado +'\' ' +
                	' AND O."U_MSSIC_PERIO" IN ('+periodo+')	' +
                	' AND O."U_MSSIC_PROIC" = \''+toper+'\' ' +
	                ' ORDER BY O."U_MSSIC_NUMOP";';
	                
         val.data = functions.execQuery(query);
         val.size = val.data.length;

        objType = Constants.SUCCESS_OBJECT_RESPONSE;
        objResult = functions.CreateJSONObject(val.status, JSON.stringify(val.data), 1);
        objCount = val.size;
        
    }else{
        objType = Constants.ERROR_MESSAGE_RESPONSE;
    	objResult = functions.CreateJSONMessage(val.status, val.message);
    }
    
    objResponse = functions.CreateResponse(objType, objResult, objCount);
	functions.DisplayJSON(objResponse, objType);
	
}catch(e){
    objType = Constants.ERROR_MESSAGE_RESPONSE;
	objError = functions.CreateJSONMessage(-9703000, e.message);
	objResponse = functions.CreateResponse(objType, objError, 1);
	functions.DisplayJSON(objResponse,objType);
}