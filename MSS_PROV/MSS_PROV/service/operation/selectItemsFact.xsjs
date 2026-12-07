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
    // val = functions.validateInput(functions.METHOD_GET, true);
    val.success = true;
    if(val.success){
        // var database = "Z_TEST_ATSA_20250811"; //$.request.parameters.get('database');
        // var docEntry = 442; // $.request.parameters.get('docEntry');
        // var transId = 3208; // $.request.parameters.get('transId');
        
        var database = $.request.parameters.get('database');
        var docEntry = $.request.parameters.get('docEntry');
        var transId = $.request.parameters.get('transId');
        
        var query;
        
        query = 'SELECT  ' +
                    // Identificadores
                    ' PDN."DocEntry"      AS "DocEntryEntrada", ' +
                    ' P."LineNum"         AS "LineEntrada", ' +
                    ' PCH."DocEntry"      AS "DocEntryFactura", ' +
                    ' JE."ProfitCode"     AS "CostingCode", ' +
                    ' JE."OcrCode2"       AS "CostingCode2", ' +
                    ' JE."OcrCode3"       AS "CostingCode3", ' +
                    ' JE."OcrCode4"       AS "CostingCode4", ' +
                    ' JE."OcrCode5"       AS "CostingCode5", ' +
                    ' JE."Project"        AS "ProjectCode", ' +
                    ' F."LineNum"         AS "LineFactura", ' +
                    // Artículo y cantidades
                    ' P."ItemCode"		  AS "ItemCode", ' +
                    ' P."Dscription"      AS "Description", ' +
                    ' P."Quantity"        AS "QtyEntrada", ' +
                    ' F."Quantity"        AS "QtyFacturada", ' +
                    // Montos totales (por línea completa)
                	' CASE WHEN PDN."DocCur" NOT IN (\'USD\', \'US$\') THEN NULL ELSE  PDN."DocCur" END AS "FCCurrency", ' +
                	' JE."Account"  AS "Account", ' +
                    ' P."LineTotal"       AS "TotalEntradaMN", ' +
                    ' P."TotalFrgn"       AS "TotalEntradaME", ' +
                    //PCH."DocCur" 		AS "MonedaFactura",
                    ' F."LineTotal"       AS "TotalFacturaMN", ' +
                    ' F."TotalFrgn"       AS "TotalFacturaME", ' +
                    // Costo unitario
                    ' CASE WHEN P."Quantity" <> 0 THEN P."LineTotal" / P."Quantity" ELSE 0 END AS "PriceUnitEntradaMN", ' +
                    ' CASE WHEN P."Quantity" <> 0 THEN P."TotalFrgn" / P."Quantity" ELSE 0 END AS "PriceUnitEntradaME", ' +
                    ' CASE WHEN F."Quantity" <> 0 THEN F."LineTotal" / F."Quantity" ELSE 0 END AS "PriceUnitFacturaMN", ' +
                    ' CASE WHEN F."Quantity" <> 0 THEN F."TotalFrgn" / F."Quantity" ELSE 0 END AS "PriceUnitFacturaME", ' +
                    // Comparación ajustada según cantidad facturada
                    ' (F."Quantity" * ((F."LineTotal" / NULLIF(F."Quantity", 0)) - (P."LineTotal" / NULLIF(P."Quantity", 0)))) AS "DifferenceMN", ' +
                    ' (F."Quantity" * ((F."TotalFrgn" / NULLIF(F."Quantity", 0)) - (P."TotalFrgn" / NULLIF(P."Quantity", 0)))) AS "DifferenceME", ' +
                    // Fechas y tipo de cambio
                    ' PDN."DocDate"       AS "DateEntrada", ' +
                    ' PDN."DocRate"       AS "ExchangeRateEntrada", ' +
                    ' PCH."DocDate"       AS "DateFactura", ' +
                    ' PCH."DocRate"       AS "ExchangeRateFactura", ' +
                    ' ROUND((P."LineTotal" / NULLIF((SELECT SUM(Z."LineTotal") FROM '+database+'.PDN1 Z WHERE Z."DocEntry" = PDN."DocEntry"), 0)), 2) AS "PercentageMN", ' +
                    ' ROUND((P."TotalFrgn" / NULLIF((SELECT SUM(X."TotalFrgn") FROM '+database+'.PDN1 X WHERE X."DocEntry" = PDN."DocEntry"), 0)), 2) AS "PercentageME" ' +
                    ' FROM '+database+'.OPDN PDN ' +
                    ' INNER JOIN '+database+'.PDN1 P ON P."DocEntry" = PDN."DocEntry" ' +
                    ' INNER JOIN '+database+'.PCH1 F ON F."BaseEntry" = P."DocEntry" AND F."BaseLine" = P."LineNum" ' +
                    ' INNER JOIN '+database+'.OPCH PCH ON PCH."DocEntry" = F."DocEntry" ' +
                    ' JOIN '+database+'.OITM I ON I."ItemCode" = P."ItemCode" ' +
                    ' JOIN '+database+'.JDT1 JE ON JE."TransId" = \''+transId+'\' AND JE."Account" = I."U_MSS_GASTO"   AND IFNULL(JE."U_MSS_IC_LINUM",\'0\') = CAST(P."LineNum" AS VARCHAR(20)) ' +
                    
                    ' WHERE PDN."DocEntry" = \''+docEntry+'\' ';
                	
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