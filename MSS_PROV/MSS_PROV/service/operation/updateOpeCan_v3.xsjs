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
        var tabcabecera;
        var tabdetalle;
        var basetype;
        var query;
        var query2;
        
        if(tdoc === 'IEM') //Ingresos entrega mercaderia
        {
            tabcabecera = functions.TAB_IN_ENT;
            tabdetalle = functions.TAB_IN_ENT1;
            basetype = functions.BASE_TYPE_I_ENTREGA;
        }
        if(tdoc === 'CEM') //compras entrada mercaderia
        {
            tabcabecera = functions.TAB_CS_ENT;
            tabdetalle = functions.TAB_CS_ENT1;
            basetype = functions.BASE_TYPE_C_ENTRADA;
        }
        if(tdoc === 'CSD') //compras sol devolucion
        {
            tabcabecera = functions.TAB_CS_DME;
            tabdetalle = functions.TAB_CS_DME1;
            basetype = functions.BASE_TYPE_C_DEVOL;
        }
        if(tdoc === 'ISD') //ingresos sol devolucion
        {
            tabcabecera = functions.TAB_IN_DME;
            tabdetalle = functions.TAB_IN_DME1;
            basetype = functions.BASE_TYPE_I_DEVOL;
        }
        
        query = 'SELECT "Code", "DocDate" ' +
                'FROM ( ' +
                '    	SELECT DISTINCT O."Code",TO_VARCHAR (C."DocDate",\'yyyyMMdd\') AS "DocDate" ' +
                '    	FROM '+database+'."@MSSIC_PINGCOS" O ' +
                '    	INNER JOIN '+database+'.'+tabcabecera+' D ' +
                '    	ON D."DocEntry" = O."U_MSSIC_NUMOP" ' +
                '    	INNER JOIN '+database+'.'+tabdetalle+' CC ' +
                '    	ON D."DocEntry" = CC."BaseEntry" ' +
                '    	AND CC."BaseType" = \''+basetype+'\' ' +
                //'    	AND CC."BaseLine" = \'0\' ' +
                '    	INNER JOIN '+database+'.'+tabcabecera+' C ' +
                '    	ON C."DocEntry" = CC."DocEntry" ' +
                '    	WHERE O."U_MSSIC_PERIO" IN ('+periodos+') ' +
                '       AND O."U_MSSIC_ESTAD" IN (\'P\',\'F\') ' +
                '       AND O."U_MSSIC_PROIC" = \''+toper+'\' ' +
                '       AND O."U_MSSIC_TDOCU" = \''+tdoc+'\' ' +
                '    	AND D."CANCELED" = \'Y\' ' +
                '    	AND D."DocStatus" = \'C\' ' +
                    	
                '   	UNION ALL ' +
                    	
                '    	SELECT DISTINCT O."Code",TO_VARCHAR (D."UpdateDate",\'yyyyMMdd\') ' +
                '    	FROM '+database+'."@MSSIC_PINGCOS" O ' +
                '    	INNER JOIN '+database+'.'+tabcabecera+' D ' +
                '    	ON D."DocEntry" = O."U_MSSIC_NUMOP" ' +
                '    	WHERE O."U_MSSIC_PERIO" IN ('+periodos+') ' +
                '       AND O."U_MSSIC_ESTAD" IN (\'P\',\'F\') ' + 
                '       AND O."U_MSSIC_PROIC" = \''+toper+'\' ' +
                '       AND O."U_MSSIC_TDOCU" = \''+tdoc+'\' ' +
                '    	AND D."CANCELED" = \'N\' ' +
                '    	AND D."DocStatus" = \'C\' ' +	
                //'    	AND D."InvntSttus" = \'O\' ' +
                '    ) ';

    	val.data = functions.execQuery(query);
        val.size = val.data.length;
        
        if(val.size > 0)
        {
            var i;
            for(i = 0; i < val.size ; i++)
            {
                query2 = 'UPDATE '+database+'."@MSSIC_PINGCOS" ' +
                    ' SET "U_MSSIC_ESTAD" = \'C\', ' +
                    ' "U_MSSIC_CANCEL" = \'Y\', ' +
                    ' "U_MSSIC_FECAN" = \''+val.data[i].DocDate+'\' ' +
                    'WHERE "Code" IN ( \''+val.data[i].Code+'\' ) ';
            	objCount += functions.updateData(query2);
            }
        }

        if(objCount > 0)
        {
            objType = Constants.SUCCESS_OBJECT_RESPONSE;
            objResult = functions.CreateJSONMessage(100, "Operacion actualizada. ");
        }
        else
        {
            objType = Constants.ERROR_MESSAGE_RESPONSE;  
		    objResult = functions.CreateJSONMessage(-101, "No se actualizaron registros.");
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