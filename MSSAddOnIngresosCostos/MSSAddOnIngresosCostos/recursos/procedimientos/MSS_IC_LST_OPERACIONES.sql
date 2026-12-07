CREATE PROCEDURE MSS_IC_LST_OPERACIONES
(
IN PeriodoID INT,
Moneda CHAR(5),
TipoRep CHAR(1)
)
AS
BEGIN

DECLARE FechaInicio date;
DECLARE FechaFin date;
DECLARE Periodo varchar(10);
DECLARE ActivoPorRecibir varchar(20);

SELECT "AbsEntry","F_RefDate","T_RefDate" INTO Periodo, FechaInicio, FechaFin  FROM "OFPR" WHERE "AbsEntry" = :PeriodoID;

 
IF EXISTS (SELECT 1 FROM "OADT")
THEN
SELECT DISTINCT(IFNULL("ClrAcqAct",'')) INTO ActivoPorRecibir FROM "OADT" LIMIT 1;
ELSE
    ActivoPorRecibir := '';
END IF;

IF :TipoRep = 'C'
THEN
	--ENTRADAS PENDIENTES
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			(P."LineVat" - P."VatAppld") AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			(P."LineVatlF" - P."VatAppldFC") AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "PDN1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "OPDN" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'C'
	AND O."U_MSSIC_TDOCU" = 'CEM'
	AND C."DocStatus" = 'O'
	AND P."LineStatus" IN ('O')

	UNION ALL
	--ENTRADAS CERRADAS
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "PDN1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "OPDN" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPDN" O 
				INNER JOIN "PCH1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '20'	
				INNER JOIN "OPCH" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"	
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'C'
	AND O."U_MSSIC_TDOCU" = 'CEM'
	AND C."DocStatus" = 'C' 
	AND P."LineStatus" IN ('O','C')
	AND C."CANCELED" = 'N'
	
	UNION ALL
	--ENTRADAS CANCELADAS
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "PDN1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "OPDN" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPDN" O 
				INNER JOIN "PDN1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '20'
				INNER JOIN "OPDN" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda
	) AS FA ON P."DocEntry" = FA."DocEntry"	
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'C'
	AND O."U_MSSIC_TDOCU" = 'CEM'
	AND C."DocStatus" = 'C' 
	AND P."LineStatus" IN ('O','C')
	--AND C."CANCELED" = 'N'
	
	UNION ALL		
	--ENTRADAS ABIERTAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),
			(P."OpenInvQty" * P."Price"),
			O."VatSum",
			(P."LineVat" - P."VatAppld"),
			O."DocTotalFC",			
			(O."DocTotalFC" - O."VatSumFC"),
			(P."OpenInvQty" * P."Price"),
			O."VatSumFC",
			(P."LineVatlF" - P."VatAppldFC"),
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'CEM',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "PDN1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode", O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC", U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "OPDN" O 	
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"	
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CEM') 
				AND O."DocStatus" = 'O' 
				AND O."DocCur" = :Moneda				
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL	
	--ENTRADAS CERRADAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'CEM',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "PDN1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode", O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC",U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3" 
				FROM "OPDN" O 
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"	
				INNER JOIN "PCH1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '20'
				INNER JOIN "OPCH" FF ON F."DocEntry" = FF."DocEntry"		
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CEM') 
				AND O."DocStatus" = 'C' 
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
				AND FF."CANCELED" = 'N'		
				AND O."CANCELED" = 'N'	
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')	
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL	
	--ENTRADAS CANCELADAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'CEM',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "PDN1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode", O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC",U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3" 
				FROM "OPDN" O 
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				INNER JOIN "PDN1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '20'
				INNER JOIN "OPDN" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
														WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CEM') 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')	
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL 
	
	--SOLICITUD DEVOLUCION PENDIENTES
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			(P."LineVat" - P."VatAppld") AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			(P."LineVatlF" - P."VatAppldFC") AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "PRR1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "OPRR" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'C'
	AND O."U_MSSIC_TDOCU" = 'CSD'
	AND C."DocStatus" = 'O'
	AND P."LineStatus" IN ('O')
	
	UNION ALL 
	
	--SOLICITUD DEVOLUCION CERRADAS
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "PRR1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "OPRR" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPRR" O 
				INNER JOIN "RPC1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000032'	
				INNER JOIN "ORPC" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"	
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'C'
	AND O."U_MSSIC_TDOCU" = 'CSD'
	AND C."DocStatus" = 'C'
	AND P."LineStatus" IN ('O','C')
	AND C."CANCELED" = 'N'
	
	UNION ALL
	--SOLICITUD DEVOLUCION CANCELADAS
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "PRR1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "OPRR" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPRR" O 
				INNER JOIN "PRR1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '234000032'
				INNER JOIN "OPRR" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda
	) AS FA ON P."DocEntry" = FA."DocEntry"	
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'C'
	AND O."U_MSSIC_TDOCU" = 'CSD'
	AND C."DocStatus" = 'C'
	AND P."LineStatus" IN ('O','C')
	--AND C."CANCELED" = 'N'
	
	UNION ALL
	--SOLICITUD DEVOLUCION ABIERTOS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),
			(P."OpenInvQty" * P."Price"),
			O."VatSum",
			(P."LineVat" - P."VatAppld"),
			O."DocTotalFC",			
			(O."DocTotalFC" - O."VatSumFC"),
			(P."OpenInvQty" * P."Price"),
			O."VatSumFC",
			(P."LineVatlF" - P."VatAppldFC"),
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'CSD',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
		    SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "PRR1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode", O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC", U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "OPRR" O
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS"
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CSD') 
				AND O."DocStatus" = 'O' 
				AND O."DocCur" = :Moneda				
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O')
	AND	P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL
	--SOLICITUD DEVOLUCION CERRADO
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'CSD',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "PRR1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode", O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC", U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "OPRR" O 	
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				INNER JOIN "RPC1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000032'
				INNER JOIN "ORPC" FF ON F."DocEntry" = FF."DocEntry"	
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CSD') 
				AND O."DocStatus" = 'C' 
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
				AND FF."CANCELED" = 'N'
				AND O."CANCELED" = 'N'			
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL
	--SOLICITUD DEVOLUCION CANCELADAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'CSD',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "PRR1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode", O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC", U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "OPRR" O 
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				INNER JOIN "PRR1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '234000032'
				INNER JOIN "OPRR" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CSD') 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda						
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	ORDER BY 4;
	
END IF;

IF :TipoRep = 'I'
THEN
	--ENTREGAS PENDIENTES
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			(P."LineVat" - P."VatAppld") AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			(P."LineVatlF" - P."VatAppldFC") AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "DLN1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "ODLN" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'I'
	AND O."U_MSSIC_TDOCU" = 'IEM'
	AND C."DocStatus" = 'O'
	AND P."LineStatus" IN ('O')
	
	UNION ALL
	--ENTREGAS CERRADAS
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "DLN1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "ODLN" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ODLN" O 
				INNER JOIN "INV1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '15'	
				INNER JOIN "OINV" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'I'
	AND O."U_MSSIC_TDOCU" = 'IEM'
	AND C."DocStatus" = 'C'
	AND P."LineStatus" IN ('O','C')
	AND C."CANCELED" = 'N'
	
	UNION ALL
	--ENTREGAS CANCELADA
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "DLN1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "ODLN" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ODLN" O 
				INNER JOIN "DLN1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '15'
				INNER JOIN "ODLN" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'I'
	AND O."U_MSSIC_TDOCU" = 'IEM'
	AND C."DocStatus" = 'C'
	AND P."LineStatus" IN ('O','C')
	--AND C."CANCELED" = 'N'
	
	UNION ALL
	--ENTREGAS ABIERTAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode",O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),
			(P."OpenInvQty" * P."Price"),
			O."VatSum",
			(P."LineVat" - P."VatAppld"),
			O."DocTotalFC",			
			(O."DocTotalFC" - O."VatSumFC"),
			(P."OpenInvQty" * P."Price"),
			O."VatSumFC",
			(P."LineVatlF" - P."VatAppldFC"),
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'IEM',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "DLN1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode",O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC", U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "ODLN" O 
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"		
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'IEM') 
				AND O."DocStatus" = 'O' 
				AND O."DocCur" = :Moneda				
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL
	--ENTREGAS CERRADAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode",O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'IEM',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "DLN1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode",O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC",U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "ODLN" O 	
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				INNER JOIN "INV1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '15'
				INNER JOIN "OINV" FF ON F."DocEntry" = FF."DocEntry"	
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'IEM') 
				AND O."DocStatus" = 'C'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
				AND FF."CANCELED" = 'N'			
				AND O."CANCELED" = 'N'
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)

	UNION ALL
	--ENTREGAS CANCELADAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode",O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'IEM',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "DLN1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode",O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC",U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "ODLN" O 
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				INNER JOIN "DLN1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '15'
				INNER JOIN "ODLN" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'IEM') 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL
	--SOL DEVOLUCION PENDIENTES
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",			
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			(P."LineVat" - P."VatAppld") AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			(P."OpenInvQty" * P."Price") AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			(P."LineVatlF" - P."VatAppldFC") AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "RRR1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "ORRR" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'I'
	AND O."U_MSSIC_TDOCU" = 'ISD'
	AND C."DocStatus" = 'O'
	AND P."LineStatus" IN ('O')
	
	UNION ALL
	--SOL DEVOLUCION CERRADAS
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",			
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "RRR1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "ORRR" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ORRR" O 
				INNER JOIN "RIN1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000031'	
				INNER JOIN "ORIN" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'I'
	AND O."U_MSSIC_TDOCU" = 'ISD'
	AND C."DocStatus" = 'C'
	AND P."LineStatus" IN ('O','C')
	AND C."CANCELED" = 'N'
	
	UNION ALL
	--SOL DEVOLUCION CANCELADAS
	SELECT 	O."Code",
			O."U_MSSIC_PERIO",
			'A' AS "U_MSSIC_ESREG",			
			O."U_MSSIC_NUMOP",
			O."U_MSSIC_NUMDO",			
			O."U_MSSIC_CCLPR",
			C."CardName",
			I."ItemName",
			O."U_MSSIC_FEDOC",
			O."U_MSSIC_FECONT",
			O."U_MSSIC_FEDEV",
			O."U_MSSIC_MONED",
			C."DocTotal" AS "U_MSSIC_MONTON",
			(C."DocTotal" - C."VatSum") AS "U_MSSIC_BASEIN",
			P."LineTotal" AS "U_MSSIC_SALDON", 
			C."VatSum" AS "U_MSSIC_MOIGVN", 
			P."LineVat" AS "U_MSSIC_SAIGVN", 
			C."DocTotalFC" AS "U_MSSIC_MONTOE",
			(C."DocTotalFC" - C."VatSumFC") AS "U_MSSIC_BASEIE",
			P."TotalFrgn" AS "U_MSSIC_SALDOE", 
			C."VatSumFC" AS "U_MSSIC_MOIGVE",
			P."LineVatlF" AS "U_MSSIC_SAIGVE",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project",
			O."U_MSSIC_PROCE",		
			O."U_MSSIC_ESTAD", 
			O."U_MSSIC_NASIE",
			O."U_MSSIC_NASIER",
			O."U_MSSIC_COMEN",
			O."U_MSSIC_TDOCU",
			U."U_NAME" AS "U_MSSIC_USUDO",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			C."Comments",
			SUBSTRING(C."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(C."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(C."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "@MSSIC_PINGCOS" O
	INNER JOIN "RRR1" P ON P."DocEntry" = O."U_MSSIC_NUMOP"
	LEFT JOIN "ORRR" C ON C."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN "OUSR" U ON C."UserSign" = U."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ORRR" O 
				INNER JOIN "RRR1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '234000031'
				INNER JOIN "ORRR" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."U_MSSIC_PERIO" =:PeriodoID
	AND O."U_MSSIC_MONED" = :Moneda
	AND O."U_MSSIC_ESTAD" = 'S'
	AND O."U_MSSIC_PROIC" = 'I'
	AND O."U_MSSIC_TDOCU" = 'ISD'
	AND C."DocStatus" = 'C'
	AND P."LineStatus" IN ('O','C')
	--AND C."CANCELED" = 'N'
	
	UNION ALL
	--SOL DEVOLUCION ABIERTAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode",O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),
			(P."OpenInvQty" * P."Price"),
			O."VatSum",
			(P."LineVat" - P."VatAppld"),
			O."DocTotalFC",			
			(O."DocTotalFC" - O."VatSumFC"),
			(P."OpenInvQty" * P."Price"),
			O."VatSumFC",
			(P."LineVatlF" - P."VatAppldFC"),
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'ISD',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "RRR1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode",O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC",U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "ORRR" O 	
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"	
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'ISD') 
				AND O."DocStatus" = 'O' 
				AND O."DocCur" = :Moneda				
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL
	--SOL DEVOLUCION CERRADAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode",O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'ISD',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "RRR1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode",O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC",U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "ORRR" O 		
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				INNER JOIN "RIN1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000031'
				INNER JOIN "ORIN" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'ISD') 
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 
				AND O."DocCur" = :Moneda	
				AND FF."CANCELED" = 'N'			
				AND O."CANCELED" = 'N'
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	UNION ALL
	--SOL DEVOLUCION CANCELADAS
	SELECT 	'',:Periodo, 'N',O."DocEntry",O."DocNum", O."CardCode",O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
			O."DocTotal",(O."DocTotal" - O."VatSum"),P."LineTotal", O."VatSum", P."LineVat",
			O."DocTotalFC",(O."DocTotalFC" - O."VatSumFC"),P."TotalFrgn", O."VatSumFC", P."LineVatlF",
			P."AcctCode", 
			P."OcrCode", 
			P."OcrCode2", 
			P."OcrCode3", 
			P."OcrCode4", 
			P."OcrCode5", 
			P."Project", 
			'N',
			'S',
			'',
			'',
			'',
			'ISD',
			O."U_NAME",
			I."InvntItem",
			I."ItemCode",
			CASE P."U_MSS_TIP"
			WHEN '1' THEN 'GASTO'
			WHEN '2' THEN 'COSTO'
			WHEN '3' THEN 'BALANCE'
			ELSE '' END AS "U_MSS_TIP",
			O."Comments",
			SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
			SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
			SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
			P."LineNum"
	FROM "RRR1" P
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	INNER JOIN (
				SELECT DISTINCT O."DocEntry", O."DocNum", O."CardCode",O."CardName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur",
				O."DocTotal",O."VatSum",O."DocTotalFC",O."VatSumFC",U."U_NAME", O."Comments", O."U_SYP_REFERENCE1",
				O."U_SYP_REFERENCE2",
				O."U_SYP_REFERENCE3"
				FROM "ORRR" O 
				INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
				INNER JOIN "RRR1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '234000031'
				INNER JOIN "ORRR" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
										WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_VENCI" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'ISD') 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda
	) AS O ON P."DocEntry" = O."DocEntry"
	WHERE P."LineStatus" IN ('O','C')
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	
	ORDER BY 4;
	
END IF;

END;