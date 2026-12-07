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

         query = ' SELECT O."Code", D."TransId", TO_VARCHAR(D."RefDate", \'YYYYMMDD\') AS "RefDate", JD."Debit", JD."FCDebit", JD."Credit", JD."FCCredit", ' +
                    'JD."BalDueDeb", JD."BalDueCred", JD."BalFcDeb", JD."BalFcCred" '+
                    'FROM '+database+'."@MSSIC_PINGCOS" O INNER JOIN '+database+'."OJDT" D ON D."TransId" = O."U_MSSIC_NASIE" '+
                    'INNER JOIN '+database+'."JDT1" JD ON D."TransId" = JD."TransId" AND JD."Line_ID" = 0 '+
                    'WHERE "U_MSSIC_ESTAD" IN (\'P\',\'F\') ';
                	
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