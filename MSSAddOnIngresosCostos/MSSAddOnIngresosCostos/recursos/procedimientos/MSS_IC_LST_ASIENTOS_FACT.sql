CREATE PROCEDURE MSS_IC_LST_ASIENTOS_FACT
(
IN TipoRep CHAR(1),
PeriodoID INT
)
AS
BEGIN


IF :TipoRep = 'C'
THEN
	SELECT 	O."Code",
			O."U_MSSIC_NUMOP",		
			O."U_MSSIC_CPROV",
			A."TransId",
			A."Line_ID",
			A."Account",
			A."ShortName",
			A."FCCurrency",
			A."Debit",
			A."Credit",
			A."SYSCred",
			A."SYSDeb",
			A."FCDebit",
			A."FCCredit",
			O."U_MSSIC_CCOS1",
			O."U_MSSIC_CCOS2",
			O."U_MSSIC_CCOS3",
			O."U_MSSIC_CCOS4",
			O."U_MSSIC_CCOS5",
			O."U_MSSIC_PROYE"
	FROM "@MSSIC_PCOSTO1" O
	LEFT JOIN "JDT1" A ON A."TransId" = O."U_MSSIC_NASIE"
	WHERE O."U_MSSIC_ESTAD" = 'F'
	AND O."Code" =:PeriodoID	
	ORDER BY O."Code", A."TransId", A."Line_ID";
	
END IF;

IF :TipoRep = 'I'
THEN
	SELECT 	O."Code",
			O."U_MSSIC_NUMOP",		
			O."U_MSSIC_CCLIE",
			A."TransId",
			A."Line_ID",
			A."Account",
			A."ShortName",
			A."FCCurrency",
			A."Debit",
			A."Credit",
			A."SYSCred",
			A."SYSDeb",
			A."FCDebit",
			A."FCCredit",
			O."U_MSSIC_CCOS1",
			O."U_MSSIC_CCOS2",
			O."U_MSSIC_CCOS3",
			O."U_MSSIC_CCOS4",
			O."U_MSSIC_CCOS5",
			O."U_MSSIC_PROYE"
	FROM "@MSSIC_PINGRE1" O
	LEFT JOIN "JDT1" A ON A."TransId" = O."U_MSSIC_NASIE"
	WHERE "U_MSSIC_ESTAD" = 'F'
	AND "Code" =:PeriodoID
	ORDER BY O."Code", A."TransId", A."Line_ID";
	
END IF;

END;