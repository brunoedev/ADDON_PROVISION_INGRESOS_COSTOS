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
        var query;

         query = ' SELECT O."Code", O."U_MSSIC_PROIC", "U_MSSIC_PERIO", "U_MSSIC_TDOCU", "U_MSSIC_ESTAD", ' +
                    '"U_MSSIC_MONED", "U_MSSIC_INCIGV", "U_MSSIC_NASIE", D."DocEntry", O."U_MSSIC_FACHIS", '+
                    'SUM(DD."LineTotal") AS "SUBTOTALSOL", SUM(DD."LineVat") AS "IGVSOL", '+
                    'SUM(DD."TotalFrgn") AS "SUBTOTALUSD", SUM(DD."LineVatlF") AS "IGVUSD", '+
                    'SUM(DD."LineTotal" + DD."LineVat") AS "TOTALSOL", '+
                    'SUM(DD."TotalFrgn" + DD."LineVatlF") AS "TOTALUSD" '+
                    'FROM '+database+'."@MSSIC_PINGCOS" O '+
                    'INNER JOIN '+database+'."ODLN" D ON D."DocEntry" = O."U_MSSIC_NUMOP" '+
                    'INNER JOIN '+database+'."DLN1" DD ON D."DocEntry" = DD."DocEntry" '+
                    'WHERE "U_MSSIC_ESTAD" IN (\'P\',\'F\')'+
                    'AND "U_MSSIC_TDOCU" IN (\'IEM\')'+
                    //'AND IFNULL(O."U_MSSIC_FACHIS",\'\') = \'\' '+
                    'GROUP BY O."Code", O."U_MSSIC_PROIC", "U_MSSIC_PERIO", "U_MSSIC_TDOCU", "U_MSSIC_ESTAD", '+
                    '"U_MSSIC_MONED", "U_MSSIC_INCIGV", "U_MSSIC_NASIE", D."DocEntry", O."U_MSSIC_FACHIS" ' +
                    'UNION ALL '+
                    ' SELECT O."Code", O."U_MSSIC_PROIC", "U_MSSIC_PERIO", "U_MSSIC_TDOCU", "U_MSSIC_ESTAD", ' +
                    '"U_MSSIC_MONED", "U_MSSIC_INCIGV", "U_MSSIC_NASIE", D."DocEntry", O."U_MSSIC_FACHIS", '+
                    'SUM(DD."LineTotal") AS "SUBTOTALSOL", SUM(DD."LineVat") AS "IGVSOL", '+
                    'SUM(DD."TotalFrgn") AS "SUBTOTALUSD", SUM(DD."LineVatlF") AS "IGVUSD", '+
                    'SUM(DD."LineTotal" + DD."LineVat") AS "TOTALSOL", '+
                    'SUM(DD."TotalFrgn" + DD."LineVatlF") AS "TOTALUSD" '+
                    'FROM '+database+'."@MSSIC_PINGCOS" O '+
                    'INNER JOIN '+database+'."OPDN" D ON D."DocEntry" = O."U_MSSIC_NUMOP" '+
                    'INNER JOIN '+database+'."PDN1" DD ON D."DocEntry" = DD."DocEntry" '+
                    'WHERE "U_MSSIC_ESTAD" IN (\'P\',\'F\') '+
                    'AND "U_MSSIC_TDOCU" IN (\'CEM\') '+
                    //'AND IFNULL(O."U_MSSIC_FACHIS",\'\') = \'\' '+
                    'GROUP BY O."Code", O."U_MSSIC_PROIC", "U_MSSIC_PERIO", "U_MSSIC_TDOCU", "U_MSSIC_ESTAD", '+
                    '"U_MSSIC_MONED", "U_MSSIC_INCIGV", "U_MSSIC_NASIE", D."DocEntry", O."U_MSSIC_FACHIS"';
                	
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