/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 02/07/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: En este sript se crea las tablas auxiliares para el área de reglas de negocio
*/
USE SGParquesNacionales
GO

IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Area_Reglas_Negocio')
BEGIN
    EXEC('CREATE SCHEMA Area_Reglas_Negocio')
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Area_Reglas_Negocio' AND TABLE_NAME = 'Estado_Canon')
BEGIN
    CREATE TABLE Area_Reglas_Negocio.Cotizaciones(
        IdCotizacion INT IDENTITY(1,1) PRIMARY KEY,
        Moneda VARCHAR(10), -- Ej: 'BTC'
        Precio DECIMAL(18, 8),
        Fecha_Captura DATETIME DEFAULT GETDATE()
    )
END
GO