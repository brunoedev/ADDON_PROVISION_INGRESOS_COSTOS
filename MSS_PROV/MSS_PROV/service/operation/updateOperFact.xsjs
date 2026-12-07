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
        var periodos = $.request.parameters.get('periodos');
        var taboper;
        var tabfact;
        var basetype;
        
        if(toper === 'I')
        {
            tabfact = functions.TAB_INGRESO_FACT;
            basetype = functions.BASE_TYPE_I;
        }
        else if(toper === 'C')
        {
            tabfact = functions.TAB_COSTO_FACT;
            basetype = functions.BASE_TYPE_C;
        }
        
        var query = 'UPDATE '+database+'."@MSSIC_PINGCOS" ' +
                    'SET "U_MSSIC_ESTAD" = \'F\', ' +
                    ' "U_MSSIC_SALDON" = 0, ' +
                    ' "U_MSSIC_SALDOE" = 0 ' +
                    'WHERE "U_MSSIC_NUMOP" IN ( ' +
                    	'SELECT DISTINCT "U_MSSIC_NUMOP" FROM '+database+'."@MSSIC_PINGCOS" O ' +
                    	'INNER JOIN '+database+'.'+tabfact+' F ON F."BaseEntry" = O."U_MSSIC_NUMOP" ' +
                    	'WHERE O."U_MSSIC_PERIO" IN ('+periodos+') ' +
                    	'AND "BaseType" = \''+basetype+'\' ' +
                    	'AND "U_MSSIC_ESTAD" = \'P\' ) '+
                    	'AND "U_MSSIC_PROIC" = \''+toper+'\'; ';
        
        objCount = functions.updateData(query);

        if(objCount > 0)
        {
            objType = Constants.SUCCESS_OBJECT_RESPONSE;
            objResult = functions.CreateJSONMessage(100, "Operacion actualizada. ");
        }
        else
        {
            objType = Constants.ERROR_MESSAGE_RESPONSE;  
		    objResult = functions.CreateJSONMessage(-101, "No se actualizaron registros." + query);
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