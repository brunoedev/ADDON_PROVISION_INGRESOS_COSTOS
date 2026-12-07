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
        var toper = $.request.parameters.get('toper');
        var tdoc = $.request.parameters.get('tdoc');
        var code = $.request.parameters.get('code');
        var asientorev = $.request.parameters.get('asientorev');
        var numrec = $.request.parameters.get('numrec');
        var vencido = $.request.parameters.get('vencido');
        var estado = $.request.parameters.get('estado');
        var asientocancel = $.request.parameters.get('asientocancel');
        var reprovisionar = $.request.parameters.get('reprovisionar');
        
        var query = 'UPDATE '+database+'."@MSSIC_PINGCOS" ' +
                    'SET "U_MSSIC_ESTAD" = \''+estado+'\', "U_MSSIC_NASIER" = \''+asientorev+'\' ' + ', "U_MSSIC_NRECOM" = \''+numrec+'\' ' +
                    ', "U_MSSIC_VENCI" = \''+vencido+'\', "U_MSSIC_ASICAN"  = \''+asientocancel+'\', "U_MSSIC_REPROV" = \''+reprovisionar+'\' '+
                    ', "U_MSSIC_FREVE" = CURRENT_DATE ' +
                    'WHERE "Code" = \''+code+'\' ';
                    //'AND "U_MSSIC_PROIC" = \''+toper+'\' '+
                    //'AND "U_MSSIC_TDOCU" = \''+tdoc+'\' '+
                    //'AND "U_MSSIC_VENCI" = \'N\'; ';
        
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