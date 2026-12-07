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
        var oper = $.request.parameters.get('oper');
        //var moneda = $.request.parameters.get('moneda');
        
        var query;
        
        query = 'SELECT "Rate" FROM '+database+'."ORTT" ' +
                'WHERE "Currency" = \'USD\' '+
                'AND "RateDate" = ( '+
                'SELECT A."RefDate" FROM '+database+'."@MSSIC_PINGCOS" P '+
                'INNER JOIN '+database+'."OJDT" A ON P."U_MSSIC_NASIE" = TO_VARCHAR(A."TransId") '+
                'WHERE "Code" = \''+oper +'\') ';
                    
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