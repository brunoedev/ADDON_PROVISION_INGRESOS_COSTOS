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
        var toper = $.request.parameters.get('toper');
        var tdoc = $.request.parameters.get('tdoc');
        var periodos = $.request.parameters.get('periodos');
        /* var database = 'PRUEBAS_ATSA_20260305'; // $.request.parameters.get('database');
        var toper = 'C';// $.request.parameters.get('toper');
        var tdoc = 'CEM'; //$.request.parameters.get('tdoc');
        var periodos = "'12', '14', '16'";*/
        var taboper;
        var tabfact;
        var tabfactcab;
        var basetype;
        var query;
        var query2;
        var folio_pref;
        var folio_num;
        
        /*
         var database = 'PRUEBAS_ATSA_20260305'; // $.request.parameters.get('database');
        var toper = 'C';// $.request.parameters.get('toper');
        var tdoc = 'CEM'; //$.request.parameters.get('tdoc');
        var periodos = "'12', '14', '16'";
        
        */
        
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
         
           query =
        'SELECT O."Code", D."CANCELED", D."DocStatus", O."U_MSSIC_CCLPR", '+
        'O."U_MSSIC_NUMOP", O."U_MSSIC_PROIC", O."U_MSSIC_REPROV", O."U_MSSIC_TDOCU", '+
        'D."DocTotal" AS "DocTotal_OPE", D."DocTotalFC" AS "DocTotalFC_OPE", '+
        'O."U_MSSIC_SAIGVN" AS "VatSum_OPE", O."U_MSSIC_SAIGVE" AS "VatSumFC_OPE", '+
        'O."U_MSSIC_NASIE", O."U_MSSIC_NASIER", O."U_MSSIC_MONED", O."U_MSSIC_ESTAD", '+
        'IFNULL(O."U_MSSIC_TPCAM",0) AS "U_MSSIC_TPCAM", '+
        'FF."DocEntry", FF."DocNum", '+
        'F."LineTotal" AS "DocTotal_FAC", F."TotalFrgn" AS "DocTotalFC_FAC", '+
        'F."VatSum" AS "VatSum_FAC", F."VatSumFrgn" AS "VatSumFC_FAC", '+
        'FF."DocDate", FF."UserSign", '+
        'FF."U_MSS_IC_NASIER", FF."U_MSS_IC_NRECOM", FF."U_MSS_IC_ESTADO", '+
        'O."U_MSSIC_INCIGV", O."U_MSSIC_FACHIS", '+
        'IFNULL(TO_VARCHAR(J."TransId"),\'\') AS "R_Asiento", '+
        'IFNULL(J."U_MSS_IC_NRECOM",\'\') AS "R_Reconciliacion", '+
 
        /*'IFNULL(JJ2."FCCredit",0) AS "FCCreditF", '+
        'IFNULL(JJ2."Credit",0) AS "CreditF", '+
        'IFNULL(JJ2."FCDebit",0) AS "FCDebitF", '+
        'IFNULL(JJ2."Debit",0) AS "DebitF", '+*/
        '{TOTALES} '+
        
        /*'0 AS "FCCreditF", '+
        '0 AS "CreditF", '+
        'IFNULL(F."TotalFrgn", 0) AS "FCDebitF", '+
        'IFNULL(F."LineTotal", 0) AS "DebitF", '+*/
        
        'JJ2."FCCurrency" AS "FCCurrencyF", '+
        'JJ2."Account" AS "AccountF", '+
 
        'IFNULL(JJ3."FCCredit",0) AS "FCCreditE", '+
        'IFNULL(JJ3."Credit",0) AS "CreditE", '+
        'IFNULL(JJ3."FCDebit",0) AS "FCDebitE", '+
        'IFNULL(JJ3."Debit",0) AS "DebitE" '+

        'FROM '+database+'."@MSSIC_PINGCOS" O '+
        'INNER JOIN '+database+'.'+taboper+' D ON D."DocEntry" = O."U_MSSIC_NUMOP" '+
        'INNER JOIN '+database+'.'+tabfact+' F ON F."BaseEntry" = O."U_MSSIC_NUMOP" '+
        'INNER JOIN '+database+'.'+tabfactcab+' FF ON F."DocEntry" = FF."DocEntry" '+
        
        '{INNER_OITM} '+

        'LEFT JOIN '+database+'."OJDT" J ON O."Code" = J."U_MSS_IC_CODIC" '+
        'AND J."U_MSS_IC_NFACT" = FF."DocEntry" '+
 
        'LEFT JOIN ( '+
            'SELECT "TransId", "Account", '+
            'SUM("FCDebit") AS "FCDebit", '+
            'SUM("Debit") AS "Debit", '+
            'SUM("FCCredit") AS "FCCredit", '+
            'SUM("Credit") AS "Credit", '+
            'MAX("FCCurrency") AS "FCCurrency" '+
            'FROM '+database+'."JDT1" '+
            'WHERE ("FCDebit" > 0 OR "Debit" > 0) '+
            'AND "Account" NOT IN (SELECT "PurchTax" FROM '+database+'."OSTA") '+
            'GROUP BY "TransId","Account" '+
        ') JJ2 ON FF."TransId" = JJ2."TransId" '+
        'AND JJ2."Account" = F."AcctCode" '+
 
        'LEFT JOIN ( '+
            'SELECT "TransId", '+
            'SUM("FCDebit") AS "FCDebit", '+
            'SUM("Debit") AS "Debit", '+
            'SUM("FCCredit") AS "FCCredit", '+
            'SUM("Credit") AS "Credit" '+
            'FROM '+database+'."JDT1" '+
            'WHERE ("FCCredit" > 0 OR "Credit" > 0) '+
            'GROUP BY "TransId" '+
        ') JJ3 ON O."U_MSSIC_NASIE" = JJ3."TransId" '+
        '{JOIN_JJ4} '+
        'WHERE O."U_MSSIC_PERIO" IN ('+periodos+') '+
        'AND F."BaseType" = \''+basetype+'\' '+
        'AND O."U_MSSIC_PROIC" = \''+toper+'\' '+
        'AND O."U_MSSIC_TDOCU" = \''+tdoc+'\' '+
        'AND FF."CANCELED" = \'N\' '+ 
        'AND IFNULL(FF."U_MSS_IC_ESTADO",\'S\') != \'C\' '+
        'AND O."U_MSSIC_VENCI" = \'N\' ';

        if(tdoc === 'CEM'){
            query += ' AND I."InvntItem" <> \'Y\' ';
            query += ' AND O."U_MSSIC_ESTAD" IN (\'S\') ';
            query += ' AND IFNULL(FF."U_MSS_IC_ESTADO",\'S\') NOT IN (\'C\',\'P\') ';
        }else{
            query += ' AND O."U_MSSIC_ESTAD" IN (\'P\',\'F\') ';
        }
        
        if(tdoc === 'CEM'){
            var queryTotalCEM = '0 AS "FCCreditF", '+
                                '0 AS "CreditF", '+
                                'IFNULL(JJ4."FCDebit", 0) AS "FCDebitF", '+
                                'IFNULL(JJ4."Debit", 0) AS "DebitF", ';
                                
            var queryJJ4 = 'LEFT JOIN '+
                            '  (SELECT P."DocEntry", '+
                            '  		   SUM("TotalFrgn") AS "FCDebit", '+
                            '          SUM("LineTotal") AS "Debit" '+
                            '   FROM '+database+'."PCH1" P '+
                            '   LEFT JOIN '+database+'."OITM" I ON I."ItemCode" = P."ItemCode" '+
                            '   WHERE I."InvntItem" <> \'Y\' '+
                            '   GROUP BY P."DocEntry") JJ4 ON FF."DocEntry" = JJ4."DocEntry" ';
                                
            query = query.replace('{TOTALES}', queryTotalCEM) ;
            query = query.replace('{JOIN_JJ4}', queryJJ4) ;
            query = query.replace('{INNER_OITM}', 'LEFT JOIN '+database+'."OITM" I ON I."ItemCode" = F."ItemCode" ') ;
        }else{
            var queryTotalOther = 'IFNULL(JJ2."FCCredit",0) AS "FCCreditF", '+
                                'IFNULL(JJ2."Credit",0) AS "CreditF", '+
                                'IFNULL(JJ2."FCDebit",0) AS "FCDebitF", '+
                                'IFNULL(JJ2."Debit",0) AS "DebitF", ';
            
            query = query.replace('{TOTALES}', queryTotalOther) ;  
            query = query.replace('{JOIN_JJ4}', '') ;                  
            query = query.replace('{INNER_OITM}', '') ;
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