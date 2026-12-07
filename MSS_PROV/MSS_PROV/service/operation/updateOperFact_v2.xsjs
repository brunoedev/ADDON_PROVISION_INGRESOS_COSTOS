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
        var tabfactcab;
        var basetype;
        var query;
        var query2;
        var folio_pref;
        var folio_num;
        
        if(tdoc === 'IEM') //Ingresos entrega mercaderia
        {
            tabfact = functions.TAB_FACTURA_I_ENTREGA;
            basetype = functions.BASE_TYPE_I_ENTREGA;
            tabfactcab = functions.TAB_FACTURA_CAB_I_ENTREGA;
            folio_pref = functions.I_PREF_FOLIO;
            folio_num = functions.I_NUM_FOLIO;
        }
        if(tdoc === 'CEM') //compras entrada mercaderia
        {
            tabfact = functions.TAB_FACTURA_C_ENTRADA;
            basetype = functions.BASE_TYPE_C_ENTRADA;
            tabfactcab = functions.TAB_FACTURA_CAB_C_ENTRADA;
            folio_pref = functions.C_PREF_FOLIO;
            folio_num = functions.C_NUM_FOLIO;
        }
        if(tdoc === 'CSD') //compras sol devolucion
        {
            tabfact = functions.TAB_NOTACRE_C_DEVOL;
            basetype = functions.BASE_TYPE_C_DEVOL;
            tabfactcab = functions.TAB_FACTURA_CAB_C_DEVOL;
            folio_pref = functions.C_PREF_FOLIO;
            folio_num = functions.C_NUM_FOLIO;
        }
        if(tdoc === 'ISD') //ingresos sol devolucion
        {
            tabfact = functions.TAB_NOTACRE_I_DEVOL;
            basetype = functions.BASE_TYPE_I_DEVOL;
            tabfactcab = functions.TAB_FACTURA_CAB_I_DEVOL;
            folio_pref = functions.I_PREF_FOLIO;
            folio_num = functions.I_NUM_FOLIO;
        }
        
        query = 'SELECT DISTINCT O."Code", O."U_MSSIC_NUMOP", FF."DocEntry",FF."DocNum", ' +
                    'FF."'+folio_pref+'" || \'-\' || FF."'+folio_num+'" AS "Folio",'+
                	'TO_VARCHAR (FF."DocDate",\'yyyyMMdd\') AS "DocDate",FF."UserSign" FROM '+database+'."@MSSIC_PINGCOS" O '+
                	'INNER JOIN '+database+'.'+tabfact+' F ON F."BaseEntry" = O."U_MSSIC_NUMOP" ' +
                	'INNER JOIN '+database+'.'+tabfactcab+' FF ON F."DocEntry" = FF."DocEntry"  ' +
                	'WHERE O."U_MSSIC_PERIO" IN ('+periodos+') ' +
                	'AND F."BaseType" = \''+basetype+'\' ' +
                	'AND O."U_MSSIC_ESTAD" = \'P\' '+
                	'AND O."U_MSSIC_PROIC" = \''+toper+'\' ' +
                	'AND O."U_MSSIC_TDOCU" = \''+tdoc+'\' '+
                	'AND FF."CANCELED" = \'N\' '+
                	'AND O."U_MSSIC_VENCI" = \'N\'; ';
    	val.data = functions.execQuery(query);
        val.size = val.data.length;
        
        if(val.size > 0)
        {
            var i;
            for(i = 0; i < val.size ; i++)
            {
                query2 = 'UPDATE '+database+'."@MSSIC_PINGCOS" ' +
                    'SET "U_MSSIC_ESTAD" = \'F\', ' +
                    ' "U_MSSIC_SALDON" = 0, ' +
                    ' "U_MSSIC_SALDOE" = 0, ' +
                    ' "U_MSSIC_CODFA" = \''+val.data[i].DocEntry+'\', ' +
                    ' "U_MSSIC_NROFA" = \''+val.data[i].DocNum+'\', ' +
                    ' "U_MSSIC_FOLFA" = \''+val.data[i].Folio+'\', ' +
                    ' "U_MSSIC_FECFA" = \''+val.data[i].DocDate+'\', ' +
                    ' "U_MSSIC_USUFA" = \''+val.data[i].UserSign+'\' ' +
                    'WHERE "U_MSSIC_NUMOP" IN ( \''+val.data[i].U_MSSIC_NUMOP+'\' ) '+
                    'AND "Code" IN ( \''+val.data[i].Code+'\' ); ';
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
		    objResult = functions.CreateJSONMessage(-101, "No se actualizaron registros." + query2);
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