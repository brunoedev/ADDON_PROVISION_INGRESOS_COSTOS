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
        var asientorev = $.request.parameters.get('asientorev');
        var factura = $.request.parameters.get('factura');
        var tdoc = $.request.parameters.get('tdoc');

        var tabfactcab;
        var query;
        var query2;
        
        if(tdoc === 'IEM') //Ingresos entrega mercaderia
        {
            tabfactcab = functions.TAB_FACTURA_CAB_I_ENTREGA;
        }
        if(tdoc === 'CEM') //compras entrada mercaderia
        {
            tabfactcab = functions.TAB_FACTURA_CAB_C_ENTRADA;
        }
        if(tdoc === 'CSD') //compras sol devolucion
        {
            tabfactcab = functions.TAB_FACTURA_CAB_C_DEVOL;
        }
        if(tdoc === 'ISD') //ingresos sol devolucion
        {
            tabfactcab = functions.TAB_FACTURA_CAB_I_DEVOL;
        }
        
        query = 'UPDATE '+database+'."OJDT" ' +
                    'SET "U_MSS_IC_CODIC" = \'\', ' +
                    '"U_MSS_IC_NRECOM" = \'\', "U_MSS_IC_NFACT"  = \'\' '+
                    'WHERE "TransId" = \''+asientorev+'\' ';
        
        objCount = functions.updateData(query);

        if(objCount > 0)
        {
            query2 = 'UPDATE '+database+'.'+tabfactcab+' ' +
                    'SET "U_MSS_IC_ESTADO" = \'S\' ' +
                    'WHERE "DocEntry" = \''+factura+'\' ';
        
            objCount = functions.updateData(query2);
            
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