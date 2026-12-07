CREATE PROCEDURE SP_CONSULTA_EJEMPLO (in par0 integer)
AS
BEGIN
	select 'Test' as "Respuesta" from DUMMY;
END;