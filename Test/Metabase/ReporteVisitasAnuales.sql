/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 02/07/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de crear 
Un usuario de prueba para los test con Metabase para probar el reporte de las visitas  anuales
*/

USE SGParquesNacionales
GO

--Creamos un login y un usuario para Metabase
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'Guillermo Francella')
BEGIN
    CREATE LOGIN "Guillermo Francella" WITH PASSWORD = 'Password#####francella';
    PRINT 'Creado Login "Guillermo Francella" con contraseña: Password#####francella'
END
GO
GO
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'Guillermo Francella')
BEGIN
    CREATE USER "Guillermo Francella" FOR LOGIN "Guillermo Francella";
    PRINT 'Creado Usuario "Guillermo Francella" para el login "Guillermo Francella"'
END
GO
--Nos conectamos a metabase desde el usuario creado y le damos los permisos
--ALTER ROLE Rol_Agente_Gobierno ADD MEMBER "Guillermo Francella";

ALTER ROLE Rol_Agente_Gobierno ADD MEMBER "Guillermo Francella";
GO