/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 02/07/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de crear  datos de prueba para Metabase, generando ventas aleatorias y contrataciones de excursiones.
*/
USE SGParquesNacionales;
GO

PRINT '==========================================================='
PRINT 'INICIANDO GENERACIÓN DE ENTRADAS ANUALES PARA PIVOT...'
PRINT '==========================================================='

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Buscamos 3 parques al azar que ya existan en tu BD para repartir las visitas
    DECLARE @IdParque1 INT = (SELECT TOP 1 IdParque FROM Area_Infraestructura.Parque ORDER BY NEWID());
    DECLARE @IdParque2 INT = (SELECT TOP 1 IdParque FROM Area_Infraestructura.Parque WHERE IdParque <> @IdParque1 ORDER BY NEWID());
    DECLARE @IdParque3 INT = (SELECT TOP 1 IdParque FROM Area_Infraestructura.Parque WHERE IdParque NOT IN (@IdParque1, @IdParque2) ORDER BY NEWID());

    -- Si por alguna razón solo hay 1 parque, forzamos a que todos usen ese
    IF @IdParque2 IS NULL SET @IdParque2 = @IdParque1;
    IF @IdParque3 IS NULL SET @IdParque3 = @IdParque1;

    -- 2. Bucle para generar 500 Entradas distribuidas en todo el año
    DECLARE @Contador INT = 1;
    DECLARE @AnioTest INT = 2026; -- El año que usaremos para el reporte
    DECLARE @FechaRandom DATE;
    DECLARE @IdParqueRandom INT;

    WHILE @Contador <= 500
    BEGIN
        -- Generar fecha aleatoria dentro de los 365 días del año 2026
        -- DATEFROMPARTS(2026, 1, 1) arranca el 1 de Enero. Le sumamos de 0 a 364 días.
        SET @FechaRandom = DATEADD(DAY, (ABS(CHECKSUM(NEWID())) % 365), DATEFROMPARTS(@AnioTest, 1, 1));
        
        -- Elegir uno de los 3 parques al azar
        SET @IdParqueRandom = CHOOSE((ABS(CHECKSUM(NEWID())) % 3) + 1, @IdParque1, @IdParque2, @IdParque3);

        -- Insertar en la tabla Entrada
        -- [!] ATENCIÓN: Si tu tabla 'Entrada' tiene otras columnas obligatorias (Ej: IdVenta, Precio, IdTipoVisitante)
        -- agregalas en este INSERT con algún valor fijo, ejemplo: 1, 5000.00
        INSERT INTO Area_Comercial.Entrada (IdParque, Fecha_Acceso)
        VALUES (@IdParqueRandom, @FechaRandom);

        SET @Contador = @Contador + 1;
    END

    COMMIT TRANSACTION;
    PRINT '¡500 Entradas generadas exitosamente repartidas en los 12 meses de 2026!';

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Ocurrió un error al inyectar entradas: ' + ERROR_MESSAGE();
END CATCH
GO

-- ===========================================================
-- PRUEBA DE EJECUCIÓN DEL REPORTE
-- ===========================================================
PRINT 'Ejecutando Reporte Anual PIVOT para el año 2026...'
EXEC Area_Infraestructura.Sp_Reporte_VisitasAnuales @Año = 2026;
GO