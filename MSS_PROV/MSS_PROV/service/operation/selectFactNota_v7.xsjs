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
        //var toper = $.request.parameters.get('toper');
        var tdoc = $.request.parameters.get('tdoc');
        var code = $.request.parameters.get('code');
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
            taboper = functions.TAB_IN_FACT;
            tabfact = functions.TAB_FACTURA_I_ENTREGA;
            basetype = functions.BASE_TYPE_I_ENTREGA;
            tabfactcab = functions.TAB_FACTURA_CAB_I_ENTREGA;
        }
        if(tdoc === 'CEM') //compras entrada mercaderia
        {
            taboper = functions.TAB_CS_FACT;
            tabfact = functions.TAB_FACTURA_C_ENTRADA;
            basetype = functions.BASE_TYPE_C_ENTRADA;
            tabfactcab = functions.TAB_FACTURA_CAB_C_ENTRADA;
        }
        if(tdoc === 'CSD') //compras sol devolucion
        {
            taboper = functions.TAB_CS_DEV;
            tabfact = functions.TAB_NOTACRE_C_DEVOL;
            basetype = functions.BASE_TYPE_C_DEVOL;
            tabfactcab = functions.TAB_FACTURA_CAB_C_DEVOL;
        }
        if(tdoc === 'ISD') //ingresos sol devolucion
        {
            taboper = functions.TAB_IN_DEV;
            tabfact = functions.TAB_NOTACRE_I_DEVOL;
            basetype = functions.BASE_TYPE_I_DEVOL;
            tabfactcab = functions.TAB_FACTURA_CAB_I_DEVOL;
        }
         
         query = 'SELECT O."Code", O."U_MSSIC_NUMOP", O."U_MSSIC_PROIC",  O."U_MSSIC_FECAN", O."U_MSSIC_REPROV",' +
                    'O."U_MSSIC_TDOCU", D."DocTotal" AS "DocTotal_OPE", D."DocTotalFC" AS "DocTotalFC_OPE", '+
                    'D."VatSum" AS "VatSum_OPE", D."VatSumFC" AS "VatSumFC_OPE",  '+
                    'O."U_MSSIC_NASIE",O."U_MSSIC_NASIER",O."U_MSSIC_MONED", O."U_MSSIC_ESTAD", '+
                    'IFNULL(O."U_MSSIC_TPCAM",0) AS "U_MSSIC_TPCAM",'+
                	'FF."DocEntry", FF."DocNum", '+
                	//'FF."DocTotal" AS "DocTotal_FAC", FF."DocTotalFC" AS "DocTotalFC_FAC", '+
                	//'FF."VatSum" AS "VatSum_FAC", FF."VatSumFC" AS "VatSumFC_FAC", '+
                	'F."LineTotal" AS "DocTotal_FAC", F."TotalFrgn" AS "DocTotalFC_FAC", '+
                    'F."VatSum" AS "VatSum_FAC", F."VatSumFrgn" AS "VatSumFC_FAC",'+
                	//'J."TransId" AS "Asiento",  '+
                	'FF."DocDate", FF."UserSign",'+
                	'FF."U_MSS_IC_NASIER", FF."U_MSS_IC_NRECOM", FF."U_MSS_IC_ESTADO", O."U_MSSIC_INCIGV", O."U_MSSIC_FACHIS",'+
                	'IFNULL(TO_VARCHAR(J."TransId"),\'\') AS "R_Asiento", IFNULL(J."U_MSS_IC_NRECOM",\'\') AS "R_Reconciliacion", '+
                	'F."ItemCode", F."BaseLine", F."BaseEntry"' +
                    'FROM '+database+'."@MSSIC_PINGCOS" O  '+
                	'INNER JOIN '+database+'.'+taboper+' D ON D."DocEntry" = O."U_MSSIC_NUMOP" '+
                	'INNER JOIN '+database+'.'+tabfact+' F ON F."BaseEntry" = O."U_MSSIC_NUMOP" AND F."BaseType" = \''+basetype+'\'' +
                	'INNER JOIN '+database+'.'+tabfactcab+' FF ON F."DocEntry" = FF."DocEntry"  ' +
                	'LEFT JOIN '+database+'."OJDT" J ON O."Code" = J."U_MSS_IC_CODIC" AND J."U_MSS_IC_NFACT" = FF."DocEntry" ' +
                	'LEFT JOIN '+database+'."OJDT" JJ ON O."U_MSSIC_NASIE" = JJ."TransId"  ' +
                	'WHERE O."Code" IN ('+code+') ' +
                	//'AND IFNULL(J."StornoToTr",\'-1\') = \'-1\' '+
                	'AND FF."CANCELED" = \'N\' ';
                	//AND FF."CreateDate" >= JJ."CreateDate"  ';
                	
                		if(tdoc === 'IEM'){ 
                  query+=	    ' AND IFNULL(FF."U_MSS_IC_ESTADO",\'S\') NOT IN (\'C\',\'P\') ;';
                	}
                	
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