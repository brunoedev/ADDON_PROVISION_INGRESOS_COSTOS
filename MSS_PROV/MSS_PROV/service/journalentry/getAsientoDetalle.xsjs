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
         var nroasiento = $.request.parameters.get('nroasiento');
         
         var query = 'SELECT J."TransId", J1."Line_ID", J1."Account", J1."FCCurrency",  ' +
                			' J1."Debit", J1."Credit", J1."BalDueDeb", J1."BalDueCred"  ' +	
                			' FROM '+database+'."OJDT" J ' +
                			' INNER JOIN '+database+'."JDT1" J1 ON J."TransId" = J1."TransId" ' +
                	' WHERE J."TransId" =  \''+ nroasiento +'\' ';
	                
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