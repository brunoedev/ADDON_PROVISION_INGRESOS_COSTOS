CREATE PROCEDURE MSS_IC_REP_DET_PROV_ING_COS
(
IN TipoRep CHAR(1),
PeriodoID INT,
Moneda CHAR(5),
Estado CHAR(1)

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

--ARTICULO ENTRADA MERCADERIA COMPRA	
	SELECT 		IFNULL(T3."Code",'0') AS "Code", 
				T1."DocNum" AS "U_MSSIC_DOCNUM",
				T1."DocEntry" AS "U_MSSIC_NUMOP",
				T1."CardCode" AS "U_MSSIC_CCLPR",
				T1."CardName" AS "U_MSSIC_DCLPR", 
				T1."TaxDate" AS "U_MSSIC_FEDOC",
				T2."Currency" AS "U_MSSIC_MONED",
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_MONTON", 
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_SALDON",
				T2."LineVat" AS "U_MSSIC_MOIGVN", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_MONTOE", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_SALDOE",
				T2."LineVatlF" AS "U_MSSIC_MOIGVE",  
				T3."U_MSSIC_ESTAD",		
				T3."U_MSSIC_NASIE",
				T3."U_MSSIC_NASIER",		
				T3."U_MSSIC_COMEN",	
				'CEM' AS "U_MSSIC_TDOCU",
				'' "U_MSSIC_COMEN2",						
				T5."U_NAME" AS "U_MSSIC_USUARIO", 
				T2."Dscription" AS "U_MSSIC_DSCRIP",
				T2."AcctCode" AS "U_MSSIC_CTAMAY", 
				T1."DocDate" AS "U_MSSIC_FECONT", 
				T1."DocDueDate" AS "U_MSSIC_FEDEV",
				T2."OcrCode" AS "U_MSSIC_OCRCD",
				T2."OcrCode2" AS "U_MSSIC_OCRCD2",
				T2."OcrCode3" AS "U_MSSIC_OCRCD3",
				T2."OcrCode4" AS "U_MSSIC_OCRCD4",
				T2."OcrCode5" AS "U_MSSIC_OCRCD5",
				T2."Project" AS "U_MSSIC_PROJC", 
				T1."CardName" AS "U_MSSIC_REF1",
				'' AS "U_MSSIC_CODFA",
				'' AS "U_MSSIC_FOLFA",
				'' AS "U_MSSIC_FECFA",
				'' AS "U_MSSIC_USUFA",
				I."ItemCode",
				I."ItemName",
				T2."LineNum",
				CASE T2."U_MSS_TIP"
				WHEN '1' THEN 'GASTO'
				WHEN '2' THEN 'COSTO'
				WHEN '3' THEN 'BALANCE'
				ELSE '' END AS "U_MSS_TIP",
				T3."U_MSSIC_VENCI",
				T3."U_MSSIC_PROIC"
	FROM  "PDN1" T2 
	INNER JOIN "OPDN" T1 ON T1."DocEntry" = T2."DocEntry"
    INNER JOIN "@MSSIC_PINGCOS" T3 ON T1."DocEntry" = T3."U_MSSIC_NUMOP"
    INNER JOIN "OUSR" T5 ON T1."UserSign" = T5."USERID"
    INNER JOIN "OITM" I ON I."ItemCode" = T2."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON T2."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE T2."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	T1."DocDate" >= FechaInicio AND T1."DocDate" <= FechaFin AND
	(T1."DocStatus" = 'O' OR T3."U_MSSIC_PERIO" = :PeriodoID)
	AND T1."DocCur" = :Moneda
	--AND (:Estado = 'T' OR :Estado = 'S' OR "U_MSSIC_ESTAD" = :Estado)
	AND :TipoRep = 'C'
	
	UNION ALL
	--ARTICULO ENTREGA MERCADERIA VENTA
	SELECT 		IFNULL(T3."Code",'0') AS "Code", 
				T1."DocNum" AS "U_MSSIC_DOCNUM",
				T1."DocEntry" AS "U_MSSIC_NUMOP",
				T1."CardCode" AS "U_MSSIC_CCLPR",
				T1."CardName" AS "U_MSSIC_DCLPR", 
				T1."TaxDate" AS "U_MSSIC_FEDOC",
				T2."Currency" AS "U_MSSIC_MONED",
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_MONTON", 
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_SALDON",
				T2."VatSum" AS "U_MSSIC_MOIGVN",  
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_MONTOE", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_SALDOE",
				T2."LineVatlF" AS "U_MSSIC_MOIGVE", 
				T3."U_MSSIC_ESTAD",		
				T3."U_MSSIC_NASIE",
				T3."U_MSSIC_NASIER",
				T3."U_MSSIC_COMEN",		
				'IEM' AS "U_MSSIC_TDOCU",
				'' "U_MSSIC_COMEN2",						
				T5."U_NAME" AS "U_MSSIC_USUARIO", 
				T2."Dscription" AS "U_MSSIC_DSCRIP",
				T2."AcctCode" AS "U_MSSIC_CTAMAY", 
				T1."DocDate" AS "U_MSSIC_FECONT", 
				T1."DocDueDate" AS "U_MSSIC_FEDEV",
				T2."OcrCode" AS "U_MSSIC_OCRCD",
				T2."OcrCode2" AS "U_MSSIC_OCRCD2",
				T2."OcrCode3" AS "U_MSSIC_OCRCD3",
				T2."OcrCode4" AS "U_MSSIC_OCRCD4",
				T2."OcrCode5" AS "U_MSSIC_OCRCD5",
				T2."Project" AS "U_MSSIC_PROJC", 
				T1."CardName",
				'' ,'','','',
				I."ItemCode",
				I."ItemName",
				T2."LineNum",
				CASE T2."U_MSS_TIP"
				WHEN '1' THEN 'GASTO'
				WHEN '2' THEN 'COSTO'
				WHEN '3' THEN 'BALANCE'
				ELSE '' END AS "U_MSS_TIP",
				T3."U_MSSIC_VENCI",
				T3."U_MSSIC_PROIC"
	FROM  "RDR1" T2 
	INNER JOIN "ORDR" T1 ON T1."DocEntry" = T2."DocEntry"
    LEFT JOIN "@MSSIC_PINGCOS" T3 ON T1."DocEntry" = T3."U_MSSIC_NUMOP"
    INNER JOIN "OUSR" T5 ON T1."UserSign" = T5."USERID"
    INNER JOIN "OITM" I ON I."ItemCode" = T2."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON T2."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE T2."AcctCode" NOT IN (:ActivoPorRecibir)
	AND T1."DocDate" >= FechaInicio AND T1."DocDate" <= FechaFin AND
	(T1."DocStatus" = 'O' OR T3."U_MSSIC_PERIO" = :PeriodoID)
	AND T1."DocCur" = :Moneda
	--AND (:Estado = 'T'   OR T3."U_MSSIC_ESTAD" = 'S')
	AND :TipoRep = 'I'
	
/*
	--ARTICULO ENTRADA MERCADERIA COMPRA	
	SELECT 		IFNULL(T3."Code",'0') AS "Code", 
				T1."DocNum" AS "U_MSSIC_DOCNUM",
				T1."DocEntry" AS "U_MSSIC_NUMOP",
				T1."CardCode" AS "U_MSSIC_CCLPR",
				T1."CardName" AS "U_MSSIC_DCLPR", 
				T1."TaxDate" AS "U_MSSIC_FEDOC",
				T2."Currency" AS "U_MSSIC_MONED",
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_MONTON", 
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_SALDON",
				T2."LineVat" AS "U_MSSIC_MOIGVN", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_MONTOE", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_SALDOE",
				T2."LineVatlF" AS "U_MSSIC_MOIGVE",  
				T3."U_MSSIC_ESTAD",		
				T3."U_MSSIC_NASIE",
				T3."U_MSSIC_NASIER",		
				T3."U_MSSIC_COMEN",	
				'CEM' AS "U_MSSIC_TDOCU",
				'' "U_MSSIC_COMEN2",						
				T5."U_NAME" AS "U_MSSIC_USUARIO", 
				T2."Dscription" AS "U_MSSIC_DSCRIP",
				T2."AcctCode" AS "U_MSSIC_CTAMAY", 
				T1."DocDate" AS "U_MSSIC_FECONT", 
				T1."DocDueDate" AS "U_MSSIC_FEDEV",
				T2."OcrCode" AS "U_MSSIC_OCRCD",
				T2."OcrCode2" AS "U_MSSIC_OCRCD2",
				T2."OcrCode3" AS "U_MSSIC_OCRCD3",
				T2."OcrCode4" AS "U_MSSIC_OCRCD4",
				T2."OcrCode5" AS "U_MSSIC_OCRCD5",
				T2."Project" AS "U_MSSIC_PROJC", 
				T1."CardName" AS "U_MSSIC_REF1",
				'' AS "U_MSSIC_CODFA",
				'' AS "U_MSSIC_FOLFA",
				'' AS "U_MSSIC_FECFA",
				'' AS "U_MSSIC_USUFA",
				I."ItemCode",
				I."ItemName",
				T2."LineNum",
				CASE T2."U_MSS_TIP"
				WHEN '1' THEN 'GASTO'
				WHEN '2' THEN 'COSTO'
				WHEN '3' THEN 'BALANCE'
				ELSE '' END AS "U_MSS_TIP",
				T3."U_MSSIC_VENCI",
				T3."U_MSSIC_PROIC"
	FROM  "PDN1" T2 
	INNER JOIN "OPDN" T1 ON T1."DocEntry" = T2."DocEntry"
    LEFT JOIN "@MSSIC_PINGCOS" T3 ON T1."DocEntry" = T3."U_MSSIC_NUMOP"
    INNER JOIN "OUSR" T5 ON T1."UserSign" = T5."USERID"
    INNER JOIN "OITM" I ON I."ItemCode" = T2."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON T2."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE T2."AcctCode" NOT IN (:ActivoPorRecibir)
	AND	T1."DocDate" >= FechaInicio AND T1."DocDate" <= FechaFin AND
	(T1."DocStatus" = 'O' OR T3."U_MSSIC_PERIO" = :PeriodoID)
	AND T1."DocCur" = :Moneda
	--AND (:Estado = 'T' OR :Estado = 'S' OR "U_MSSIC_ESTAD" = :Estado)
	AND :TipoRep = 'C'
	
	UNION ALL	

	--ARTICULO DEV MERCADERIA COMPRA	
	SELECT 		IFNULL(T3."Code",'0') AS "Code", 
				T1."DocNum" AS "U_MSSIC_DOCNUM",
				T1."DocEntry" AS "U_MSSIC_NUMOP",
				T1."CardCode" AS "U_MSSIC_CCLPR",
				T1."CardName" AS "U_MSSIC_DCLPR", 
				T1."TaxDate" AS "U_MSSIC_FEDOC",
				T2."Currency" AS "U_MSSIC_MONED",
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_MONTON", 
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_SALDON",
				T2."LineVat" AS "U_MSSIC_MOIGVN", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_MONTOE", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_SALDOE",
				T2."LineVatlF" AS "U_MSSIC_MOIGVE", 
				T3."U_MSSIC_ESTAD",		
				T3."U_MSSIC_NASIE",
				T3."U_MSSIC_NASIER",	
				T3."U_MSSIC_COMEN",	
				'CSD' AS "U_MSSIC_TDOCU",
				'' "U_MSSIC_COMEN2",						
				T5."U_NAME" AS "U_MSSIC_USUARIO", 
				T2."Dscription" AS "U_MSSIC_DSCRIP",
				T2."AcctCode" AS "U_MSSIC_CTAMAY", 
				T1."DocDate" AS "U_MSSIC_FECONT", 
				T1."DocDueDate" AS "U_MSSIC_FEDEV",
				T2."OcrCode" AS "U_MSSIC_OCRCD",
				T2."OcrCode2" AS "U_MSSIC_OCRCD2",
				T2."OcrCode3" AS "U_MSSIC_OCRCD3",
				T2."OcrCode4" AS "U_MSSIC_OCRCD4",
				T2."OcrCode5" AS "U_MSSIC_OCRCD5",
				T2."Project" AS "U_MSSIC_PROJC", 
				T1."CardName",
				'' ,'','','',
				I."ItemCode",
				I."ItemName",
				T2."LineNum",
				CASE T2."U_MSS_TIP"
				WHEN '1' THEN 'GASTO'
				WHEN '2' THEN 'COSTO'
				WHEN '3' THEN 'BALANCE'
				ELSE '' END AS "U_MSS_TIP",
				T3."U_MSSIC_VENCI",
				T3."U_MSSIC_PROIC"
	FROM  "PRR1" T2 
	INNER JOIN "OPRR" T1 ON T1."DocEntry" = T2."DocEntry"
    LEFT JOIN "@MSSIC_PINGCOS" T3 ON T1."DocEntry" = T3."U_MSSIC_NUMOP"
    INNER JOIN "OUSR" T5 ON T1."UserSign" = T5."USERID"
    INNER JOIN "OITM" I ON I."ItemCode" = T2."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON T2."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE T2."AcctCode" NOT IN (:ActivoPorRecibir)
	AND T1."DocDate" >= FechaInicio AND T1."DocDate" <= FechaFin AND
	(T1."DocStatus" = 'O' OR T3."U_MSSIC_PERIO" = :PeriodoID)
	AND T1."DocCur" = :Moneda
	--AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND :TipoRep = 'C'				
	
	
		
	UNION ALL
	--ARTICULO DEV MERCADERIA VENTA
	SELECT 		IFNULL(T3."Code",'0') AS "Code", 
				T1."DocNum" AS "U_MSSIC_DOCNUM",
				T1."DocEntry" AS "U_MSSIC_NUMOP",
				T1."CardCode" AS "U_MSSIC_CCLPR",
				T1."CardName" AS "U_MSSIC_DCLPR", 
				T1."TaxDate" AS "U_MSSIC_FEDOC",
				T2."Currency" AS "U_MSSIC_MONED",
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_MONTON", 
				(T2."LineTotal" + T2."LineVat") AS "U_MSSIC_SALDON",
				T2."VatSum" AS "U_MSSIC_MOIGVN",  
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_MONTOE", 
				(T2."TotalFrgn" + T2."LineVatlF") AS "U_MSSIC_SALDOE",
				T2."LineVatlF" AS "U_MSSIC_MOIGVE",
				T3."U_MSSIC_ESTAD",		
				T3."U_MSSIC_NASIE",
				T3."U_MSSIC_NASIER",		
				T3."U_MSSIC_COMEN",		
				'ISD'	AS "U_MSSIC_TDOCU",
				'' "U_MSSIC_COMEN2",						
				T5."U_NAME" AS "U_MSSIC_USUARIO", 
				T2."Dscription" AS "U_MSSIC_DSCRIP",
				T2."AcctCode" AS "U_MSSIC_CTAMAY", 
				T1."DocDate" AS "U_MSSIC_FECONT", 
				T1."DocDueDate" AS "U_MSSIC_FEDEV",
				T2."OcrCode" AS "U_MSSIC_OCRCD",
				T2."OcrCode2" AS "U_MSSIC_OCRCD2",
				T2."OcrCode3" AS "U_MSSIC_OCRCD3",
				T2."OcrCode4" AS "U_MSSIC_OCRCD4",
				T2."OcrCode5" AS "U_MSSIC_OCRCD5",
				T2."Project" AS "U_MSSIC_PROJC", 
				T1."CardName",
				'' ,'','','',
				I."ItemCode",
				I."ItemName",
				T2."LineNum",
				CASE T2."U_MSS_TIP"
				WHEN '1' THEN 'GASTO'
				WHEN '2' THEN 'COSTO'
				WHEN '3' THEN 'BALANCE'
				ELSE '' END AS "U_MSS_TIP",
				T3."U_MSSIC_VENCI",
				T3."U_MSSIC_PROIC"
	FROM  "RRR1" T2 
	INNER JOIN "ORRR" T1 ON T1."DocEntry" = T2."DocEntry"
    LEFT JOIN "@MSSIC_PINGCOS" T3 ON T1."DocEntry" = T3."U_MSSIC_NUMOP"
    INNER JOIN "OUSR" T5 ON T1."UserSign" = T5."USERID"
    INNER JOIN "OITM" I ON I."ItemCode" = T2."ItemCode"
	--AND I."InvntItem" = 'N'
	INNER JOIN "OSTA" T ON T2."TaxCode" = T."Code"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE T2."AcctCode" NOT IN (:ActivoPorRecibir)
	AND T1."DocDate" >= FechaInicio AND T1."DocDate" <= FechaFin AND
	(T1."DocStatus" = 'O' OR T3."U_MSSIC_PERIO" = :PeriodoID)
	AND T1."DocCur" = :Moneda
	--AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND :TipoRep = 'I'
		*/
ORDER BY "U_MSSIC_NUMOP";
	

END;