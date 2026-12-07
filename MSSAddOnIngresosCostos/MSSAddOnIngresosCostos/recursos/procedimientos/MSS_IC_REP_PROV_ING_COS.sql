CREATE PROCEDURE MSS_IC_REP_PROV_ING_COS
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

SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",	
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPDN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE "U_MSSIC_PERIO" =:PeriodoID
	AND "U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND "U_MSSIC_PROIC" = :TipoRep
	--AND "U_MSSIC_ESTAD" != 'S'
	AND T1."U_MSSIC_TDOCU" = 'CEM'
	
	UNION ALL
	
	--ENTREGA
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ORDR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE "U_MSSIC_PERIO" =:PeriodoID
	AND "U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND "U_MSSIC_PROIC" = :TipoRep
	AND "U_MSSIC_ESTAD" != 'S'
	AND T1."U_MSSIC_TDOCU" = 'IEM'
	
	--TODOS LOS DOCUMENTOS
	--ENTRADAS
	/*SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",	
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPDN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE "U_MSSIC_PERIO" =:PeriodoID
	AND "U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND "U_MSSIC_PROIC" = :TipoRep
	AND "U_MSSIC_ESTAD" != 'S'
	AND T1."U_MSSIC_TDOCU" = 'CEM'
	
	UNION ALL
	
	--SOL DEV 
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE "U_MSSIC_PERIO" =:PeriodoID
	AND "U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND "U_MSSIC_PROIC" = :TipoRep
	AND "U_MSSIC_ESTAD" != 'S'
	AND T1."U_MSSIC_TDOCU" = 'CSD'
	
	UNION ALL
	
	--ENTREGA
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ODLN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE "U_MSSIC_PERIO" =:PeriodoID
	AND "U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND "U_MSSIC_PROIC" = :TipoRep
	AND "U_MSSIC_ESTAD" != 'S'
	AND T1."U_MSSIC_TDOCU" = 'IEM'
	
	UNION ALL
	
	--SOL DEV VENTA
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ORRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE "U_MSSIC_PERIO" =:PeriodoID
	AND "U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR "U_MSSIC_ESTAD" = :Estado)
	AND "U_MSSIC_PROIC" = :TipoRep
	AND "U_MSSIC_ESTAD" != 'S'
	AND T1."U_MSSIC_TDOCU" = 'ISD'
	
	--ENTRADAS PENDIENTE ABIERTA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPDN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'CEM'
	AND P."DocStatus" = 'O'
	
	--ENTRADAS PENDIENTE CERRADAS
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",	
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPDN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPDN" O 
				INNER JOIN "PCH1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '20'	
				INNER JOIN "OPCH" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'CEM'
	AND P."DocStatus" = 'C' 
	AND P."CANCELED" = 'N'
	
	--ENTRADAS PENDIENTE CANCELADAS
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPDN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPDN" O 
				INNER JOIN "PDN1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '20'
				INNER JOIN "OPDN" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'CEM'
	AND P."DocStatus" = 'C' 
	--AND P."CANCELED" = 'N'
	
	--SOL DEV PENDIENTE ABIERTA COMPRA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",	
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'CSD'
	AND P."DocStatus" = 'O'
	
	--SOL DEVOLUCION PENDIENTE CERRADAS COMPRA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPRR" O 
				INNER JOIN "RPC1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000032'	
				INNER JOIN "ORPC" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'CSD'
	AND P."DocStatus" = 'C' 
	AND P."CANCELED" = 'N'
	
	--SOL DEVOLUCION PENDIENTE CANCELADAS COMPRA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "OPRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "OPRR" O 
				INNER JOIN "PRR1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '234000032'
				INNER JOIN "OPRR" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'CSD'
	AND P."DocStatus" = 'C' 
	--AND P."CANCELED" = 'N'
	
	--ENTREGAS ABIERTA VENTA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ODLN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'IEM'
	AND P."DocStatus" = 'O'
	
	--ENTREGAS CERRADAS VENTA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ODLN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ODLN" O 
				INNER JOIN "INV1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '15'	
				INNER JOIN "OINV" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'IEM'
	AND P."DocStatus" = 'C' 
	AND P."CANCELED" = 'N'
	
	--ENTREGAS CANCELADAS VENTA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ODLN" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ODLN" O 
				INNER JOIN "DLN1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '15'
				INNER JOIN "ODLN" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'IEM'
	AND P."DocStatus" = 'C' 
	--AND P."CANCELED" = 'N'
	
	--SOL DEV ABIERTA VENTA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ORRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'ISD'
	AND P."DocStatus" = 'O'
	
	--SOL DEV CERRADAS VENTA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ORRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ORRR" O 
				INNER JOIN "RIN1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000031'	
				INNER JOIN "ORIN" FF ON F."DocEntry" = FF."DocEntry"									
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
				AND FF."DocDate" > FechaFin
				AND O."DocStatus" = 'C' 				
				AND FF."CANCELED" = 'N'	
				AND O."CANCELED" = 'N'	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'ISD'
	AND P."DocStatus" = 'C' 
	AND P."CANCELED" = 'N'
	
	--SOL DEV CANCELADAS VENTA
	UNION ALL
	SELECT 	"Code",						
			T1."U_MSSIC_NUMDO" AS "U_MSSIC_DOCNUM",
			T1."U_MSSIC_NUMOP", 
			T2."CardCode" AS "U_MSSIC_CCLPR",
			T2."CardName" AS "U_MSSIC_DCLPR",  
			"U_MSSIC_FEDOC",
			"U_MSSIC_MONED",	
			P."DocTotal" AS "U_MSSIC_MONTON",		
			P."DocTotal" AS "U_MSSIC_SALDON",
			P."VatSum" AS "U_MSSIC_MOIGVN",	
			P."DocTotalFC" AS "U_MSSIC_MONTOE",		
			P."DocTotalFC" AS "U_MSSIC_SALDOE",
			P."VatSumFC" AS "U_MSSIC_MOIGVE",		
			"U_MSSIC_ESTAD",		
			"U_MSSIC_NASIE",
			"U_MSSIC_NASIER",	
			"U_MSSIC_COMEN",		
			"U_MSSIC_TDOCU",
			'' AS "U_MSSIC_COMEN2",
			T5."U_NAME" AS "U_MSSIC_USUARIO",	
			'' AS "U_MSSIC_DSCRIP",		
			'' AS "U_MSSIC_CTAMAY",
			IFNULL("U_MSSIC_FECONT","U_MSSIC_FEDOC") AS "U_MSSIC_FECONT", 	
			IFNULL("U_MSSIC_FEDEV","U_MSSIC_FEDOC") AS "U_MSSIC_FEDEV",		
			'' AS "U_MSSIC_OCRCD", 	
			'' AS "U_MSSIC_OCRCD2",		
			'' AS "U_MSSIC_OCRCD3",		
			'' AS "U_MSSIC_OCRCD4",		
			'' AS "U_MSSIC_OCRCD5",		
			'' AS "U_MSSIC_PROJC",		
			'' AS "U_MSSIC_REF1",
			"U_MSSIC_CODFA",
			"U_MSSIC_FOLFA",
			"U_MSSIC_FECFA",
			"U_MSSIC_USUFA",
			"U_MSSIC_VENCI",
			"U_MSSIC_FREVE",
			"U_MSSIC_CANCEL",
			"U_MSSIC_NRECOM",
			"U_MSSIC_FECAN",
			"U_MSSIC_ASICAN",
			"U_MSSIC_PROIC",
			"U_MSSIC_ERROR"
	FROM "@MSSIC_PINGCOS" T1 
	INNER JOIN "ORRR" P ON P."DocEntry" = T1."U_MSSIC_NUMOP"
	INNER JOIN "OCRD" T2 ON T1."U_MSSIC_CCLPR" = T2."CardCode"
	LEFT JOIN "OUSR" T5 ON P."UserSign" = T5."USERID"
	INNER JOIN ( SELECT DISTINCT O."DocEntry" FROM "ORRR" O 
				INNER JOIN "RRR1" F ON O."DocEntry" = F."BaseEntry" AND F."BaseType" = '234000031'
				INNER JOIN "ORRR" FF ON F."DocEntry" = FF."DocEntry"
				WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin 
				AND O."DocStatus" = 'C'
				AND O."CANCELED" = 'Y'
				AND FF."DocDate" > FechaFin
				AND O."DocCur" = :Moneda	
	) AS FA ON P."DocEntry" = FA."DocEntry"
	WHERE T1."U_MSSIC_PERIO" =:PeriodoID
	AND T1."U_MSSIC_MONED" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND T1."U_MSSIC_PROIC" = :TipoRep
	AND T1."U_MSSIC_ESTAD" = 'S'
	AND T1."U_MSSIC_TDOCU" = 'ISD'
	AND P."DocStatus" = 'C' 
	--AND P."CANCELED" = 'N'
	
	UNION ALL	
	--ENTRADA
	SELECT  '0',
			"DocNum" AS "U_MSSIC_DOCNUM",
			CAST(O."DocEntry" AS VARCHAR) AS  "U_MSSIC_NUMOP" , 
			O."CardCode", 
			O."CardName", 
			O."TaxDate", 
			O."DocCur",
			O."DocTotal",
			O."DocTotal",
			O."VatSum",
			O."DocTotalFC",
			O."DocTotalFC",
			O."VatSumFC",		
			'S','',	'',	'','CEM','',
			T5."U_NAME" ,'' ,'' ,O."DocDate" ,O."DocDueDate" ,
			'' ,'' , '' ,'' ,'' ,'','','' ,'','','','N','','N','','','N','C',''
	FROM "OPDN" O 	
	INNER JOIN (
				SELECT DISTINCT P."DocEntry" FROM "PDN1" P
				INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
				--AND I."InvntItem" = 'N'
				INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
				AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
				WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
				) AS P ON P."DocEntry" = O."DocEntry"
	LEFT JOIN "OUSR" T5 ON O."UserSign" = T5."USERID"
	WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_TDOCU" = 'CEM') 
	AND O."DocStatus" = 'O' 
	AND O."DocCur" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND :TipoRep = 'C'
	
	UNION ALL
	
	--DEVOLUCION MERCADERIA COMPRA
	SELECT 	'0',
			"DocNum" AS "U_MSSIC_DOCNUM",
			CAST(O."DocEntry"AS VARCHAR) AS  "U_MSSIC_NUMOP", 
			O."CardCode",
			O."CardName", 
			O."TaxDate", 
			O."DocCur",
			O."DocTotal",
			O."DocTotal",
			O."VatSum",
			O."DocTotalFC",
			O."DocTotalFC",
			O."VatSumFC",		
			'S','',	'',	'',	'CSD', '',
			T5."U_NAME" ,'' ,'' ,O."DocDate" ,O."DocDueDate" ,
			'' ,'' , '' ,'' ,'' ,'','','' ,'','','','N','','N','','','N','C',''
	FROM "OPRR" O 	
	INNER JOIN (
				SELECT DISTINCT P."DocEntry" FROM "PRR1" P
				INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
				--AND I."InvntItem" = 'N'
				INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
				AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
				WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
				) AS P ON P."DocEntry" = O."DocEntry"
	LEFT JOIN "OUSR" T5 ON O."UserSign" = T5."USERID"
	WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_TDOCU" = 'CSD') 
	AND O."DocStatus" = 'O' 
	AND O."DocCur" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND :TipoRep = 'C'	
	
	UNION ALL
	--ENTREGA
	SELECT 	'0',
			"DocNum" AS "U_MSSIC_DOCNUM",
			CAST(O."DocEntry"AS VARCHAR) AS  "U_MSSIC_NUMOP", 
			O."CardCode", 
			O."CardName", 
			O."TaxDate", 
			O."DocCur",
			O."DocTotal", 
			O."DocTotal",
			O."VatSum",
			O."DocTotalFC",
			O."DocTotalFC", 
			O."VatSumFC",		
			'S','',	'',	'',	'IEM','',
			T5."U_NAME" ,'' ,'' ,O."DocDate" ,O."DocDueDate" ,
			'' ,'' , '' ,'' ,'' ,'','','' ,'','','','N','','N','','','N','I',''
	FROM "ODLN" O 
	INNER JOIN (
				SELECT DISTINCT P."DocEntry" FROM "DLN1" P
				INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
				--AND I."InvntItem" = 'N'
				INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
				AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
				WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
				) AS P ON P."DocEntry" = O."DocEntry"
	LEFT JOIN "OUSR" T5 ON O."UserSign" = T5."USERID"
	WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_TDOCU" = 'IEM') 
	AND O."DocStatus" = 'O'
	AND O."DocCur" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND :TipoRep = 'I'
	
	UNION ALL
	--DEVOLUCION MERCADERIA VENTA	

	SELECT  '',
			"DocNum" AS "U_MSSIC_DOCNUM",
			CAST(O."DocEntry" AS VARCHAR) AS  "U_MSSIC_NUMOP", 
			O."CardCode",
			O."CardName", 
			O."TaxDate", 
			O."DocCur",
			O."DocTotal", 
			O."DocTotal",
			O."VatSum",
			O."DocTotalFC",
			O."DocTotalFC",
			O."VatSumFC",		
			'S','','','','ISD','',
			T5."U_NAME" ,'' ,'' ,O."DocDate" ,O."DocDueDate" ,
			'' ,'' , '' ,'' ,'' ,'','','' ,'','','','N','','N','','','N','I',''
	FROM "ORRR" O 
	INNER JOIN (
				SELECT DISTINCT P."DocEntry" FROM "RRR1" P
				INNER JOIN "OITM" I ON I."ItemCode" = P."ItemCode"
				--AND I."InvntItem" = 'N'
				INNER JOIN "OSTA" T ON P."TaxCode" = T."Code"
				AND T."U_MSSL_TIM" IN ('IGV','EXO','INA')
				WHERE P."AcctCode" NOT IN (:ActivoPorRecibir)
				) AS P ON P."DocEntry" = O."DocEntry"
	LEFT JOIN "OUSR" T5 ON O."UserSign" = T5."USERID"
	WHERE O."DocDate" >= FechaInicio AND O."DocDate" <= FechaFin
	AND O."DocEntry" NOT IN (SELECT "U_MSSIC_NUMOP" FROM "@MSSIC_PINGCOS" WHERE "U_MSSIC_PERIO" =:PeriodoID AND "U_MSSIC_TDOCU" = 'ISD') 
	AND O."DocStatus" = 'O'
	AND O."DocCur" = :Moneda
	AND (:Estado = 'T' OR :Estado = 'S')
	AND :TipoRep = 'I'*/
	
ORDER BY "U_MSSIC_TDOCU","U_MSSIC_NUMOP","U_MSSIC_DOCNUM";
	

END;