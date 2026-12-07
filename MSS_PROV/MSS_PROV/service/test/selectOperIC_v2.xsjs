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
        var query;

         query = ' SELECT DISTINCT "Code", "U_MSSIC_ESTAD", "U_MSSIC_PROIC", "U_MSSIC_TDOCU", ' +
                    '"U_MSSIC_PERIO", "U_MSSIC_NUMOP",  "U_MSSIC_MONED", "U_MSSIC_NASIE" '+
                    'FROM '+database+'."@MSSIC_PINGCOS" O '+
                    'INNER JOIN '+database+'."OJDT" J ON O."U_MSSIC_NASIE" = J."TransId" '+
                    'INNER JOIN '+database+'."JDT1" JJ ON J."TransId" = JJ."TransId" AND JJ."Line_ID" = 0 '+
                    'WHERE O."U_MSSIC_ESTAD" = \'R\' AND (JJ."BalDueDeb" > 0 OR JJ."BalDueCred" > 0) ';
                	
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