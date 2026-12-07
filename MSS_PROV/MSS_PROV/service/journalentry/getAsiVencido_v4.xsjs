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
         var dias = $.request.parameters.get('dias');
         
         var query = 'SELECT O."Code", ' +
                			' O."U_MSSIC_NUMOP", ' +	
                			' O."U_MSSIC_PROIC", ' +
                			' O."U_MSSIC_TDOCU", ' +
                			' O."U_MSSIC_NASIE", ' +
                			' O."U_MSSIC_ESTAD", ' +
                			' A."Memo", ' +
                			' C."Currency" AS "CLPR_MONEDA" ' +
                    'FROM '+database+'."OJDT" A ' +
                    'INNER JOIN '+database+'."@MSSIC_PINGCOS" O ON A."TransId" = O."U_MSSIC_NASIE" ' +
                    'INNER JOIN '+database+'."OCRD" C ON C."CardCode" = O."U_MSSIC_CCLPR" ' +
                    'WHERE O."U_MSSIC_ESTAD" IN (\'P\',\'F\') ' +
                    'AND DAYS_BETWEEN(A."RefDate", CURRENT_DATE) >= '+dias+';';
                    //'AND O."Code" = \'1893\';';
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