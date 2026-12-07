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
        var periodos = $.request.parameters.get('periodos');
        var taboper;
        var tabfact;
        var basetype;
        var query;
        
        if(tdoc === 'IEM') //Ingresos entrega mercaderia
        {
            tabfact = functions.TAB_IN_FACT;
        }
        if(tdoc === 'CEM') //compras entrada mercaderia
        {
            tabfact = functions.TAB_CS_FACT;
        }
        if(tdoc === 'CSD') //compras sol devolucion
        {
            tabfact = functions.TAB_CS_DEV;
        }
        if(tdoc === 'ISD') //ingresos sol devolucion
        {
            tabfact = functions.TAB_IN_DEV;
        }
        
        query = 'UPDATE '+database+'."@MSSIC_PINGCOS" ' +
                    'SET "U_MSSIC_ESTAD" = \'C\', ' +
                    '"U_MSSIC_CANCEL" = \'Y\' ' +
                    'WHERE "Code" IN ( ' +
                    	'SELECT DISTINCT "Code" FROM '+database+'."@MSSIC_PINGCOS" O ' +
                    	'INNER JOIN '+database+'.'+tabfact+' F ON F."DocEntry" = O."U_MSSIC_NUMOP" ' +
                    	'WHERE O."U_MSSIC_PERIO" IN ('+periodos+') ' +
                    	'AND O."U_MSSIC_ESTAD" = \'P\' '+
                    	'AND O."U_MSSIC_PROIC" = \''+toper+'\' ' +
                    	'AND O."U_MSSIC_TDOCU" = \''+tdoc+'\' '+
                    	'AND F."CANCELED" = \'Y\'); ';
        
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