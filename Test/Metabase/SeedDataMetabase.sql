/*
#Universidad Nacional de la Matanza
#Materia: 3641 - Bases de Datos Aplicada 
#Fecha: 02/07/2026
#Integrantes: Barreto Lautaro, Losada Agustina, Miranda Guillermo, Villar Facundo
#Descripción: Este script se encarga de crear  datos de prueba para Metabase, generando ventas aleatorias y contrataciones de excursiones.
*/

PRINT '==========================================================='
PRINT 'INICIANDO GENERACIÓN DE DATOS ALEATORIOS PARA BI...'
PRINT '==========================================================='

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Aseguramos tener un Parque de prueba activo
    DECLARE @NombreParqueTest VARCHAR(80) = 'Parque Metabase Test';
    DECLARE @IdParqueTest INT;

    IF NOT EXISTS (SELECT 1 FROM Area_Infraestructura.Parque WHERE Nombre = @NombreParqueTest)
    BEGIN
        -- Usamos valores fijos para sortear FKs asumiendo que existen la provincia 1 y tipo 1
        -- (Si tienes un SP para crear parques, puedes usarlo aquí también)
        INSERT INTO Area_Infraestructura.Parque (Nombre, Superficie, Activo) 
        VALUES (@NombreParqueTest, 50000, 1);
    END
    SELECT @IdParqueTest = IdParque FROM Area_Infraestructura.Parque WHERE Nombre = @NombreParqueTest;

    -- 2. Aseguramos tener Formas de Pago y Puntos de Venta
    IF NOT EXISTS (SELECT 1 FROM Area_Comercial.Punto_De_Venta)
    BEGIN
        INSERT INTO Area_Comercial.Punto_De_Venta (Descripcion) VALUES ('Boletería Física'), ('Sitio Web Oficial');
    END

    IF NOT EXISTS (SELECT 1 FROM Area_Comercial.Forma_De_Pago)
    BEGIN
        INSERT INTO Area_Comercial.Forma_De_Pago (Descripcion) VALUES ('Efectivo'), ('Tarjeta de Crédito'), ('Mercado Pago');
    END

    -- 3. Bucle de Inyección: Generamos 50 Ventas Aleatorias
    DECLARE @Contador INT = 1;
    DECLARE @IdVentaGenerada INT;
    DECLARE @IdPuntoVentaRandom INT;
    DECLARE @IdFormaPagoRandom INT;
    DECLARE @FechaRandom DATE;

    WHILE @Contador <= 50
    BEGIN
        -- Generar ID aleatorio para Punto Venta y Forma Pago (asumiendo IDs 1 o 2, y 1 a 3)
        SET @IdPuntoVentaRandom = (SELECT TOP 1 IdPuntoDeVenta FROM Area_Comercial.Punto_De_Venta ORDER BY NEWID());
        SET @IdFormaPagoRandom = (SELECT TOP 1 IdFormaDePago FROM Area_Comercial.Forma_De_Pago ORDER BY NEWID());
        
        -- Generar una fecha aleatoria en los últimos 60 días (para que el gráfico de líneas tenga forma)
        SET @FechaRandom = DATEADD(DAY, -(ABS(CHECKSUM(NEWID())) % 60), GETDATE());

        -- Insertar la Venta principal
        INSERT INTO Area_Comercial.Venta (IdParque, IdPuntoDeVenta, IdFormaDePago, Fecha)
        VALUES (@IdParqueTest, @IdPuntoVentaRandom, @IdFormaPagoRandom, @FechaRandom);
        
        SET @IdVentaGenerada = SCOPE_IDENTITY();

        -- 4. Generar detalles de entradas (1 a 5 entradas por venta, montos de $5.000 a $25.000)
        DECLARE @CantEntradas INT = (ABS(CHECKSUM(NEWID())) % 5) + 1; 
        DECLARE @SubtotalEntradas DECIMAL(10,2) = @CantEntradas * 5000.00;

        INSERT INTO Area_Comercial.Detalle_Venta_Entrada (IdVenta, Cantidad, Subtotal)
        VALUES (@IdVentaGenerada, @CantEntradas, @SubtotalEntradas);

        -- 5. Opcional: El 40% de los visitantes contrata además una excursión
        IF (ABS(CHECKSUM(NEWID())) % 100) < 40 
        BEGIN
            DECLARE @MontoExcursion DECIMAL(10,2) = (ABS(CHECKSUM(NEWID())) % 15000) + 5000.00;
            
            -- Insertamos la contratación (IdActividad dummy = 1)
            INSERT INTO Area_Excursiones.Contratacion_Actividad (IdVenta, Monto, Activo)
            VALUES (@IdVentaGenerada, @MontoExcursion, 1);
        END

        SET @Contador = @Contador + 1;
    END

    COMMIT TRANSACTION;
    PRINT '¡Datos generados exitosamente! Se crearon 50 ventas aleatorias.'

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Ocurrió un error al generar los datos de prueba: ' + ERROR_MESSAGE();
END CATCH
GO

-- ===========================================================
-- PRUEBA DE EJECUCIÓN (Para que veas cómo quedó antes de ir a Metabase)
-- ===========================================================
EXEC Area_Comercial.Sp_HistorialVentasParque @NombreParque = 'Parque Metabase Test';
GO