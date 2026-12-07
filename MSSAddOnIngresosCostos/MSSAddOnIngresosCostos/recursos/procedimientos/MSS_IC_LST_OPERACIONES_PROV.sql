CREATE PROCEDURE MSS_IC_LST_OPERACIONES_PROV
(
IN PeriodoID INT,
Moneda CHAR(5),
TipoRep CHAR(1),
CodUsuario INT,
CodSocio VARCHAR(50)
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
	--ENTRADAS
	SELECT 		A."Code",
				A."U_MSSIC_PERIO",
				'A' AS "U_MSSIC_ESREG",			
				A."U_MSSIC_NUMOP",
				A."U_MSSIC_NUMDO",
				O."CardCode" AS "U_MSSIC_CCLPR",
				O."CardName",
				I."ItemName",
				O."TaxDate" AS "U_MSSIC_FEDOC",
				O."DocDate" AS "U_MSSIC_FECONT",
				O."DocDueDate" AS "U_MSSIC_FEDEV",
				A."U_MSSIC_MONED",
				P."LineTotal" AS "U_MSSIC_BASEIN",
				P."LineVat" AS "U_MSSIC_MOIGVN",
				(P."LineTotal" + P."LineVat") AS "U_MSSIC_MONTON",
				P."TotalFrgn" AS "U_MSSIC_BASEIE",
				P."LineVatlF" AS "U_MSSIC_MOIGVE",
				(P."TotalFrgn" + P."LineVatlF") AS "U_MSSIC_MONTOE",
				P."AcctCode", 
				P."OcrCode", 
				P."OcrCode2", 
				P."OcrCode3", 
				P."OcrCode4", 
				P."OcrCode5", 
				P."Project",
				A."U_MSSIC_PROCE",		
				A."U_MSSIC_ESTAD", 
				A."U_MSSIC_NASIE",
				A."U_MSSIC_NASIER",
				A."U_MSSIC_COMEN",
				A."U_MSSIC_TDOCU",
				U."U_NAME" AS "U_MSSIC_USUDO",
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
				P."LineNum",
				O."DocStatus",
				O."CANCELED"
	FROM "OPDN" O 
	INNER JOIN "PDN1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	INNER JOIN "@MSSIC_PINGCOS" A ON O."DocEntry" = A."U_MSSIC_NUMOP"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('Y', 'N')
	AND A."U_MSSIC_PERIO" =:PeriodoID
	AND A."U_MSSIC_MONED" = :Moneda
	AND A."U_MSSIC_ESTAD" = 'S'
	AND A."U_MSSIC_PROIC" = 'C'
	AND A."U_MSSIC_TDOCU" = 'CEM'
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio) 
	 			
	UNION ALL	
			
	SELECT '',:PeriodoID, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
				P."LineTotal",
				P."LineVat",
				(P."LineTotal" + P."LineVat"),
				P."TotalFrgn",
				P."LineVatlF",
				(P."TotalFrgn" + P."LineVatlF"),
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
				U."U_NAME",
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
				P."LineNum",
				O."DocStatus",
				O."CANCELED" 
	FROM "OPDN" O 
	INNER JOIN "PDN1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('Y', 'N')
	AND O."DocCur" = :Moneda
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
											WHERE "U_MSSIC_PERIO" = :PeriodoID AND "U_MSSIC_REPROV" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CEM') 
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio) 
 
	UNION ALL
	--DEVOLUCIONES
	SELECT 		A."Code",
				A."U_MSSIC_PERIO",
				'A' AS "U_MSSIC_ESREG",			
				A."U_MSSIC_NUMOP",
				A."U_MSSIC_NUMDO",
				O."CardCode" AS "U_MSSIC_CCLPR",
				O."CardName",
				I."ItemName",
				O."TaxDate" AS "U_MSSIC_FEDOC",
				O."DocDate" AS "U_MSSIC_FECONT",
				O."DocDueDate" AS "U_MSSIC_FEDEV",
				A."U_MSSIC_MONED",
				P."LineTotal" AS "U_MSSIC_BASEIN",
				P."LineVat" AS "U_MSSIC_MOIGVN",
				(P."LineTotal" + P."LineVat") AS "U_MSSIC_MONTON",
				P."TotalFrgn" AS "U_MSSIC_BASEIE",
				P."LineVatlF" AS "U_MSSIC_MOIGVE",
				(P."TotalFrgn" + P."LineVatlF") AS "U_MSSIC_MONTOE",
				P."AcctCode", 
				P."OcrCode", 
				P."OcrCode2", 
				P."OcrCode3", 
				P."OcrCode4", 
				P."OcrCode5", 
				P."Project",
				A."U_MSSIC_PROCE",		
				A."U_MSSIC_ESTAD", 
				A."U_MSSIC_NASIE",
				A."U_MSSIC_NASIER",
				A."U_MSSIC_COMEN",
				A."U_MSSIC_TDOCU",
				U."U_NAME" AS "U_MSSIC_USUDO",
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
				P."LineNum",
				O."DocStatus",
				O."CANCELED"
	FROM "OPRR" O 
	INNER JOIN "PRR1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	INNER JOIN "@MSSIC_PINGCOS" A ON O."DocEntry" = A."U_MSSIC_NUMOP"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('Y', 'N')
	AND A."U_MSSIC_PERIO" =:PeriodoID
	AND A."U_MSSIC_MONED" = :Moneda
	AND A."U_MSSIC_ESTAD" = 'S'
	AND A."U_MSSIC_PROIC" = 'C'
	AND A."U_MSSIC_TDOCU" = 'CSD'		
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio) 
	 	
	UNION ALL	
			
	SELECT '',:PeriodoID, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
				P."LineTotal",
				P."LineVat",
				(P."LineTotal" + P."LineVat"),
				P."TotalFrgn",
				P."LineVatlF",
				(P."TotalFrgn" + P."LineVatlF"),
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
				U."U_NAME",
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
				P."LineNum",
				O."DocStatus",
				O."CANCELED" 
	FROM "OPRR" O 
	INNER JOIN "PRR1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('Y', 'N')
	AND O."DocCur" = :Moneda
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
											WHERE "U_MSSIC_PERIO" = :PeriodoID AND "U_MSSIC_REPROV" = 'N' AND "U_MSSIC_PROIC" = 'C' AND "U_MSSIC_TDOCU" = 'CSD') 
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)

ORDER BY 4;
	 
END IF;

 IF :TipoRep = 'I'
THEN
	--ENTREGAS
	SELECT 		A."Code",
				A."U_MSSIC_PERIO",
				'A' AS "U_MSSIC_ESREG",			
				A."U_MSSIC_NUMOP",
				A."U_MSSIC_NUMDO",
				O."CardCode" AS "U_MSSIC_CCLPR",
				O."CardName",
				IFNULL(I."ItemName",'Dscription') as "ItemName",
				O."TaxDate" AS "U_MSSIC_FEDOC",
				O."DocDate" AS "U_MSSIC_FECONT",
				O."DocDueDate" AS "U_MSSIC_FEDEV",
				A."U_MSSIC_MONED",
				--P."LineTotal" AS "U_MSSIC_BASEIN",
				--P."LineVat" AS "U_MSSIC_MOIGVN",
				(P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
											WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "U_MSSIC_BASEIN",
				(P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "U_MSSIC_MOIGVN",
				--(P."LineTotal" + P."LineVat") AS "U_MSSIC_MONTON",
				((P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) + 
				 (P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
											WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0))) AS "U_MSSIC_MONTON",
				--P."TotalFrgn" AS "U_MSSIC_BASEIE",
				--P."LineVatlF" AS "U_MSSIC_MOIGVE",
				(P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "U_MSSIC_BASEIE",
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "U_MSSIC_MOIGVE",
				--(P."TotalFrgn" + P."LineVatlF") AS "U_MSSIC_MONTOE",
				((P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) +
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0))) AS "U_MSSIC_MONTOE",
				P."AcctCode", 
				P."OcrCode", 
				P."OcrCode2", 
				P."OcrCode3", 
				P."OcrCode4", 
				P."OcrCode5", 
				P."Project",
				A."U_MSSIC_PROCE",		
				A."U_MSSIC_ESTAD", 
				A."U_MSSIC_NASIE",
				A."U_MSSIC_NASIER",
				A."U_MSSIC_COMEN",
				A."U_MSSIC_TDOCU",
				U."U_NAME" AS "U_MSSIC_USUDO",
				IFNULL(I."InvntItem",'') as "InvntItem",
				IFNULL(I."ItemCode",'Dscription') as "ItemCode",
				CASE P."U_MSS_TIP"
				WHEN '1' THEN 'GASTO'
				WHEN '2' THEN 'COSTO'
				WHEN '3' THEN 'BALANCE'
				ELSE '' END AS "U_MSS_TIP",
				O."Comments",
				SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
				SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
				SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
				P."LineNum",
				O."DocStatus",
				O."CANCELED"
	FROM "ORDR" O 
	INNER JOIN "RDR1" P ON O."DocEntry" = P."DocEntry"
	LEFT JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	INNER JOIN "@MSSIC_PINGCOS" A ON O."DocEntry" = A."U_MSSIC_NUMOP"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('N')
	AND A."U_MSSIC_PERIO" =:PeriodoID
	AND A."U_MSSIC_MONED" = :Moneda
	AND A."U_MSSIC_ESTAD" = 'S'
	AND A."U_MSSIC_PROIC" = 'I'
	AND A."U_MSSIC_TDOCU" = 'IEM'		
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
				
	UNION ALL	
			
	SELECT '',:PeriodoID, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",IFNULL(I."ItemName",'Dscription') as "ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
				--P."LineTotal",
				--P."LineVat",
				(P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "LineTotal",
				(P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "LineVat",
				--(P."LineTotal" + P."LineVat"),
				((P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
											WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) + 
				 (P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0))),				
				--P."TotalFrgn",
				--P."LineVatlF",
				(P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "TotalFrgn",
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) AS "LineVatlF",
				--(P."TotalFrgn" + P."LineVatlF"),
				((P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
											WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0)) +
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
												WHERE  "BaseEntry" = P."DocEntry"
											AND "BaseLine" = P."LineNum"
											GROUP BY "BaseEntry", "BaseLine"), 0))),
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
				U."U_NAME",
				IFNULL(I."InvntItem",'') as "InvntItem",
				IFNULL(I."ItemCode",'Dscription') as "ItemCode",
				CASE P."U_MSS_TIP"
				WHEN '1' THEN 'GASTO'
				WHEN '2' THEN 'COSTO'
				WHEN '3' THEN 'BALANCE'
				ELSE '' END AS "U_MSS_TIP",
				O."Comments",
				SUBSTRING(O."U_SYP_REFERENCE1",1,100) AS "U_SYP_REFERENCE1",
				SUBSTRING(O."U_SYP_REFERENCE2",1,100) AS "U_SYP_REFERENCE2",
				SUBSTRING(O."U_SYP_REFERENCE3",1,100) AS "U_SYP_REFERENCE3",
				P."LineNum",
				O."DocStatus",
				O."CANCELED"
	FROM "ORDR" O 
	INNER JOIN "RDR1" P ON O."DocEntry" = P."DocEntry"
	LEFT JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('N')
	AND O."DocCur" = :Moneda
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
											WHERE "U_MSSIC_PERIO" = :PeriodoID AND "U_MSSIC_REPROV" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'IEM') 
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
	
	UNION ALL
	--DEVOLUCIONES
	SELECT 		A."Code",
				A."U_MSSIC_PERIO",
				'A' AS "U_MSSIC_ESREG",			
				A."U_MSSIC_NUMOP",
				A."U_MSSIC_NUMDO",
				O."CardCode" AS "U_MSSIC_CCLPR",
				O."CardName",
				I."ItemName",
				O."TaxDate" AS "U_MSSIC_FEDOC",
				O."DocDate" AS "U_MSSIC_FECONT",
				O."DocDueDate" AS "U_MSSIC_FEDEV",
				A."U_MSSIC_MONED",
				--P."LineTotal" AS "U_MSSIC_BASEIN",
				--P."LineVat" AS "U_MSSIC_MOIGVN",
				--(P."LineTotal" + P."LineVat") AS "U_MSSIC_MONTON",
				(P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "U_MSSIC_BASEIN",
				(P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "U_MSSIC_MOIGVN",
				((P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) + 
				 (P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0))) AS "U_MSSIC_MONTON",
				--P."TotalFrgn" AS "U_MSSIC_BASEIE",
				--P."LineVatlF" AS "U_MSSIC_MOIGVE",
				--(P."TotalFrgn" + P."LineVatlF") AS "U_MSSIC_MONTOE",
				(P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "U_MSSIC_BASEIE",
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "U_MSSIC_MOIGVE",
				((P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) +
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0))) AS "U_MSSIC_MONTOE",
				P."AcctCode", 
				P."OcrCode", 
				P."OcrCode2", 
				P."OcrCode3", 
				P."OcrCode4", 
				P."OcrCode5", 
				P."Project",
				A."U_MSSIC_PROCE",		
				A."U_MSSIC_ESTAD", 
				A."U_MSSIC_NASIE",
				A."U_MSSIC_NASIER",
				A."U_MSSIC_COMEN",
				A."U_MSSIC_TDOCU",
				U."U_NAME" AS "U_MSSIC_USUDO",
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
				P."LineNum",
				O."DocStatus",
				O."CANCELED"
	FROM "ORRR" O 
	INNER JOIN "RRR1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	INNER JOIN "@MSSIC_PINGCOS" A ON O."DocEntry" = A."U_MSSIC_NUMOP"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('Y', 'N')
	AND A."U_MSSIC_PERIO" =:PeriodoID
	AND A."U_MSSIC_MONED" = :Moneda
	AND A."U_MSSIC_ESTAD" = 'S'
	AND A."U_MSSIC_PROIC" = 'I'
	AND A."U_MSSIC_TDOCU" = 'ISD'		
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
	
	UNION ALL	
			
	SELECT '',:PeriodoID, 'N',O."DocEntry",O."DocNum", O."CardCode", O."CardName",I."ItemName", O."TaxDate",O."DocDate",O."DocDueDate", O."DocCur", 
				--P."LineTotal",
				--P."LineVat",
				--(P."LineTotal" + P."LineVat"),
				(P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "LineTotal",
				(P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "LineVat",
				((P."LineTotal" - IFNULL((SELECT SUM("LineTotal")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) + 
				 (P."LineVat" - IFNULL((SELECT SUM("LineVat")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0))),
				--P."TotalFrgn",
				--P."LineVatlF",
				--(P."TotalFrgn" + P."LineVatlF"),
				(P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "TotalFrgn",
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) AS "LineVatlF",
				((P."TotalFrgn" - IFNULL((SELECT SUM("TotalFrgn")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0)) +
				(P."LineVatlF" - IFNULL((SELECT SUM("LineVatlF")
											FROM "INV1"
											WHERE  "DocEntry" = P."TrgetEntry"
											AND "LineNum" = P."LineNum"
											GROUP BY "DocEntry", "BaseLine"), 0))),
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
				U."U_NAME",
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
				P."LineNum",
				O."DocStatus",
				O."CANCELED" 
	FROM "ORRR" O 
	INNER JOIN "RRR1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
	INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND O."DocStatus" IN ('O', 'C')
	AND O."CANCELED" IN ('Y', 'N')
	AND O."DocCur" = :Moneda
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" 
											WHERE "U_MSSIC_PERIO" = :PeriodoID AND "U_MSSIC_REPROV" = 'N' AND "U_MSSIC_PROIC" = 'I' AND "U_MSSIC_TDOCU" = 'ISD') 
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
	
	ORDER BY 4;
END IF; 

END;