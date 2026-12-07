/*
var database = "Z_TEST_ATSA_20250811"; //$.request.parameters.get('database');
var periodo = "10"; //$.request.parameters.get('periodo');
var moneda = "USD"; //$.request.parameters.get('moneda');
var tiporep = "I"; //$.request.parameters.get('tiporep');
var usuario = "0"; //$.request.parameters.get('usuario');
var socio = ""; //$.request.parameters.get('socio');
var toper = "C";
var tdoc = "CEM";
var periodos = "2,8,9,10";
*/       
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
    val.success = true;
    if(val.success){
        var database ="PRUEBASINTEGRALES_ATSA_20251125";
        var toper = "C";
        var tdoc = "CEM";
        var periodos = "2,8,9,10";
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
            folio_pref = functions.I_PREF_FOLIO;
            folio_num = functions.I_NUM_FOLIO;
        }
        if(tdoc === 'CEM') //compras entrada mercaderia
        {
            taboper = functions.TAB_CS_FACT;
            tabfact = functions.TAB_FACTURA_C_ENTRADA;
            basetype = functions.BASE_TYPE_C_ENTRADA;
            tabfactcab = functions.TAB_FACTURA_CAB_C_ENTRADA;
            folio_pref = functions.C_PREF_FOLIO;
            folio_num = functions.C_NUM_FOLIO;
        }
        if(tdoc === 'CSD') //compras sol devolucion
        {
            taboper = functions.TAB_CS_DEV;
            tabfact = functions.TAB_NOTACRE_C_DEVOL;
            basetype = functions.BASE_TYPE_C_DEVOL;
            tabfactcab = functions.TAB_FACTURA_CAB_C_DEVOL;
            folio_pref = functions.C_PREF_FOLIO;
            folio_num = functions.C_NUM_FOLIO;
        }
        if(tdoc === 'ISD') //ingresos sol devolucion
        {
            taboper = functions.TAB_IN_DEV;
            tabfact = functions.TAB_NOTACRE_I_DEVOL;
            basetype = functions.BASE_TYPE_I_DEVOL;
            tabfactcab = functions.TAB_FACTURA_CAB_I_DEVOL;
            folio_pref = functions.I_PREF_FOLIO;
            folio_num = functions.I_NUM_FOLIO;
        }
         
         query = 'SELECT D."DocEntry", O."Code", D."CANCELED", D."DocStatus", O."U_MSSIC_CCLPR", O."U_MSSIC_NUMOP", O."U_MSSIC_PROIC", O."U_MSSIC_REPROV", ' +
                    'O."U_MSSIC_TDOCU", D."DocTotal" AS "DocTotal_OPE", D."DocTotalFC" AS "DocTotalFC_OPE", '+
                    'O."U_MSSIC_SAIGVN" AS "VatSum_OPE", O."U_MSSIC_SAIGVE" AS "VatSumFC_OPE",  '+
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
                	' IFNULL(JJ2."FCCredit", 0) as "FCCreditF" , IFNULL(JJ2."Credit", 0) as "CreditF", JJ2."FCCurrency" AS "FCCurrencyF", JJ2."SYSCred" AS "SYSCredF", JJ2."Account" AS "AccountF", ' +
                	' IFNULL(JJ2."FCDebit", 0) as "FCDebitF" , IFNULL(JJ2."Debit", 0) as "DebitF", JJ2."SYSDeb" AS "SYSDebF", JJ2."ShortName" AS "ShortNameF",   ' +
                	' IFNULL(JJ3."FCCredit", 0) as "FCCreditE" , IFNULL(JJ3."Credit", 0) as "CreditE", IFNULL(JJ3."FCDebit", 0) as "FCDebitE" , IFNULL(JJ3."Debit", 0) as "DebitE", JJ3."FCCurrency" AS "FCCurrencyE", ' +
                	' JJ3."SYSDeb" AS "SYSDebE", IFNULL(JJ3."SYSCred", 0) AS "SYSCredE" , ' +
                	' (select "U_MSSIC_PCGDT"  FROM '+database+'."@MSSIC_CONFIG") as "U_MSSIC_PCGDT" , '+
                    ' (select "U_MSSIC_PCPDT"  FROM '+database+'."@MSSIC_CONFIG") as "U_MSSIC_PCPDT" , ' + 
                    ' (select "DocDate"  FROM '+database+'.OPDN WHERE "DocEntry" = F."BaseEntry" ) as "DocDateE" '+
                	'FROM '+database+'."@MSSIC_PINGCOS" O '+
                	'INNER JOIN '+database+'.'+taboper+' D ON D."DocEntry" = O."U_MSSIC_NUMOP" '+
                	'INNER JOIN '+database+'.'+tabfact+' F ON F."BaseEntry" = O."U_MSSIC_NUMOP" ' +
                	'INNER JOIN '+database+'.'+tabfactcab+' FF ON F."DocEntry" = FF."DocEntry"  ' +
                	'LEFT JOIN '+database+'."OJDT" J ON O."Code" = J."U_MSS_IC_CODIC" AND J."U_MSS_IC_NFACT" = FF."DocEntry" ' +
                	'LEFT JOIN '+database+'."OJDT" JJ ON O."U_MSSIC_NASIE" = JJ."TransId" ' +
                    'LEFT JOIN '+database+'."JDT1" JJ2 ON FF."TransId" = JJ2."TransId" and (JJ2."FCDebit" > 0 OR JJ2."Debit" > 0 ) ' +
                    'AND JJ2."Account" NOT IN (SELECT "PurchTax" FROM '+database+'."OSTA") '+
                	'LEFT JOIN '+database+'."JDT1" JJ3 ON JJ."TransId" = JJ3."TransId"  and (JJ3."FCCredit" > 0 OR JJ3."Credit" > 0 )  ' +
                	'WHERE O."U_MSSIC_PERIO" IN ('+periodos+') ' +
                	'AND F."BaseType" = \''+basetype+'\' ' + 
                	'AND O."U_MSSIC_PROIC" = \''+toper+'\' ' +
                	'AND O."U_MSSIC_TDOCU" = \''+tdoc+'\' '+
                	'AND FF."CANCELED" = \'N\' '+
                	'AND IFNULL(FF."U_MSS_IC_ESTADO",\'S\') != \'C\' '+
                	//'AND O."Code" = \'1434\' '+
                	//'AND IFNULL(J."StornoToTr",\'-1\') = \'-1\' '+
                	'AND O."U_MSSIC_VENCI" = \'N\'';
                	//AND FF."CreateDate" >= JJ."CreateDate" ;' ;
                	
                	  		if(tdoc === 'CEM'){
                query+=	    ' AND O."U_MSSIC_ESTAD" IN (\'S\') ';
                  query+=	    ' AND IFNULL(FF."U_MSS_IC_ESTADO",\'S\') NOT IN (\'C\',\'P\') ;';
                	}
                	else
                	{
                   query+=	     ' AND O."U_MSSIC_ESTAD" IN (\'P\',\'F\') ;';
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