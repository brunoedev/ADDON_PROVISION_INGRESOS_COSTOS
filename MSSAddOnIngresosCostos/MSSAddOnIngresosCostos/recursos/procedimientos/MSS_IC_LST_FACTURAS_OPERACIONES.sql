CREATE PROCEDURE MSS_IC_LST_FACTURAS_OPERACIONES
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
	SELECT 	F."DocEntry" AS "DocEntryFac",
			FF."DocNum" AS "DocNumFac",
			FF."DocDate",
			O."DocEntry" AS "DocEntryDoc",
			F."ItemCode",
			F."LineTotal" AS "BaseSOL",
			F."VatSum" AS "IgvSOL",
			(F."LineTotal" + F."VatSum") AS "TotalSOL",
			F."TotalFrgn" AS "BaseUSD",
			F."VatSumFrgn" AS "IgvUSD",
			(F."TotalFrgn" + F."VatSumFrgn") AS "TotalUSD",
			F."BaseLine",
			P."LineNum"
	FROM "OPDN" O 
	INNER JOIN "PDN1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "PCH1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '20' AND F."BaseLine" = P."LineNum"
	INNER JOIN "OPCH" FF ON F."DocEntry" = FF."DocEntry"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND FF."CANCELED" = 'N'
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND FF."DocDate" >= :FechaInicio AND FF."DocDate" <= :FechaFin
	AND O."DocCur" = :Moneda
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
	
	UNION ALL
	
	--DEVOLUCIONES
	SELECT 	F."DocEntry" AS "DocEntryFac",
			FF."DocNum" AS "DocNumFac",
			FF."DocDate",
			O."DocEntry" AS "DocEntryDoc",
			F."ItemCode",
			F."LineTotal" AS "BaseSOL",
			F."VatSum" AS "IgvSOL",
			(F."LineTotal" + F."VatSum") AS "TotalSOL",
			F."TotalFrgn" AS "BaseUSD",
			F."VatSumFrgn" AS "IgvUSD",
			(F."TotalFrgn" + F."VatSumFrgn") AS "TotalUSD",
			F."BaseLine",
			P."LineNum"
	FROM "OPRR" O 
	INNER JOIN "PRR1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "RPC1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000032' AND F."BaseLine" = P."LineNum"
	INNER JOIN "ORPC" FF ON F."DocEntry" = FF."DocEntry"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND FF."CANCELED" = 'N'
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND FF."DocDate" >= :FechaInicio AND FF."DocDate" <= :FechaFin
	AND O."DocCur" = :Moneda
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
	
	ORDER BY 1;

END IF;

IF :TipoRep = 'I'
THEN
	--ENTREGAS
	SELECT 	F."DocEntry" AS "DocEntryFac",
			FF."DocNum" AS "DocNumFac",
			FF."DocDate",
			O."DocEntry" AS "DocEntryDoc",
			F."ItemCode",
			F."LineTotal" AS "BaseSOL",
			F."VatSum" AS "IgvSOL",
			(F."LineTotal" + F."VatSum") AS "TotalSOL",
			F."TotalFrgn" AS "BaseUSD",
			F."VatSumFrgn" AS "IgvUSD",
			(F."TotalFrgn" + F."VatSumFrgn") AS "TotalUSD",
			F."BaseLine",
			P."LineNum"
	FROM "ODLN" O 
	INNER JOIN "DLN1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "INV1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '15' AND F."BaseLine" = P."LineNum"
	INNER JOIN "OINV" FF ON F."DocEntry" = FF."DocEntry"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND FF."CANCELED" = 'N'
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND FF."DocDate" >= :FechaInicio AND FF."DocDate" <= :FechaFin
	AND O."DocCur" = :Moneda
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
	
	UNION ALL
	
	--DEVOLUCIONES
	SELECT 	F."DocEntry" AS "DocEntryFac",
			FF."DocNum" AS "DocNumFac",
			FF."DocDate",
			O."DocEntry" AS "DocEntryDoc",
			F."ItemCode",
			F."LineTotal" AS "BaseSOL",
			F."VatSum" AS "IgvSOL",
			(F."LineTotal" + F."VatSum") AS "TotalSOL",
			F."TotalFrgn" AS "BaseUSD",
			F."VatSumFrgn" AS "IgvUSD",
			(F."TotalFrgn" + F."VatSumFrgn") AS "TotalUSD",
			F."BaseLine",
			P."LineNum"
	FROM "ORRR" O 
	INNER JOIN "RRR1" P ON O."DocEntry" = P."DocEntry"
	INNER JOIN "RIN1" F ON F."BaseEntry" = O."DocEntry" AND F."BaseType" = '234000031' AND F."BaseLine" = P."LineNum"
	INNER JOIN "ORIN" FF ON F."DocEntry" = FF."DocEntry"
	INNER JOIN "OUSR" U ON O."UserSign" = U."USERID"
	WHERE O."DocDate" >= :FechaInicio AND O."DocDate" <= :FechaFin
	AND FF."CANCELED" = 'N'
	AND P."AcctCode" NOT IN (:ActivoPorRecibir)
	AND FF."DocDate" >= :FechaInicio AND FF."DocDate" <= :FechaFin
	AND O."DocCur" = :Moneda
	AND (:CodUsuario = 0 OR U."USERID" = :CodUsuario)
	AND (:CodSocio = '' OR O."CardCode" = :CodSocio)
	
	ORDER BY 1;
END IF;

END;