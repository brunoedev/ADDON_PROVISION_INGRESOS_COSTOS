CREATE PROCEDURE MSS_IC_LST_OPER_DETALLE
(
IN NumOper VARCHAR(20000)
)
AS
BEGIN

SELECT 	P."DocEntry", 
		P."Currency",
		P."AcctCode",
		P."OpenSum",
		P."OpenSumFC",		 
		P."OcrCode",
		P."OcrCode2",
		P."OcrCode3",
		P."OcrCode4",
		P."OcrCode5",
		P."Project" 
FROM "PDN1" P 
INNER JOIN "OPDN" O ON O."DocEntry" = P."DocEntry"
WHERE O."DocEntry" IN (:NumOper);

END;