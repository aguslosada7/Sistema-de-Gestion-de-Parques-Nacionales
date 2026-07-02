/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 02/07/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de crear 
Un usuario de prueba para los test con Metabase para probar el reporte de ventas por parque
*/

USE SGParquesNacionales
GO

--Creamos un login y un usuario para Metabase
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'Alan Turing')
BEGIN
    CREATE LOGIN "Alan Turing" WITH PASSWORD = 'Password#####turing';
    PRINT 'Creado Login "Alan Turing" con contraseña: Password#####turing'
END
GO
GO
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'Alan Turing')
BEGIN
    CREATE USER "Alan Turing" FOR LOGIN "Alan Turing";
    PRINT 'Creado Usuario "Alan Turing" para el login "Alan Turing"'
END
GO
--Nos conectamos a metabase desde el usuario creado y le damos los permisos


ALTER ROLE Rol_Agente_Gobierno ADD MEMBER "Alan Turing";
GO