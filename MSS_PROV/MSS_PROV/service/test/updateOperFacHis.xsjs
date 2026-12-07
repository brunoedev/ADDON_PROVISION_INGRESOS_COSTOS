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
        var oper = $.request.parameters.get('oper');
        var fact = $.request.parameters.get('fact');

        var tabfactcab;
        var query;
        var query2;
        
        
        query = 'UPDATE '+database+'."@MSSIC_PINGCOS" ' +
                    'SET "U_MSSIC_ESTAD" = \'F\', ' +
                    '"U_MSSIC_FREVE" = \'\', "U_MSSIC_NASIER"  = \'\' , "U_MSSIC_NRECOM"  = \'\', "U_MSSIC_FACHIS"  = \''+fact+'\' '+
                    'WHERE "Code" = \''+oper+'\' ';
        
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