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

try
{
    val = functions.validateInput(functions.METHOD_GET, true);
	
	if (val.success)
	{
	    var database = $.request.parameters.get('database');
        var code = $.request.parameters.get('code');
        var asientorev = $.request.parameters.get('asientorev');
        var numrec = $.request.parameters.get('numrec');
        var factura = $.request.parameters.get('factura');
        
        var query = 'UPDATE '+database+'."OJDT" ' +
                    'SET "U_MSS_IC_CODIC" = \''+ code+ '\', ' +
                    '"U_MSS_IC_NRECOM" = \'' +numrec +'\', "U_MSS_IC_NFACT"  = \''+ factura +'\' '+
                    'WHERE "TransId" = \''+asientorev+'\' ';
        
        objCount = functions.updateData(query);

        if(objCount > 0)
        {
            objType = Constants.SUCCESS_OBJECT_RESPONSE;
            objResult = functions.CreateJSONMessage(100, "Operacion actualizada. ");
        }
        else
        {
            objType = Constants.ERROR_MESSAGE_RESPONSE;  
		    objResult = functions.CreateJSONMessage(-101, "No se pudo completar la actualizacion." + query);
        }
	}else{
	    objType = Constants.ERROR_MESSAGE_RESPONSE;  
	    objResult = functions.CreateJSONMessage(-100,val.message);// "No ha ingresado los parámetros de entrada.");
	}
	
    objResponse = functions.CreateResponse(objType, objResult, objCount);
	functions.DisplayJSON(objResponse,objType);
}
catch(e){
    objType = Constants.ERROR_MESSAGE_RESPONSE;
	objError = functions.CreateJSONMessage(-9703000, e.message);
	objResponse = functions.CreateResponse(objType, objError, 1);
	functions.DisplayJSON(objResponse,objType);
}