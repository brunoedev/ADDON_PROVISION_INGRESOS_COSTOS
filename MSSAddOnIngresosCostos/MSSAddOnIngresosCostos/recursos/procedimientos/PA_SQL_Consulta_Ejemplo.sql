CREATE  PROCEDURE SP_CONSULTA_EJEMPLO
(
	@studentid INT,                   --Input parameter ,  Studentid of the student
	@studentname VARCHAR (200)     -- Output parameter to collect the student name
)
AS
BEGIN
	SELECT CAST(@studentid AS VARCHAR(10)) + ' ' + @studentname as Respuesta;
END